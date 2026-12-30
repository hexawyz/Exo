using System.Buffers;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using DeviceTools.Acpi;

namespace DeviceTools.SurfaceSerialHub;

public sealed class SurfaceSerialHubTransport : IDisposable
{
	public static readonly Guid DeviceInterfaceClassGuid = new Guid(0x99BBC337, 0x05D6, 0x4819, 0xB6, 0x48, 0x39, 0x58, 0x9F, 0xEB, 0xB9, 0x3E);

	private const int SshPendingReadRequestIoControlCode = 0x04001C44;
	private const int SshSendCommandToTargetIoControlCode = 0x04001C48;
	private const int SshRegisterEventIoControlCode = 0x04001C4C;
	private const int SshUnregisterEventIoControlCode = 0x04001C50;
	private const int SshRegisterEventExIoControlCode = 0x04001C54;
	private const int SshUnregisterEventExIoControlCode = 0x04001C58;

	private const int MaximumPayloadSize = 518;

	private readonly DeviceStream _device;

	public SurfaceSerialHubTransport(string deviceName)
		: this(new DeviceStream(Device.OpenHandle(deviceName, DeviceAccess.ReadWrite, FileShare.ReadWrite), FileAccess.ReadWrite, 0, true))
	{
	}

	private SurfaceSerialHubTransport(DeviceStream device)
	{
		_device = device;
	}

	public void Dispose() => _device.Dispose();

	/// <summary>Sends a raw request to the Surface Serial Hub.</summary>
	/// <remarks>
	/// This method enforces parameter validation so that no invalid buffer gets transmitted to the driver,
	/// but it remains the ideal choice to manage memory in an optimal way, as it allows zero-copy operation.
	/// </remarks>
	/// <param name="request">The request buffer, including the request header defined in <see cref="SurfaceSerialHubRequestHeader"/>.</param>
	/// <param name="responseBuffer">The response buffer, which needs to be sized appropriately.</param>
	/// <param name="cancellationToken"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException">The request size is incorrect, or the payload size is incorrect, or the response buffer size is incorrect.</exception>
	public ValueTask<int> SendRawRequestAsync(ReadOnlyMemory<byte> request, Memory<byte> responseBuffer, CancellationToken cancellationToken)
	{
		if (request.Length < 7) throw new ArgumentException("The request is too small to contain the header.");
		if (request.Length > 1024) throw new ArgumentException("The request buffer is too large.");
		ref var header = ref Unsafe.As<byte, SurfaceSerialHubRequestHeader>(ref MemoryMarshal.GetReference(request.Span));
		if (request.Length != Unsafe.SizeOf<SurfaceSerialHubRequestHeader>() + header.PayloadSize) throw new ArgumentException("The payload size does not match the provided request.");
		if (request.Length >= MaximumPayloadSize) throw new ArgumentException("The request payload exceeds the maximum size.");
		if (responseBuffer.Length > 65535) responseBuffer = responseBuffer[..65535];
		return SendRequestAsync(request, responseBuffer, cancellationToken);
	}

	[Obsolete("Use the versions with typed payloads instead.")]
	public ValueTask<byte[]> SendRequestAsync(SurfaceSerialHubCategory category, byte commandId, CancellationToken cancellationToken)
		=> SendRequestAsync(category, 1, 0, true, commandId, default, cancellationToken);

	[Obsolete("Use the versions with typed payloads instead.")]
	public ValueTask<byte[]> SendRequestAsync(SurfaceSerialHubCategory category, byte commandId, ReadOnlySpan<byte> payload, CancellationToken cancellationToken)
		=> SendRequestAsync(category, 1, 0, true, commandId, payload, cancellationToken);

	[Obsolete("Use the versions with typed payloads instead.")]
	public ValueTask<byte[]> SendRequestAsync(SurfaceSerialHubCategory category, byte deviceId, byte instanceId, bool isSynchronous, byte commandId, ReadOnlySpan<byte> payload, CancellationToken cancellationToken)
	{
		// TODO: Optimize the allocations. (ArrayPool, etc) This code is hastily written for tests.
		if (payload.Length >= MaximumPayloadSize) throw new ArgumentException("The request payload exceeds the maximum size.");
		var request = new byte[Unsafe.SizeOf<SurfaceSerialHubRequestHeader>() + payload.Length];
		Unsafe.As<byte, SurfaceSerialHubRequestHeader>(ref request[0]) = new(category, deviceId, instanceId, isSynchronous, commandId, (ushort)payload.Length);
		payload.CopyTo(request.AsSpan(Unsafe.SizeOf<SurfaceSerialHubRequestHeader>()));
		return SendFormattedRequestAsync(request, new byte[655355], cancellationToken);
		async ValueTask<byte[]> SendFormattedRequestAsync(ReadOnlyMemory<byte> request, byte[] response, CancellationToken cancellationToken)
		{
			int count = await SendRequestAsync(request, response, cancellationToken).ConfigureAwait(false);
			return response[..count];
		}
	}

