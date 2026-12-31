using System.Collections.Immutable;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using DeviceTools;
using DeviceTools.Acpi;
using DeviceTools.SurfaceSerialHub;
using DeviceTools.SurfaceSerialHub.NativeTypes;
using Exo.Discovery;
using Exo.Features;
using Exo.Features.PowerManagement;
using Exo.Features.Sensors;
using Exo.Sensors;
using Microsoft.Extensions.Logging;
using static DeviceTools.SurfaceSerialHub.TargetCategories;
using static DeviceTools.SurfaceSerialHub.TargetCategories.Battery;
using static DeviceTools.SurfaceSerialHub.TargetCategories.Fan;
using static DeviceTools.SurfaceSerialHub.TargetCategories.SurfaceAggregatorModule;
using static DeviceTools.SurfaceSerialHub.TargetCategories.Thermal;

namespace Exo.Devices.Microsoft.Surface;

public partial class SurfaceSerialHubDriver :
	Driver,
	IDeviceDriver<IGenericDeviceFeature>,
	IDeviceDriver<IPowerManagementDeviceFeature>,
	IDeviceDriver<ISensorDeviceFeature>,
	IDeviceSerialNumberFeature,
	IBatteryStateDeviceFeature,
	ISensorsFeature
{
	[DiscoverySubsystem<SystemManagementBiosMotherboardDiscoverySubsystem>]
	[ProductName("Microsoft Corporation", "Surface Laptop Studio")]
	[ProductName("Microsoft Corporation", "Surface Laptop Studio 2")]
	public static async Task<DriverCreationResult<MotherboardDeviceKey>?> CreateAsync
	(
		ILogger<SurfaceSerialHubDriver> logger,
		ImmutableArray<MotherboardDeviceKey> keys,
		string product,
		string serialNumber,
		CancellationToken cancellationToken
	)
	{
		// Looking for the integration devices simultaneously checks that the device is a Surface
		// and provides us with a value that is looking more like an identifier than the SMBIOS product name.
		// There are multiple specific identifiers for Surface devices: SMBIOS Baseboard Product, SMBIOS System Information SKU Number, and the name bound to ACPI \_SB.WSID.
		// To be honest, there are also multiple serial numbers. We do take the one of the Motherboard here, but the enclosure/system have a different one.
		// The one reported by tools is of course the one from System Information, but that does not relate to the Motherboard itself.
		var samDevices = await DeviceQuery.FindAllAsync(DeviceObjectKind.Device, [/*Properties.System.Devices.MatchingDeviceId, Properties.System.Devices.HardwareIds*/], Properties.System.Devices.ClassGuid == DeviceClassGuids.System & Properties.System.Devices.BiosDeviceName == @"\_SB.WSID", cancellationToken).ConfigureAwait(false);
		if (samDevices.Length == 0) throw new InvalidOperationException("Could not find the Surface Integration device.");
		if (samDevices.Length > 1) throw new InvalidOperationException("Lookup of the Surface Integration Device returned more than one match.");

		var samDevice = samDevices[0];
		string acpiDeviceName = ExtractAcpiDeviceName(samDevice.Id);

		var sshDeviceInterfaces = await DeviceQuery.FindAllAsync(DeviceObjectKind.DeviceInterface, Properties.System.Devices.InterfaceClassGuid == SurfaceSerialHubTransport.DeviceInterfaceClassGuid, cancellationToken).ConfigureAwait(false);
		if (sshDeviceInterfaces.Length == 0) throw new MissingKernelDriverException("Surface Laptop Studio");
		if (sshDeviceInterfaces.Length > 1) throw new InvalidOperationException("More than one device interface found for the Surface Serial Hub. This is an unknown and therefore unsupported configuration.");

		var transport = new SurfaceSerialHubTransport(sshDeviceInterfaces[0].Id);
		try
		{
			var version = await transport.SendRequestAsync<SurfaceAggregatorModule, GetFirmwareVersion, GetFirmwareVersion.Response>(cancellationToken);
			logger.SurfaceSerialHubFirmwareVersion(version);
			var batteryDeviceStatus = (await transport.SendRequestAsync<Battery, GetBatteryDeviceStatus, GetBatteryDeviceStatus.Response>(cancellationToken).ConfigureAwait(false)).Status;
			bool hasBattery = (batteryDeviceStatus & DeviceStatus.Present) != 0;
			GetBatteryInformation.Response batteryInfo;
			DeviceTools.Acpi.BatteryStatus batteryState;
			bool isPsuConnected;
			if (hasBattery)
			{
				batteryInfo = await transport.SendRequestAsync<Battery, GetBatteryInformation, GetBatteryInformation.Response>(cancellationToken).ConfigureAwait(false);
				batteryState = (await transport.SendRequestAsync<Battery, GetBatteryStatus, GetBatteryStatus.Response>(cancellationToken).ConfigureAwait(false)).Status;
				isPsuConnected = (await transport.SendRequestAsync<Battery, IsPsuConnected, IsPsuConnected.Response>(cancellationToken).ConfigureAwait(false)).IsPsuConnected;
				logger.SurfaceSerialHubBatteryFound();
			}
			else
			{
				batteryInfo = default;
				batteryState = default;
				isPsuConnected = false;
			}
			// We read the list thermal sensors, then read their names and if we can, assign a GUID to them. If we can't, we evict them.
			var thermalSensorsInfo = await transport.SendRequestAsync<Thermal, GetSensorsInformation, GetSensorsInformation.Response>(cancellationToken).ConfigureAwait(false);
			var thermalSensorCount = thermalSensorsInfo.InstanceIds.GetLength();
			logger.SurfaceSerialHubTemperatureSensorCount((byte)thermalSensorCount);
			var finalThermalSensorsInformations = new TemepratureSensorInformation[thermalSensorCount];
			int finalThermalSensorCount = 0;
			int unknownSensorCount = 0;
			// The name matching recognizes I_RTS and I_VTS numbered sensors, as well as I_RTS_TP and I_RTS_CRIT.
			// We need to add extra mappings for sensors if some are not found, but hopefully the preallocated IDs are enough.
			for (int i = 0; i < thermalSensorCount; i++)
			{
				Guid guid;
				var sensorInformation = await transport.SendRequestAsync<Thermal, GetSensorInformation, GetSensorInformation.Response>(1, thermalSensorsInfo.InstanceIds[i], cancellationToken);
				if (logger.IsEnabled(LogLevel.Debug))
				{
					logger.SurfaceSerialHubTemperatureSensorName((byte)i, sensorInformation.SensorName.ToString());
				}
				if (sensorInformation.SensorName.AsSpan().StartsWith("I_"u8))
				{
					if (sensorInformation.SensorName.AsSpan().StartsWith("I_RTS"u8))
					{
						if (sensorInformation.SensorName.AsSpan().SequenceEqual("I_RTS_TP"u8))
						{
							guid = RtsTpTemperatureSensorId;
						}
						else if (sensorInformation.SensorName.AsSpan().SequenceEqual("I_RTS_CRIT"u8))
						{
							guid = RtsCritSensorId;
						}
						else if (byte.TryParse(sensorInformation.SensorName.AsSpan()[5..], NumberStyles.None, CultureInfo.InvariantCulture, out byte rtsId) && rtsId >= 0 && rtsId <= RtsTemperatureSensorIds.Count)
						{
							guid = RtsTemperatureSensorIds[rtsId - 1];
						}
						else
						{
							goto NameNotFound;
						}
					}
					else if (sensorInformation.SensorName.AsSpan().StartsWith("I_VTS"u8))
					{
						if (byte.TryParse(sensorInformation.SensorName.AsSpan()[5..], NumberStyles.None, CultureInfo.InvariantCulture, out byte rtsId) && rtsId >= 0 && rtsId <= VtsTemperatureSensorIds.Count)
						{
							guid = VtsTemperatureSensorIds[rtsId - 1];
						}
						else
						{
							goto NameNotFound;
						}
					}
					else
					{
						goto NameNotFound;
					}
					goto NameFound;
				NameNotFound:;
					if (unknownSensorCount < UnknownTemperatureSensorIds.Count)
					{
						guid = UnknownTemperatureSensorIds[unknownSensorCount++];
					}
					else
					{
						continue;
					}
				NameFound:;
					finalThermalSensorsInformations[finalThermalSensorCount++] = new(guid, thermalSensorsInfo.InstanceIds[i]);
				}
			}

			byte fanCount = (await transport.SendRequestAsync<Fan, GetFanCount, GetFanCount.Response>(cancellationToken).ConfigureAwait(false)).FanCount;
			logger.SurfaceSerialHubFanCount(fanCount);
			if (fanCount > FanSpeedSensorIds.Count) throw new InvalidOperationException($"Configurations with {fanCount} are not supported yet.");
			return new(keys, new SurfaceSerialHubDriver(logger, transport, hasBattery, batteryInfo, batteryState, isPsuConnected, finalThermalSensorsInformations.AsSpan(0, finalThermalSensorCount), fanCount, samDevice.Id, acpiDeviceName, product, serialNumber));
		}
		catch
		{
			transport.Dispose();
			throw;
		}
	}

	private static string ExtractAcpiDeviceName(string deviceId)
	{
		if (!deviceId.StartsWith(@"ACPI\")) throw new InvalidOperationException("Expected the Surface Integration to have an ACPI device name.");
		var acpiId = deviceId.AsSpan(5);
		int slashIndex = acpiId.IndexOf('\\');
		return (slashIndex >= 0 ? acpiId[..slashIndex] : acpiId).ToString();
	}

	private readonly ILogger<SurfaceSerialHubDriver> _logger;
	private readonly SurfaceSerialHubTransport _transport;
	private GetBatteryInformation.Response _batteryInformation;
	private DeviceTools.Acpi.BatteryStatus _batteryState;
	private bool _isPsuConnected;
	private readonly byte[] _requestResponseBuffer;
	private event Action<Driver, Features.BatteryState>? BatteryStateChanged;
	private readonly ImmutableArray<ISensor> _sensors;
	private readonly IDeviceFeatureSet<IGenericDeviceFeature> _genericFeatures;
	private readonly IDeviceFeatureSet<IPowerManagementDeviceFeature> _powerManagementFeatures;
	private readonly IDeviceFeatureSet<ISensorDeviceFeature> _sensorFeatures;
	private CancellationTokenSource? _disposeCancellationTokenSource;
	private readonly Task? _batteryWatchTask;

	public override DeviceCategory DeviceCategory => DeviceCategory.Motherboard;
	string IDeviceSerialNumberFeature.SerialNumber => ConfigurationKey.UniqueId!;

	Features.BatteryState IBatteryStateDeviceFeature.BatteryState => ComputeBatteryState(_batteryState, _batteryInformation.LastFullChargeCapacity, _isPsuConnected);

	ImmutableArray<ISensor> ISensorsFeature.Sensors => _sensors;

	event Action<Driver, Features.BatteryState> IBatteryStateDeviceFeature.BatteryStateChanged
	{
		add => BatteryStateChanged += value;
		remove => BatteryStateChanged -= value;
	}

	IDeviceFeatureSet<IGenericDeviceFeature> IDeviceDriver<IGenericDeviceFeature>.Features => _genericFeatures;
	IDeviceFeatureSet<IPowerManagementDeviceFeature> IDeviceDriver<IPowerManagementDeviceFeature>.Features => _powerManagementFeatures;
	IDeviceFeatureSet<ISensorDeviceFeature> IDeviceDriver<ISensorDeviceFeature>.Features => _sensorFeatures;

	private SurfaceSerialHubDriver
	(
		ILogger<SurfaceSerialHubDriver> logger,
		SurfaceSerialHubTransport transport,
		bool hasBattery,
		GetBatteryInformation.Response initialBatteryInformation,
		DeviceTools.Acpi.BatteryStatus initialBatteryState,
		bool isPsuConnected,
		ReadOnlySpan<TemepratureSensorInformation> thermalSensorInformations,
		int fanCount,
		string deviceName,
		string acpiDeviceName,
		string productName,
		string serialNumber
	)
		: base(productName, new("SurfaceSerialHub", deviceName, acpiDeviceName, serialNumber))
	{
		_logger = logger;
		_transport = transport;
		_batteryInformation = initialBatteryInformation;
		_batteryState = initialBatteryState;
		_isPsuConnected = isPsuConnected;
		_requestResponseBuffer = AllocateAndPrepareBuffers(fanCount, thermalSensorInformations);
		var sensors = new ISensor[fanCount + thermalSensorInformations.Length];
		int sensorIndex = 0;
		for (int i = 0; i < fanCount; i++, sensorIndex++)
		{
			sensors[i] = new FanSensor(this, (ushort)sensorIndex, (byte)i);
		}
		for (int i = 0; i < thermalSensorInformations.Length; i++, sensorIndex++)
		{
			sensors[sensorIndex] = new TemperatureSensor(this, (ushort)sensorIndex, (byte)i, thermalSensorInformations[i].SensorId);
		}
		_sensors = ImmutableCollectionsMarshal.AsImmutableArray(sensors);
		_genericFeatures = FeatureSet.Create<IGenericDeviceFeature, IDeviceSerialNumberFeature>(this);
		_powerManagementFeatures = hasBattery ? FeatureSet.Create<IPowerManagementDeviceFeature, IBatteryStateDeviceFeature>(this) : FeatureSet.Empty<IPowerManagementDeviceFeature>();
		_sensorFeatures = FeatureSet.Create<ISensorDeviceFeature, ISensorsFeature>(this);
		if (hasBattery)
		{
			_disposeCancellationTokenSource = new();
			_batteryWatchTask = WatchBatteryChangesAsync(_disposeCancellationTokenSource.Token);
		}
	}

	private async Task WatchBatteryChangesAsync(CancellationToken cancellationToken)
	{
		const byte SlotId = 0;
		const int RequestBufferLength = 128;
		const int InitialRetryDelay = 10;
		const int MaximumRetryDelay = 10_000;

		// We don't need a lot of memory for our purposes, but responses can vary in length.
		// This is despite the events we care about (for now) not returning any value by themselves.
		// We currently only use this buffer for notifications, but we could also find a way to use if for other requests later on.
		// Having a reusable buffer for notifications is the most critical though, because we can't predict the resulting payload.
		// Also, the allocation is placed here in first because, if it fails for any reason, it does not commit us to enabling notifications in the driver.
		var buffer = GC.AllocateUninitializedArray<byte>(RequestBufferLength, true);

		byte token;
		try
		{
			token = await _transport.RegisterEvent(SurfaceSerialHubTargetCategory.Battery, SlotId, cancellationToken).ConfigureAwait(false);
		}
		catch (OperationCanceledException)
		{
			return;
		}
		int retryDelay = 0;
		try
		{
			while (true)
			{
				// This check deals with both OperationCanceledException being thrown and any other exception causing us to retry.
				if (cancellationToken.IsCancellationRequested) return;
				if (retryDelay > 0) await Task.Delay(retryDelay, cancellationToken).ConfigureAwait(false);
				SurfaceSerialHubNotificationResult notification;
				try
				{
					notification = await _transport.ReadPendingEvent(SurfaceSerialHubTargetCategory.Battery, SlotId, token, cancellationToken).ConfigureAwait(false);
					if (retryDelay != 0) retryDelay = 0;
				}
				catch
				{
					retryDelay = retryDelay == 0 ? InitialRetryDelay : Math.Min(2 * retryDelay, MaximumRetryDelay);
					continue;
				}
				bool hasChanged = false;
				while (true)
				{
					// Similar logic as above,this allows both retrying and dealing with cancellation.
					if (cancellationToken.IsCancellationRequested) return;
					if (retryDelay > 0) await Task.Delay(retryDelay, cancellationToken).ConfigureAwait(false);
					try
					{
						// TODO: We should improve this to guarantee more atomicity of updates, but it will do for now.
						switch (notification.Header.CommandId)
						{
						case 21:
							var batteryInfo = await _transport.SendRequestAsync<Battery, GetBatteryInformation, GetBatteryInformation.Response>(cancellationToken).ConfigureAwait(false);
							if (batteryInfo.LastFullChargeCapacity != _batteryInformation.LastFullChargeCapacity)
							{
								_batteryInformation = batteryInfo;
								Volatile.WriteBarrier();
							}
							break;
						case 22:
							var batteryState = (await _transport.SendRequestAsync<Battery, GetBatteryStatus, GetBatteryStatus.Response>(cancellationToken).ConfigureAwait(false)).Status;
							hasChanged = batteryState.State != _batteryState.State ||
								batteryState.RemainingCapacity != _batteryState.RemainingCapacity ||
								(batteryState.State & DeviceTools.Acpi.BatteryState.Discharging) == 0 && batteryState.PresentRate > 0 != _batteryState.PresentRate > 0; ;
							if (hasChanged)
							{
								_batteryState = batteryState;
								Volatile.WriteBarrier();
							}
							break;
						case 23:
							bool isPsuConnected = (await _transport.SendRequestAsync<Battery, IsPsuConnected, IsPsuConnected.Response>(cancellationToken).ConfigureAwait(false)).IsPsuConnected;
							hasChanged = isPsuConnected != _isPsuConnected;
							Volatile.Write(ref _isPsuConnected, isPsuConnected);
							break;
						default: break;
						}
						if (retryDelay != 0) retryDelay = 0;
						break;
					}
					catch (OperationCanceledException)
					{
						retryDelay = retryDelay == 0 ? InitialRetryDelay : Math.Min(2 * retryDelay, MaximumRetryDelay);
					}
				}
				if (hasChanged && BatteryStateChanged is { } batteryStateChanged)
				{
					batteryStateChanged(this, ComputeBatteryState(_batteryState, _batteryInformation.LastFullChargeCapacity, _isPsuConnected));
				}
			}
		}
		finally
		{
			// Try to cleanup in best effort, although we probably don't strictly need to.
			// From my tests, the driver seems to properly reset when disconnected, but we can never be too sure.
			using (var cts = new CancellationTokenSource(500))
			{
				await _transport.UnregisterEvent(SurfaceSerialHubTargetCategory.Battery, SlotId, token, cts.Token).ConfigureAwait(false);
			}
		}
	}

	private static Features.BatteryState ComputeBatteryState(DeviceTools.Acpi.BatteryStatus batteryState, uint lastFullChargeCapacity, bool isPsuConnected) => new()
	{
		Level = (float)((double)batteryState.RemainingCapacity / lastFullChargeCapacity),
		BatteryStatus = (batteryState.State & DeviceTools.Acpi.BatteryState.Discharging) != 0 ?
				Features.BatteryStatus.Discharging :
				batteryState.PresentRate > 0 ?
					Features.BatteryStatus.Charging :
				(batteryState.State & DeviceTools.Acpi.BatteryState.ChargeLimiting) == 0 ?
					Features.BatteryStatus.Idle :
					Features.BatteryStatus.ChargeLimiting,
		ExternalPowerStatus = isPsuConnected ? ExternalPowerStatus.IsConnected : ExternalPowerStatus.IsDisconnected,
	};

	private static byte[] AllocateAndPrepareBuffers(int fanCount, ReadOnlySpan<TemepratureSensorInformation> temperatureSensorInformations)
	{
		const int RequestBufferLength = 7;
		const int ResponseBufferLength = 2;
		const int BufferLength = RequestBufferLength + ResponseBufferLength;

		int twoByteSensorCount = fanCount + temperatureSensorInformations.Length;
		var buffers = GC.AllocateUninitializedArray<byte>(twoByteSensorCount * BufferLength);
		for (int i = 0; i < fanCount; i++)
		{
			var buffer = buffers.AsSpan(BufferLength * i, BufferLength);
			MemoryMarshal.Write(buffer, new SurfaceSerialHubRequestHeader(SurfaceSerialHubTargetCategory.Fan, 1, (byte)(i + 1), true, GetFanSpeed.CommandId, 0));
		}
		int baseTemperatureBufferIndex = fanCount * BufferLength;
		for (int i = 0; i < temperatureSensorInformations.Length; i++)
		{
			var buffer = buffers.AsSpan(baseTemperatureBufferIndex + BufferLength * i, BufferLength);
			MemoryMarshal.Write(buffer, new SurfaceSerialHubRequestHeader(SurfaceSerialHubTargetCategory.Thermal, 1, temperatureSensorInformations[i].InstanceId, true, GetTemperature.CommandId, 0));
		}
		return buffers;
	}

	public override async ValueTask DisposeAsync()
	{
		if (Interlocked.Exchange(ref _disposeCancellationTokenSource, null) is { } cts)
		{
			cts.Cancel();
			cts.Dispose();
			if (_batteryWatchTask is { } batteryWatchTask)
			{
				try { await batteryWatchTask.ConfigureAwait(false); }
				catch { }
			}
		}
		_transport.Dispose();
	}

	private async ValueTask<ushort> GetTwoByteSensorValue(uint sensorIndex, CancellationToken cancellationToken)
	{
		const int RequestBufferLength = 7;
		const int ResponseBufferLength = 2;
		const int BufferLength = RequestBufferLength + ResponseBufferLength;
		var buffer = MemoryMarshal.CreateFromPinnedArray(_requestResponseBuffer, (int)(BufferLength * sensorIndex), BufferLength);
		var requestBuffer = buffer[..RequestBufferLength];
		var responseBuffer = buffer[RequestBufferLength..];
		int count = await _transport.SendRawRequestAsync(requestBuffer, responseBuffer, cancellationToken).ConfigureAwait(false);
		if (count != 2) throw new InvalidOperationException("Invalid response length.");
		return MemoryMarshal.Read<ushort>(responseBuffer.Span);
	}

	private sealed class FanSensor : IPolledSensor<ushort>
	{
		private readonly SurfaceSerialHubDriver _owner;
		private readonly ushort _sensorIndex;
		private readonly byte _fanSensorIndex;

		public FanSensor(SurfaceSerialHubDriver owner, ushort sensorIndex, byte fanSensorIndex)
		{
			_owner = owner;
			_sensorIndex = sensorIndex;
			_fanSensorIndex = fanSensorIndex;
		}

		public ushort? ScaleMinimumValue => 0;
		public ushort? ScaleMaximumValue => 5500;
		public Guid SensorId => FanSpeedSensorIds[_fanSensorIndex];
		public SensorUnit Unit => SensorUnit.RotationsPerMinute;

		public ValueTask<ushort> GetValueAsync(CancellationToken cancellationToken) => _owner.GetTwoByteSensorValue(_sensorIndex, cancellationToken);
	}

	private sealed class TemperatureSensor : IPolledSensor<float>
	{
		private readonly SurfaceSerialHubDriver _owner;
		private readonly ushort _sensorIndex;
		private readonly byte _temperatureSensorIndex;
		private readonly Guid _sensorId;

		public TemperatureSensor(SurfaceSerialHubDriver owner, ushort sensorIndex, byte temperatureSensorIndex, Guid sensorId)
		{
			_owner = owner;
			_sensorIndex = sensorIndex;
			_sensorId = sensorId;
		}

		public float? ScaleMinimumValue => 0;
		public float? ScaleMaximumValue => 100;
		public Guid SensorId => _sensorId;
		public SensorUnit Unit => SensorUnit.Celsius;

		public async ValueTask<float> GetValueAsync(CancellationToken cancellationToken)
			=> await _owner.GetTwoByteSensorValue(_sensorIndex, cancellationToken) / 100f;
	}

	private readonly struct TemepratureSensorInformation(Guid sensorId, byte instanceId)
	{
		public readonly Guid SensorId = sensorId;
		public readonly byte InstanceId = instanceId;
	}
}
