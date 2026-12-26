using System.Collections.Immutable;
using System.Diagnostics;
using System.Runtime.InteropServices;
using DeviceTools;
using DeviceTools.SurfaceSerialHub;
using Exo.Discovery;
using Exo.Features;
using Exo.Features.Sensors;
using Exo.Sensors;
using Microsoft.Extensions.Logging;

namespace Exo.Devices.Microsoft.Surface;

public partial class SurfaceSerialHubDriver : Driver, IDeviceDriver<IGenericDeviceFeature>, IDeviceDriver<ISensorDeviceFeature>, IDeviceSerialNumberFeature, ISensorsFeature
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
		var sshDeviceInterfaces = await DeviceQuery.FindAllAsync(DeviceObjectKind.DeviceInterface, Properties.System.Devices.InterfaceClassGuid == SurfaceSerialHubTransport.DeviceInterfaceClassGuid, cancellationToken).ConfigureAwait(false);
		if (sshDeviceInterfaces.Length == 0) throw new MissingKernelDriverException("Surface Laptop Studio");
		if (sshDeviceInterfaces.Length > 1) throw new InvalidOperationException("More than one device interface found for the Surface Serial Hub. This is an unknown and therefore unsupported configuration.");

		var transport = new SurfaceSerialHubTransport(sshDeviceInterfaces[0].Id);
		try
		{
			var version = await transport.GetVersionAsync(cancellationToken);
			logger.SurfaceSerialHubFoundVersion(version);
			return new(keys, new SurfaceSerialHubDriver(logger, transport, product, serialNumber));
		}
		catch
		{
			transport.Dispose();
			throw;
		}
	}

	private readonly ILogger<SurfaceSerialHubDriver> _logger;
	private readonly SurfaceSerialHubTransport _transport;
	private readonly byte[] _requestResponseBuffer;
	private readonly ImmutableArray<ISensor> _sensors;
	private readonly IDeviceFeatureSet<IGenericDeviceFeature> _genericFeatures;
	private readonly IDeviceFeatureSet<ISensorDeviceFeature> _sensorFeatures;

	public override DeviceCategory DeviceCategory => DeviceCategory.Motherboard;
	string IDeviceSerialNumberFeature.SerialNumber => ConfigurationKey.UniqueId!;

	ImmutableArray<ISensor> ISensorsFeature.Sensors => _sensors;
	IDeviceFeatureSet<IGenericDeviceFeature> IDeviceDriver<IGenericDeviceFeature>.Features => _genericFeatures;
	IDeviceFeatureSet<ISensorDeviceFeature> IDeviceDriver<ISensorDeviceFeature>.Features => _sensorFeatures;

	public SurfaceSerialHubDriver(ILogger<SurfaceSerialHubDriver> logger, SurfaceSerialHubTransport transport, string productName, string serialNumber)
		: base(productName, new("SurfaceSerialHub", productName, productName, serialNumber))
	{
		_logger = logger;
		_transport = transport;
		_requestResponseBuffer = AllocateAndPrepareBuffers(2);
		_sensors = [new FanSensor(this, 0), new FanSensor(this, 1)];
		_genericFeatures = FeatureSet.Create<IGenericDeviceFeature, IDeviceSerialNumberFeature>(this);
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