	public ValueTask<TResponse> SendRequestAsync<TResponse>(SurfaceSerialHubCategory category, byte commandId, CancellationToken cancellationToken)
		where TResponse : unmanaged
		=> SendRequestAsync<TResponse>(category, 1, 0, true, commandId, cancellationToken);

	public ValueTask<TResponse> SendRequestAsync<TResponse>(SurfaceSerialHubCategory category, byte deviceId, byte instanceId, bool isSynchronous, byte commandId, CancellationToken cancellationToken)
		where TResponse : unmanaged
	{
		int responseLength = Unsafe.SizeOf<TResponse>();
		if ((uint)responseLength >= 65535) throw new ArgumentException("The size of TResponse exceeds the maximum.");
		int requestLength = Unsafe.SizeOf<SurfaceSerialHubRequestHeader>();
		var buffer = ArrayPool<byte>.Shared.Rent(requestLength + responseLength);
		MemoryMarshal.Write(buffer, new SurfaceSerialHubRequestHeader(category, deviceId, instanceId, isSynchronous, commandId, 0));
		return SendFormattedRequestAsync<TResponse>(buffer, requestLength, responseLength, cancellationToken);
	}

	public ValueTask<TResponse> SendRequestAsync<TRequest, TResponse>(SurfaceSerialHubCategory category, byte commandId, TRequest payload, CancellationToken cancellationToken)
		where TRequest : unmanaged
		where TResponse : unmanaged
		=> SendRequestAsync<TRequest, TResponse>(category, 1, 0, true, commandId, payload, cancellationToken);

	public ValueTask<TResponse> SendRequestAsync<TRequest, TResponse>(SurfaceSerialHubCategory category, byte deviceId, byte instanceId, bool isSynchronous, byte commandId, TRequest payload, CancellationToken cancellationToken)
		where TRequest : unmanaged
		where TResponse : unmanaged
	{
		int payloadLength = Unsafe.SizeOf<TRequest>();
		if ((uint)payloadLength >= MaximumPayloadSize) throw new ArgumentException("The size of TRequest exceeds the maximum.");
		int responseLength = Unsafe.SizeOf<TResponse>();
		if ((uint)responseLength >= 65535) throw new ArgumentException("The size of TResponse exceeds the maximum.");
		int requestLength = Unsafe.SizeOf<SurfaceSerialHubRequestHeader>() + payloadLength;
		var buffer = ArrayPool<byte>.Shared.Rent(requestLength + responseLength);
		MemoryMarshal.Write(buffer, new SurfaceSerialHubRequestHeader(category, deviceId, instanceId, isSynchronous, commandId, (ushort)payloadLength));
		MemoryMarshal.Write(buffer.AsSpan(Unsafe.SizeOf<SurfaceSerialHubRequestHeader>()), payload);
		return SendFormattedRequestAsync<TResponse>(buffer, requestLength, responseLength, cancellationToken);
	}

	private async ValueTask<TResponse> SendFormattedRequestAsync<TResponse>(byte[] buffer, int requestLength, int responseLength, CancellationToken cancellationToken)
		where TResponse : unmanaged
	{
		try
		{
			int count = await SendRequestAsync(buffer.AsMemory(0, requestLength), buffer.AsMemory(requestLength, responseLength), cancellationToken).ConfigureAwait(false);
			if (count != Unsafe.SizeOf<TResponse>()) throw new InvalidDataException("The response does not have the expected size.");
			return MemoryMarshal.Read<TResponse>(buffer.AsSpan(requestLength));
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(buffer);
		}
	}

	private async ValueTask<int> SendRequestAsync(ReadOnlyMemory<byte> request, Memory<byte> responseBuffer, CancellationToken cancellationToken)
	{
		return await _device.IoControlAsync(SshSendCommandToTargetIoControlCode, request, responseBuffer, cancellationToken).ConfigureAwait(false);
	}

