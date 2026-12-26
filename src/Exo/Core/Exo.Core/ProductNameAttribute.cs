namespace Exo;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class ProductNameAttribute(string manufacturer, string product) : Attribute
{
	public string Manufacturer { get; } = manufacturer ?? throw new ArgumentNullException(nameof(manufacturer));
	public string Product { get; } = product ?? throw new ArgumentNullException(nameof(product));
}
