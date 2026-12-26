using System.Collections.Immutable;

namespace Exo.Discovery;

[TypeId(0x84FF5DA5, 0xE6D3, 0x49BD, 0x9C, 0x3A, 0x89, 0x86, 0x10, 0x52, 0xDD, 0x29)]
public readonly struct MotherboardDriverFactoryDetails
{
	public ImmutableArray<ProductNameKey> Products { get; init; } = [];
	public ImmutableArray<ManufacturerNameKey> Manufacturers { get; init; } = [];

	public MotherboardDriverFactoryDetails() { }
}
