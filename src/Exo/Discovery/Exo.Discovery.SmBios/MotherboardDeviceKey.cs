namespace Exo.Discovery;

public readonly struct MotherboardDeviceKey : IEquatable<MotherboardDeviceKey>
{
	private readonly int _index;

	private MotherboardDeviceKey(int index) => _index = index;

	public override bool Equals(object? obj) => obj is MotherboardDeviceKey key && Equals(key);
	public bool Equals(MotherboardDeviceKey other) => _index == other._index;
	public override int GetHashCode() => HashCode.Combine(_index);

	public static implicit operator MotherboardDeviceKey(int index) => new(index);
	public static explicit operator int(MotherboardDeviceKey key) => key._index;

	public static bool operator ==(MotherboardDeviceKey left, MotherboardDeviceKey right) => left.Equals(right);
	public static bool operator !=(MotherboardDeviceKey left, MotherboardDeviceKey right) => !(left == right);
}
