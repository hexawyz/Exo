using System.Globalization;
using System.Runtime.CompilerServices;

namespace DeviceTools.SurfaceSerialHub;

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
