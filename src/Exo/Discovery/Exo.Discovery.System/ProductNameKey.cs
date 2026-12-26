namespace Exo.Discovery;

public readonly record struct ProductNameKey
{
	public ProductNameKey(string manufacturer, string product)
	{
		Manufacturer = manufacturer ?? throw new ArgumentNullException(nameof(manufacturer));
		Product = product ?? throw new ArgumentNullException(nameof(product));
	}

	public readonly string Manufacturer { get; init; }
	public readonly string Product { get; init; }
}
