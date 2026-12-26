using System.Collections.Immutable;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text.Json.Serialization.Metadata;
using DeviceTools.Firmware;
using Microsoft.Extensions.Logging;

namespace Exo.Discovery;

// NB: I am still unsure whether motherboard should register their own discovery subsystem to pull in drivers as main or just be exposed as drivers, but let's try the more straightforward driver approach for now.
// For now, motherboards are exclusively resolved in terms of SMBIOS names, and I tend to think that this is enough, but we may want to take in more things later.
// We should also add a CPU architecture filter to some drivers, but let's not focus too harshly on this for now.
// If we add a filter we can use it to directly exclude drivers in the metadata discovery phase, rather than having to keep track of many more combinations.
// We also certainly want to allow a default motherboard driver, in order to at least provide stock SMBIOS implementations for both Intel and AMD boards, thus once we take CPU arch into account.
public sealed class SystemManagementBiosMotherboardDiscoverySubsystem :
	DiscoveryService<SystemManagementBiosMotherboardDiscoverySubsystem, MotherboardDeviceKey, MotherboardDriverFactoryDetails, MotherboardDiscoveryContext, MotherboardDriverCreationContext, Driver, DriverCreationResult<MotherboardDeviceKey>>,
	IJsonTypeInfoProvider<MotherboardDriverFactoryDetails>
{
	static JsonTypeInfo<MotherboardDriverFactoryDetails> IJsonTypeInfoProvider<MotherboardDriverFactoryDetails>.JsonTypeInfo => SourceGenerationContext.Default.MotherboardDriverFactoryDetails;

	[DiscoverySubsystem<RootDiscoverySubsystem>]
	[RootComponent(typeof(SystemManagementBiosMotherboardDiscoverySubsystem))]
	public static async ValueTask<RootComponentCreationResult?> CreateAsync
	(
		ILoggerFactory loggerFactory,
		INestedDriverRegistryProvider driverRegistry,
		IDiscoveryOrchestrator discoveryOrchestrator
	)
	{
		var smbios = SmBios.GetForCurrentMachine();
		var logger = loggerFactory.CreateLogger<SystemManagementBiosMotherboardDiscoverySubsystem>();
		// We don't support having more than one motherboard.
		// There might be valid interpretations of this, but until we need to handle it, let's explicitly reject it.
		// We will however emit a log to make diagnostics simpler.
		if (smbios.BaseboardInformations.Length != 1)
		{
			logger.MotherboardDiscoveryUnsupportedBaseboardCount(smbios.BaseboardInformations.Length);
			return null;
		}

		var service = new SystemManagementBiosMotherboardDiscoverySubsystem(loggerFactory, logger, driverRegistry, smbios);
		try
		{
			await service.RegisterAsync(discoveryOrchestrator);
		}
		catch
		{
			await service.DisposeAsync();
			throw;
		}
		return new RootComponentCreationResult(typeof(SystemManagementBiosMotherboardDiscoverySubsystem), service);
	}

	private readonly Dictionary<ProductNameKey, Guid> _productFactories;
	private readonly Dictionary<ManufacturerNameKey, Guid> _manufacturerFactories;
	// TODO: We actually want to have a default motherbaord factory, to provide generic features like SMBUS when applicable.
	//private readonly Guid _defaultFactory;
	internal SmBios SmBios { get; }

	private readonly ILogger<SystemManagementBiosMotherboardDiscoverySubsystem> _logger;
	internal ILoggerFactory LoggerFactory { get; }
	internal INestedDriverRegistryProvider DriverRegistry { get; }

	private readonly Lock _lock;
	// We want to retrigger arrivals once a new driver factory is added.
	private bool _isStarted;
	// NB: This assumes a single motherboard, which is correct in the current implementation. To be updated if we need to support multiple-MB one day.
	private bool _hasDeviceArrived;

	private SystemManagementBiosMotherboardDiscoverySubsystem
	(
		ILoggerFactory loggerFactory,
		ILogger<SystemManagementBiosMotherboardDiscoverySubsystem> logger,
		INestedDriverRegistryProvider driverRegistry,
		SmBios smBios
	)
	{
		_logger = logger;
		LoggerFactory = loggerFactory;
		DriverRegistry = driverRegistry;
		SmBios = smBios;

		_productFactories = new();
		_manufacturerFactories = new();

		_lock = new();
	}

	public override string FriendlyName => "Motherboard Discovery";

	protected override Task StartAsync(IDiscoverySink<MotherboardDeviceKey, MotherboardDiscoveryContext, MotherboardDriverCreationContext> sink, CancellationToken cancellationToken)
	{
		try
		{
			lock (_lock)
			{
				_logger.MotherboardDiscoveryStarting();

				ProcessArrivals(sink);

				_logger.MotherboardDiscoveryStarted();
			}
		}
		catch (Exception ex)
		{
			return Task.FromException(ex);
		}

		return Task.CompletedTask;
	}

	private void ProcessArrivals(IDiscoverySink<MotherboardDeviceKey, MotherboardDiscoveryContext, MotherboardDriverCreationContext> sink)
	{
		var baseboards = SmBios.BaseboardInformations;
		for (int i = 0; i < baseboards.Length; i++)
		{
			var baseboard = baseboards[i];
			_logger.MotherboardDeviceArrival(baseboard.Manufacturer, baseboard.Product);
			if (baseboard.Manufacturer is null) continue;
			if (baseboard.Product is not null && _productFactories.TryGetValue(new(baseboard.Manufacturer, baseboard.Product), out var factoryId) || _manufacturerFactories.TryGetValue(new(baseboard.Manufacturer), out factoryId))
			{
				sink?.HandleArrival(new(this, i, factoryId));
				_hasDeviceArrived = true;
			}
		}
	}

	public override bool TryParseFactory(ImmutableArray<CustomAttributeData> attributes, [NotNullWhen(true)] out MotherboardDriverFactoryDetails details)
	{
		var productKeys = new HashSet<ProductNameKey>();
		var manufacturerKeys = new HashSet<ManufacturerNameKey>();

		foreach (var attribute in attributes)
		{
			if (attribute.Matches<ManufacturerNameAttribute>() ||
				attribute.Matches<ProductNameAttribute>())
			{
				var arguments = attribute.ConstructorArguments;

				if (arguments.Count >= 2)
				{
					string manufacturer = (string)arguments[0].Value!;
					string? product = arguments.Count >= 2 ? (string)arguments[1].Value! : null;

					if (product is not null)
					{
						var key = new ProductNameKey(manufacturer, product);
						if (!productKeys.Add(key))
						{
							_logger.MotherboardProductDuplicateKey(key.Manufacturer, key.Product);
							goto Failed;
						}
					}
					else
					{
						var key = new ManufacturerNameKey(manufacturer);
						if (!manufacturerKeys.Add(key))
						{
							_logger.MotherboardManufacturerDuplicateKey(key.Manufacturer);
							goto Failed;
						}
					}
				}
			}
		}

		if (productKeys.Count == 0 && manufacturerKeys.Count == 0)
		{
			_logger.MotherboardFactoryMissingKeys();
			goto Failed;
		}

		details = new()
		{
			Products = [.. productKeys],
			Manufacturers = [.. manufacturerKeys],
		};

		return true;
	Failed:;
		details = default;
		return false;
	}

	public override bool TryRegisterFactory(Guid factoryId, MotherboardDriverFactoryDetails parsedFactoryDetails)
	{
		// Prevent factories from being registered in parallel, so that key conflicts between factories can be avoided mostly deterministically.
		// Obviously, key conflicts will still depend on the order of discovery of the factories, but they should not exist at all anyway.
		lock (_lock)
		{
			// First, check that all the keys will avoid a conflict
			foreach (var key in parsedFactoryDetails.Products)
			{
				if (_productFactories.ContainsKey(key))
				{
					_logger.MotherboardProductRegistrationConflict(key.Manufacturer, key.Product);
					goto Failed;
				}
			}
			foreach (var key in parsedFactoryDetails.Manufacturers)
			{
				if (_manufacturerFactories.ContainsKey(key))
				{
					_logger.MotherboardManufacturerRegistrationConflict(key.Manufacturer);
					goto Failed;
				}
			}

			// Once we are guaranteed to be conflict-free, the keys are added.
			foreach (var key in parsedFactoryDetails.Products)
			{
				_productFactories.Add(key, factoryId);
			}
			foreach (var key in parsedFactoryDetails.Manufacturers)
			{
				_manufacturerFactories.Add(key, factoryId);
			}

			if (_isStarted && !_hasDeviceArrived)
			{
				ProcessArrivals(Sink);
			}
		}
		return true;
	Failed:;
		return false;
	}
}
