using System.Runtime.InteropServices;
using System.Text;

namespace DeviceTools.SurfaceSerialHub.NativeTypes;

internal interface IFixedString
{
}

public static class FixedStringHelpers
{
	private static ReadOnlySpan<byte> GetBuffer<TFixedString>(in TFixedString s)
		where TFixedString : unmanaged, IFixedString
	{
		return MemoryMarshal.AsBytes(new ReadOnlySpan<TFixedString>(in s));
	}

	internal static int GetLength<TFixedString>(in TFixedString s)
		where TFixedString : unmanaged, IFixedString
	{
		var buffer = GetBuffer(s);
		int length = buffer.IndexOf((byte)0);
		return length < 0 ? buffer.Length : length;
	}

	internal static string? ToString<TFixedString>(in TFixedString s)
		where TFixedString : unmanaged, IFixedString
	{
		var buffer = GetBuffer(s);
		int index = buffer.IndexOf((byte)0);
		if (index >= 0) buffer = buffer[..index];
		return buffer.Length > 0 ? Encoding.ASCII.GetString(buffer) : null;
	}
}

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 5)]
public readonly struct FixedString5 : IFixedString
{
	public readonly int GetLength() => FixedStringHelpers.GetLength(in this);
	public readonly override string? ToString() => FixedStringHelpers.ToString(in this);
}

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 11)]
public readonly struct FixedString11 : IFixedString
{
	public readonly int GetLength() => FixedStringHelpers.GetLength(in this);
	public readonly override string? ToString() => FixedStringHelpers.ToString(in this);
}

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 21)]
public readonly struct FixedString21 : IFixedString
{
	public readonly int GetLength() => FixedStringHelpers.GetLength(in this);
	public readonly override string? ToString() => FixedStringHelpers.ToString(in this);
}

