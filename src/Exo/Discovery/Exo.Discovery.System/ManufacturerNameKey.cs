namespace Exo.Discovery;

public readonly record struct ManufacturerNameKey
{
	public ManufacturerNameKey(string manufacturer)
	{
		Manufacturer = manufacturer ?? throw new ArgumentNullException(nameof(manufacturer));
	}

	public readonly string Manufacturer { get; init; }
}