	public async ValueTask<byte> RegisterEvent(SurfaceSerialHubCategory category, byte slotId, CancellationToken cancellationToken)
	{
		var buffer = ArrayPool<byte>.Shared.Rent(10);
		try
		{
			MemoryMarshal.Write(buffer, new SurfaceSerialHubEventRegistrationRequest(category, false, slotId));
			int requestLength = Unsafe.SizeOf<SurfaceSerialHubEventRegistrationRequest>();
			int length = await _device.IoControlAsync(SshRegisterEventIoControlCode, buffer.AsMemory(0, requestLength), buffer.AsMemory(requestLength, 2), cancellationToken).ConfigureAwait(false);
			var response = buffer.AsSpan(requestLength, length);
			// The handler will return one byte if the input is composed of 2 bytes only. I am assuming this is some kind of legacy compatibility mode?
			if (response.Length != 2) throw new InvalidDataException();
			return response[1];
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(buffer);
		}
	}

	public async ValueTask UnregisterEvent(SurfaceSerialHubCategory category, byte slotId, byte queueId, CancellationToken cancellationToken)
	{
		var buffer = ArrayPool<byte>.Shared.Rent(10);
		try
		{
			MemoryMarshal.Write(buffer, new SurfaceSerialHubEventRegistrationRequest(category, false, slotId, queueId));
			int requestLength = Unsafe.SizeOf<SurfaceSerialHubEventRegistrationRequest>();
			int length = await _device.IoControlAsync(SshUnregisterEventIoControlCode, buffer.AsMemory(0, requestLength), buffer.AsMemory(requestLength, 2), cancellationToken).ConfigureAwait(false);
			var response = buffer.AsSpan(requestLength, length);
			if (response.Length != 2) throw new InvalidDataException();
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(buffer);
		}
	}

	/// <summary>Reads a pening event.</summary>
	/// <remarks>In order to avoid allocations, prefer the non-allocating <see cref="ReadPendingEvent(SurfaceSerialHubCategory, byte, byte, Memory{byte}, CancellationToken)"/> method.</remarks>
	/// <param name="category"></param>
	/// <param name="slotId"></param>
	/// <param name="queueId"></param>
	/// <param name="cancellationToken"></param>
	/// <returns></returns>
	public async ValueTask<SurfaceSerialHubNotificationResult> ReadPendingEvent(SurfaceSerialHubCategory category, byte slotId, byte queueId, CancellationToken cancellationToken)
	{
		const int RequestLength = 8;
		const int ResponseHeaderLength = 3;
		const int MinimumBufferLength = 256;
		Debug.Assert(Unsafe.SizeOf<SurfaceSerialHubEventRegistrationRequest>() == RequestLength);
		Debug.Assert(Unsafe.SizeOf<SurfaceSerialHubEventNotificationHeader>() == ResponseHeaderLength);
		var buffer = ArrayPool<byte>.Shared.Rent(MinimumBufferLength);
		try
		{
			MemoryMarshal.Write(buffer, new SurfaceSerialHubEventRegistrationRequest(category, false, slotId, queueId));
			int length = await _device.IoControlAsync(SshPendingReadRequestIoControlCode, buffer.AsMemory(0, RequestLength), buffer, cancellationToken).ConfigureAwait(false);
			var response = buffer.AsSpan(0, length);
			return new SurfaceSerialHubNotificationResult
			{
				Header = MemoryMarshal.Read<SurfaceSerialHubEventNotificationHeader>(response),
				Payload = response[ResponseHeaderLength..].ToArray()
			};
		}
		finally
		{
			ArrayPool<byte>.Shared.Return(buffer);
		}
	}

