using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

namespace DeviceTools.SurfaceSerialHub.NativeTypes;

internal interface IFixedString
{
}

internal interface IVariableFixedArray<T>
	where T : unmanaged
{
}

public static class FixedStringHelpers
{
	private static ReadOnlySpan<byte> GetBuffer<TFixedString>(in TFixedString s)
		where TFixedString : unmanaged, IFixedString
		=> MemoryMarshal.AsBytes(new ReadOnlySpan<TFixedString>(in s));

	internal static ReadOnlySpan<byte> AsSpan<TFixedString>(in TFixedString s)
		where TFixedString : unmanaged, IFixedString
	{
		var buffer = GetBuffer(in s);
		int length = buffer.IndexOf((byte)0);
		return length >= 0 ? buffer[..length] : buffer;
	}

	public static ReadOnlySpan<byte> AsSpan(this in FixedString5 array)
		=> AsSpan<FixedString5>(in array);

	public static ReadOnlySpan<byte> AsSpan(this in FixedString11 array)
		=> AsSpan<FixedString11>(in array);

	public static ReadOnlySpan<byte> AsSpan(this in FixedString18 array)
		=> AsSpan<FixedString18>(in array);

	public static ReadOnlySpan<byte> AsSpan(this in FixedString21 array)
		=> AsSpan<FixedString21>(in array);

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

public static class InlineArrayHelpers
{
	private static ReadOnlySpan<byte> GetBuffer<TFixedArray>(in TFixedArray s)
		where TFixedArray : unmanaged, IVariableFixedArray<byte>
		=> MemoryMarshal.AsBytes(new ReadOnlySpan<TFixedArray>(in s));

	internal static ReadOnlySpan<byte> AsSpan<TFixedArray>(in TFixedArray s)
		where TFixedArray : unmanaged, IVariableFixedArray<byte>
	{
		var buffer = GetBuffer(in s);
		int length = buffer.IndexOf((byte)0);
		return length >= 0 ? buffer[..length] : buffer;
	}

	public static ReadOnlySpan<byte> AsSpan(this in InlineByteArray51 array)
		=> AsSpan<InlineByteArray51>(in array);

	internal static int GetLength<TFixedArray>(in TFixedArray s)
		where TFixedArray : unmanaged, IVariableFixedArray<byte>
	{
		var buffer = GetBuffer(in s);
		int length = buffer.IndexOf((byte)0);
		return length < 0 ? buffer.Length : length;
	}

	internal static byte Get<TFixedArray>(in TFixedArray s, int index)
		where TFixedArray : unmanaged, IVariableFixedArray<byte>
		=> AsSpan(in s)[index];

	internal static void CopyTo<TFixedArray>(in TFixedArray s, byte[] array)
		where TFixedArray : unmanaged, IVariableFixedArray<byte>
		=> AsSpan(in s).CopyTo(array);

	internal static byte[] ToArray<TFixedArray>(in TFixedArray s)
		where TFixedArray : unmanaged, IVariableFixedArray<byte>
		=> AsSpan(in s).ToArray();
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

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 18)]
public readonly struct FixedString18 : IFixedString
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

[StructLayout(LayoutKind.Sequential, Pack = 1, Size = 51)]
public readonly struct InlineByteArray51 : IVariableFixedArray<byte>
{
	public byte this[int index] => InlineArrayHelpers.Get(in this, index);
	public int GetLength() => InlineArrayHelpers.GetLength(in this);
	public byte[] ToArray() => InlineArrayHelpers.ToArray(in this);
}
