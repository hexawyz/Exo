using System.Collections.Immutable;
using DeviceTools.Firmware;
using Microsoft.Extensions.Logging;

namespace Exo.Discovery;

public sealed class MotherboardDriverCreationContext : DriverCreationContext
{
	private readonly SystemManagementBiosMotherboardDiscoverySubsystem _discoverySubsystem;

	public ImmutableArray<MotherboardDeviceKey> Keys { get; }
	public SmBios SmBios => _discoverySubsystem.SmBios;
	public SmBios.Structure.BaseboardInformation Baseboard => SmBios.BaseboardInformations[(int)Keys[0]];
	public string? Manufacturer => Baseboard.Manufacturer;
	public string? Product => Baseboard.Product;
	public string? SerialNumber => Baseboard.SerialNumber;

	protected override INestedDriverRegistryProvider NestedDriverRegistryProvider => _discoverySubsystem.DriverRegistry;
	public override ILoggerFactory LoggerFactory => _discoverySubsystem.LoggerFactory;

	public MotherboardDriverCreationContext
	(
		SystemManagementBiosMotherboardDiscoverySubsystem discoverySubsystem,
		ImmutableArray<MotherboardDeviceKey> keys
	)
	{
		_discoverySubsystem = discoverySubsystem;
		Keys = keys;
	}
}
