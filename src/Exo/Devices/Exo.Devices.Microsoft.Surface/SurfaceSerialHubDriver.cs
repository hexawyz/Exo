using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.InteropServices;
using DeviceTools;
using DeviceTools.Acpi;
using DeviceTools.SurfaceSerialHub;
using Exo.Discovery;
using Exo.Features;
using Exo.Features.PowerManagement;
using Exo.Features.Sensors;
using Exo.Sensors;
using Microsoft.Extensions.Logging;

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
			var version = await transport.GetVersionAsync(cancellationToken).ConfigureAwait(false);
			logger.SurfaceSerialHubFoundVersion(version);
			var batteryDeviceStatus = await transport.GetBatteryDeviceStatus(cancellationToken).ConfigureAwait(false);
			bool hasBattery = (batteryDeviceStatus & DeviceStatus.Present) != 0;
			BatteryInformationExtendedRevision1 batteryInfo;
			DeviceTools.Acpi.BatteryStatus batteryState;
			bool isPsuConnected;
			if (hasBattery)
			{
				batteryInfo = await transport.GetBatteryInformation(cancellationToken).ConfigureAwait(false);
				batteryState = await transport.GetBatteryStatus(cancellationToken).ConfigureAwait(false);
				isPsuConnected = await transport.IsPsuConnected(cancellationToken).ConfigureAwait(false);
			}
			else
			{
				batteryInfo = default;
				batteryState = default;
				isPsuConnected = false;
			}
			int fanCount = await transport.GetFanCount(cancellationToken).ConfigureAwait(false);
			if (fanCount > FanSpeedSensorIds.Count) throw new InvalidOperationException($"Configurations with {fanCount} are not supported yet.");
			return new(keys, new SurfaceSerialHubDriver(logger, transport, hasBattery, batteryInfo, batteryState, isPsuConnected, fanCount, samDevice.Id, acpiDeviceName, product, serialNumber));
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
	private BatteryInformationExtendedRevision1 _batteryInformation;
	private DeviceTools.Acpi.BatteryStatus _batteryState;
	private readonly bool _isPsuConnected;
	private readonly byte[] _requestResponseBuffer;
	private readonly ImmutableArray<ISensor> _sensors;
	private readonly IDeviceFeatureSet<IGenericDeviceFeature> _genericFeatures;
	private readonly IDeviceFeatureSet<IPowerManagementDeviceFeature> _powerManagementFeatures;
	private readonly IDeviceFeatureSet<ISensorDeviceFeature> _sensorFeatures;

	public override DeviceCategory DeviceCategory => DeviceCategory.Motherboard;
	string IDeviceSerialNumberFeature.SerialNumber => ConfigurationKey.UniqueId!;

	Features.BatteryState IBatteryStateDeviceFeature.BatteryState => new()
	{
		Level = (float)((double)_batteryState.RemainingCapacity / _batteryInformation.LastFullChargeCapacity),
		BatteryStatus = (_batteryState.State & DeviceTools.Acpi.BatteryState.Discharging) != 0 ?
			Features.BatteryStatus.Discharging :
			_batteryState.PresentRate > 0 ?
				Features.BatteryStatus.Charging :
				Features.BatteryStatus.Idle,
		ExternalPowerStatus = _isPsuConnected ? ExternalPowerStatus.IsConnected : ExternalPowerStatus.IsDisconnected,
	};

	ImmutableArray<ISensor> ISensorsFeature.Sensors => _sensors;

	event Action<Driver, Features.BatteryState> IBatteryStateDeviceFeature.BatteryStateChanged
	{
		add { }
		remove { }
	}

	IDeviceFeatureSet<IGenericDeviceFeature> IDeviceDriver<IGenericDeviceFeature>.Features => _genericFeatures;
	IDeviceFeatureSet<IPowerManagementDeviceFeature> IDeviceDriver<IPowerManagementDeviceFeature>.Features => _powerManagementFeatures;
	IDeviceFeatureSet<ISensorDeviceFeature> IDeviceDriver<ISensorDeviceFeature>.Features => _sensorFeatures;

	public SurfaceSerialHubDriver
	(
		ILogger<SurfaceSerialHubDriver> logger,
		SurfaceSerialHubTransport transport,
		bool hasBattery,
		BatteryInformationExtendedRevision1 initialBatteryInformation,
		DeviceTools.Acpi.BatteryStatus initialBatteryState,
		bool isPsuConnected,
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
		_requestResponseBuffer = AllocateAndPrepareBuffers(fanCount);
		var sensors = new ISensor[fanCount];
		for (int i = 0; i < fanCount; i++)
		{
			sensors[i] = new FanSensor(this, (byte)i);
		}
		_sensors = ImmutableCollectionsMarshal.AsImmutableArray(sensors);
		_genericFeatures = FeatureSet.Create<IGenericDeviceFeature, IDeviceSerialNumberFeature>(this);
		_powerManagementFeatures = hasBattery ? FeatureSet.Create<IPowerManagementDeviceFeature, IBatteryStateDeviceFeature>(this) : FeatureSet.Empty<IPowerManagementDeviceFeature>();
		_sensorFeatures = FeatureSet.Create<ISensorDeviceFeature, ISensorsFeature>(this);
	}

	private static byte[] AllocateAndPrepareBuffers(int fanCount)
	{
		const int RequestBufferLength = 7;
		const int ResponseBufferLength = 2;
		const int BufferLength = RequestBufferLength + ResponseBufferLength;

		var buffers = GC.AllocateUninitializedArray<byte>(fanCount * BufferLength);
		for (int i = 0; i < fanCount; i++)
		{
			var buffer = buffers.AsSpan(BufferLength * i, BufferLength);
			MemoryMarshal.Write(buffer, new SurfaceSerialHubRequestHeader(SurfaceSerialHubCategory.FAN, 1, (byte)(i + 1), true, 1, 0));
		}
		return buffers;
	}

	public override ValueTask DisposeAsync()
	{
		_transport.Dispose();
		return ValueTask.CompletedTask;
	}

	private async ValueTask<ushort> GetFanSpeed(uint fanIndex, CancellationToken cancellationToken)
	{
		const int RequestBufferLength = 7;
		const int ResponseBufferLength = 2;
		const int BufferLength = RequestBufferLength + ResponseBufferLength;
		Debug.Assert(fanIndex < 2);
		if (fanIndex > 1) return default;
		var buffer = MemoryMarshal.CreateFromPinnedArray(_requestResponseBuffer, (int)(BufferLength * fanIndex), BufferLength);
		var requestBuffer = buffer[..RequestBufferLength];
		var responseBuffer = buffer[RequestBufferLength..];
		int count = await _transport.SendRawRequestAsync(requestBuffer, responseBuffer, cancellationToken).ConfigureAwait(false);
		if (count != 2) throw new InvalidOperationException("Invalid response length.");
		return MemoryMarshal.Read<ushort>(responseBuffer.Span);
	}

	private sealed class FanSensor : IPolledSensor<ushort>
	{
		private readonly SurfaceSerialHubDriver _owner;
		private readonly uint _fanIndex;

		public FanSensor(SurfaceSerialHubDriver owner, uint fanIndex)
		{
			_owner = owner;
			_fanIndex = fanIndex;
		}

		public ushort? ScaleMinimumValue => 0;
		public ushort? ScaleMaximumValue => 5500;
		public Guid SensorId => FanSpeedSensorIds[(int)_fanIndex];
		public SensorUnit Unit => SensorUnit.RotationsPerMinute;

		public ValueTask<ushort> GetValueAsync(CancellationToken cancellationToken) => _owner.GetFanSpeed(_fanIndex, cancellationToken);
	}
}