	/// <summary>Reads a pening event.</summary>
	/// <remarks>
	/// This methods delegates buffer allocation to the caller, but the <paramref name="buffer"/> will be used for both input and output purposes.
	/// Even if the operation fails, one should not assume the contents of the buffer to be unchanged.
	/// The returned <see cref="SurfaceSerialHubNotificationResult"/>'s <see cref="SurfaceSerialHubNotificationResult.Payload"/> will be a slice of
	/// the provided <paramref name="buffer"/>, therefore it must not been reused until the result has been read.
	/// </remarks>
	/// <param name="category"></param>
	/// <param name="slotId"></param>
	/// <param name="queueId"></param>
	/// <param name="buffer">A buffer provided for executing the operation. It will be used to hold the final results.</param>
	/// <param name="cancellationToken"></param>
	/// <returns></returns>
	/// <exception cref="ArgumentException"></exception>
	public async ValueTask<SurfaceSerialHubNotificationResult> ReadPendingEvent(SurfaceSerialHubCategory category, byte slotId, byte queueId, Memory<byte> buffer, CancellationToken cancellationToken)
	{
		if ((uint)buffer.Length < 8u) throw new ArgumentException("The buffer must be at least 8 bytes.");
		const int RequestLength = 8;
		const int ResponseHeaderLength = 3;
		Debug.Assert(Unsafe.SizeOf<SurfaceSerialHubEventRegistrationRequest>() == RequestLength);
		Debug.Assert(Unsafe.SizeOf<SurfaceSerialHubEventNotificationHeader>() == ResponseHeaderLength);
		MemoryMarshal.Write(buffer.Span, new SurfaceSerialHubEventRegistrationRequest(category, false, slotId, queueId));
		int length = await _device.IoControlAsync(SshPendingReadRequestIoControlCode, buffer[..RequestLength], buffer, cancellationToken).ConfigureAwait(false);
		var response = buffer[length..];
		return new SurfaceSerialHubNotificationResult
		{
			Header = MemoryMarshal.Read<SurfaceSerialHubEventNotificationHeader>(response.Span),
			Payload = response[ResponseHeaderLength..]
		};
	}
}

public static class SurfaceSerialHubExtensions
{
	extension(SurfaceSerialHubTransport transport)
	{
		public ValueTask<SurfaceSerialHubVersion> GetVersionAsync(CancellationToken cancellationToken)
			=> transport.SendRequestAsync<SurfaceSerialHubVersion>(SurfaceSerialHubCategory.SAM, 1, 0, true, 19, cancellationToken);

		public ValueTask<byte> GetFanCount(CancellationToken cancellationToken)
			=> transport.SendRequestAsync<byte>(SurfaceSerialHubCategory.FAN, 1, 0, true, 3, cancellationToken);

		public ValueTask<ushort> GetFanSpeed(byte fanId, CancellationToken cancellationToken)
			=> transport.SendRequestAsync<ushort>(SurfaceSerialHubCategory.FAN, 1, fanId, true, 1, cancellationToken);

		public ValueTask<DeviceStatus> GetBatteryDeviceStatus(CancellationToken cancellationToken)
			=> transport.SendRequestAsync<DeviceStatus>(SurfaceSerialHubCategory.BAT, 1, 0, true, 1, cancellationToken);

		public ValueTask<BatteryStatus> GetBatteryStatus(CancellationToken cancellationToken)
			=> transport.SendRequestAsync<BatteryStatus>(SurfaceSerialHubCategory.BAT, 1, 0, true, 3, cancellationToken);

