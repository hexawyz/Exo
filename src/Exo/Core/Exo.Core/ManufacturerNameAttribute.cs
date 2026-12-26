namespace Exo;

[AttributeUsage(AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
public sealed class ManufacturerNameAttribute(string manufacturer) : Attribute
{
	public string Manufacturer { get; } = manufacturer ?? throw new ArgumentNullException(nameof(manufacturer));
}