		public async ValueTask<BatteryInformationExtendedRevision1> GetBatteryInformation(CancellationToken cancellationToken)
		{
			var buffer = ArrayPool<byte>.Shared.Rent(4096);
			try
			{
				MemoryMarshal.Write(buffer, new SurfaceSerialHubRequestHeader(SurfaceSerialHubCategory.BAT, 1, 0, true, 2, 0));
				int requestLength = Unsafe.SizeOf<SurfaceSerialHubRequestHeader>();
				int responseLength = await transport.SendRawRequestAsync(buffer.AsMemory(0, requestLength), buffer.AsMemory(requestLength), cancellationToken);
				if (responseLength < 8) throw new InvalidDataException();
				ReadOnlySpan<byte> response = buffer.AsSpan(requestLength, responseLength);
				byte revision = MemoryMarshal.Read<byte>(response);
				if (revision > 1) throw new InvalidOperationException($"Unsupported _BIC revision: {revision}.");
				int minimumExpectedSize = 1 + 16 * sizeof(uint) + 4;
				if (revision >= 1) minimumExpectedSize += sizeof(uint);
				if (responseLength < minimumExpectedSize) throw new InvalidDataException($"Response is to small for _BIX revision {revision}.");
				var remaining = response[1..];
				var powerUnit = (BatteryPowerUnit)ParseUInt32(ref remaining);
				uint designCapacity = ParseUInt32(ref remaining);
				uint lastFullChargeCapacity = ParseUInt32(ref remaining);
				var batteryTechnology = (BatteryTechnology)ParseUInt32(ref remaining);
				uint designVoltage = ParseUInt32(ref remaining);
				uint warningDesignCapacity = ParseUInt32(ref remaining);
				uint lowDesignCapacity = ParseUInt32(ref remaining);
				uint cycleCount = ParseUInt32(ref remaining);
				uint measurementAccuracy = ParseUInt32(ref remaining);
				uint maxSamplingTime = ParseUInt32(ref remaining);
				uint minSamplingTime = ParseUInt32(ref remaining);
				uint maxAveragingInterval = ParseUInt32(ref remaining);
				uint minAveragingInterval = ParseUInt32(ref remaining);
				uint batteryCapacityGranularity1 = ParseUInt32(ref remaining);
				uint batteryCapacityGranularity2 = ParseUInt32(ref remaining);
				string? modelNumber = ParseFixedLengthString(ref remaining, 21);
				string? serialNumber = ParseFixedLengthString(ref remaining, 11);
				string? batteryType = ParseFixedLengthString(ref remaining, 5);
				string? oemInformation = ParseFixedLengthString(ref remaining, 21);
				BatterySwappingCapability batterySwappingCapability;
				if (revision >= 1)
				{
					batterySwappingCapability = (BatterySwappingCapability)MemoryMarshal.Read<uint>(remaining);
				}
				else
				{
					batterySwappingCapability = default;
				}
				return new BatteryInformationExtendedRevision1
				{
					Revision = revision,
					PowerUnit = powerUnit,
					DesignCapacity = designCapacity,
					LastFullChargeCapacity = lastFullChargeCapacity,
					BatteryTechnology = batteryTechnology,
					DesignVoltage = designVoltage,
					WarningDesignCapacity = warningDesignCapacity,
					LowDesignCapacity = lowDesignCapacity,
					CycleCount = cycleCount,
					MeasurementAccuracy = measurementAccuracy,
					MaxSamplingTime = maxSamplingTime,
					MinSamplingTime = minSamplingTime,
					MaxAveragingInterval = maxAveragingInterval,
					MinAveragingInterval = minAveragingInterval,
					BatteryCapacityGranularity1 = batteryCapacityGranularity1,
					BatteryCapacityGranularity2 = batteryCapacityGranularity2,
					ModelNumber = modelNumber,
					SerialNumber = serialNumber,
					BatteryType = batteryType,
					OemInformation = oemInformation,
					BatterySwappingCapability = batterySwappingCapability,
				};
			}
			finally
			{
				ArrayPool<byte>.Shared.Return(buffer);
			}
		}

		public async ValueTask<bool> IsPsuConnected(CancellationToken cancellationToken)
			=> await transport.SendRequestAsync<uint>(SurfaceSerialHubCategory.BAT, 1, 0, true, 13, cancellationToken).ConfigureAwait(false) != 0;
	}

	private static uint ParseUInt32(ref ReadOnlySpan<byte> buffer)
	{
		uint value = MemoryMarshal.Read<uint>(buffer);
		buffer = buffer[sizeof(uint)..];
		return value;
	}

	private static string? ParseFixedLengthString(ref ReadOnlySpan<byte> buffer, int length)
	{
		string? result = ParseNullTerminatedAsciiString(buffer[0..length]);
		buffer = buffer[length..];
		return result;
	}

	private static string? ParseNullTerminatedAsciiString(ReadOnlySpan<byte> buffer)
	{
		int index = buffer.IndexOf((byte)0);
		if (index >= 0) buffer = buffer[..index];
		return buffer.Length > 0 ? Encoding.ASCII.GetString(buffer) : null;
	}

	private static string? ParseNullTerminatedAsciiString(ref ReadOnlySpan<byte> buffer)
	{
		int index = buffer.IndexOf((byte)0);
		ReadOnlySpan<byte> stringBuffer;
		if (index < 0)
		{
			stringBuffer = buffer;
			buffer = buffer[index..];
		}
		else
		{
			stringBuffer = buffer[..index];
			buffer = buffer[(index + 1)..];
		}
		return stringBuffer.Length > 0 ? Encoding.ASCII.GetString(stringBuffer) : null;
	}
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
public struct SurfaceSerialHubRequestHeader
{
	public SurfaceSerialHubCategory Category;
	public byte DeviceId;
	public byte InstanceId;
	private byte _isSynchronous;
	public bool IsSynchronous { readonly get => _isSynchronous != 0; set => _isSynchronous = value ? (byte)1 : (byte)0; }
	public byte CommandId;
	private byte _payloadSize0;
#pragma warning disable IDE0044 // Add readonly modifier
	private byte _payloadSize1;
#pragma warning restore IDE0044 // Add readonly modifier
	public ushort PayloadSize
	{
		get => Unsafe.ReadUnaligned<ushort>(ref _payloadSize0);
		set => Unsafe.WriteUnaligned(ref _payloadSize0, value);
	}

	public SurfaceSerialHubRequestHeader(SurfaceSerialHubCategory category, byte deviceId, byte instanceId, bool isSynchronous, byte commandId, ushort payloadSize)
	{
		Category = category;
		DeviceId = deviceId;
		InstanceId = instanceId;
		_isSynchronous = isSynchronous ? (byte)1 : (byte)0;
		CommandId = commandId;
		Unsafe.WriteUnaligned(ref _payloadSize0, payloadSize);
	}
}

[StructLayout(LayoutKind.Sequential, Pack = 1)]
internal struct SurfaceSerialHubEventRegistrationRequest
{
	public SurfaceSerialHubCategory Category;
	private byte _isSequenced;
	public bool IsSequenced { readonly get => _isSequenced != 0; set => _isSequenced = value ? (byte)1 : (byte)0; }
	public byte InstanceId;
	public byte QueueId;
	public SurfaceSerialHubCategory EventCategory;
	public byte EventDeviceId;
	public byte EventRegisterCommandId;
	public byte EventUnregisterCommandId;

	public SurfaceSerialHubEventRegistrationRequest(SurfaceSerialHubCategory category, bool isSequenced, byte instanceId)
	{
		Category = category;
		_isSequenced = isSequenced ? (byte)1 : (byte)0;
		InstanceId = instanceId;
	}

	public SurfaceSerialHubEventRegistrationRequest(SurfaceSerialHubCategory category, bool isSequenced, byte instanceId, byte queueId)
	{
		Category = category;
		_isSequenced = isSequenced ? (byte)1 : (byte)0;
		InstanceId = instanceId;
		QueueId = queueId;
	}

	public SurfaceSerialHubEventRegistrationRequest(SurfaceSerialHubCategory category, bool isSequenced, byte instanceId, byte queueId, SurfaceSerialHubCategory eventCategory, byte eventDeviceId, byte eventRegisterCommandId, byte eventUnregisterCommandId)
	{
		Category = category;
		_isSequenced = isSequenced ? (byte)1 : (byte)0;
		InstanceId = instanceId;
		QueueId = queueId;
		EventCategory = eventCategory;
		EventDeviceId = eventDeviceId;
		EventRegisterCommandId = eventRegisterCommandId;
		EventUnregisterCommandId = eventUnregisterCommandId;
	}
}

public struct SurfaceSerialHubEventNotificationHeader
{
	public SurfaceSerialHubCategory Category;
	public byte DeviceId;
	public byte CommandId;
}

public struct SurfaceSerialHubNotificationResult
{
	public SurfaceSerialHubEventNotificationHeader Header;
	public ReadOnlyMemory<byte> Payload;
}

public struct SurfaceSerialHubVersion
{
	public byte Variant;

	private byte _build0;
#pragma warning disable IDE0044 // Add readonly modifier
	private byte _build1;
#pragma warning restore IDE0044 // Add readonly modifier
	public ushort Build
	{
		get => Unsafe.ReadUnaligned<ushort>(ref _build0);
		set => Unsafe.WriteUnaligned(ref _build0, value);
	}

	public byte Major;

	public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{Major}.{Build}.{Variant}");
}

public enum SurfaceSerialHubCategory : byte
{
	SAM = 0x01,
	BAT = 0x02,
	TMP = 0x03,
	PMC = 0x04,
	FAN = 0x05,
	PoM = 0x06,
	DBG = 0x07,
	KBD = 0x08,
	FWU = 0x09,
	UNI = 0x0A,
	LPC = 0x0B,
	TCL = 0x0C,
	SFL = 0x0D,
	KIP = 0x0E,
	EXT = 0x0F,
	BLD = 0x10,
	BAS = 0x11,
	SEN = 0x12,
	SRQ = 0x13,
	MCU = 0x14,
	HID = 0x15,
	TCH = 0x16,
	BKL = 0x17,
	TAM = 0x18,
	// NB: The SSH driver names two categories as ACC, therefore, we have to differentiate them somehow, but they would show up as ACC in logs.
	ACC0 = 0x19,
	UFI = 0x1A,
	USC = 0x1B,
	PEN = 0x1C,
	VID = 0x1D,
	AUD = 0x1E,
	SMC = 0x1F,
	KPD = 0x20,
	REG = 0x21,
	SPT = 0x22,
	SYS = 0x23,
	ACC1 = 0x24,
	SHB = 0x25,
	POS = 0x26
}
