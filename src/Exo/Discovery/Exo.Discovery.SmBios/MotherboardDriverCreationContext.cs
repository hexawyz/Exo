using System.Collections.Immutable;
using DeviceTools.Firmware;
using Microsoft.Extensions.Logging;

namespace Exo.Discovery;

public sealed class MotherboardDriverCreationContext : DriverCreationContext
{
	private readonly SystemManagementBiosMotherboardDiscoverySubsystem _discoverySubsystem;

	public ImmutableArray<MotherboardDeviceKey> DiscoveredKeys { get; }
	public SmBios SmBios => _discoverySubsystem.SmBios;
	public SmBios.Structure.BaseboardInformation Baseboard => SmBios.BaseboardInformations[(int)DiscoveredKeys[0]];

	protected override INestedDriverRegistryProvider NestedDriverRegistryProvider => _discoverySubsystem.DriverRegistry;
	public override ILoggerFactory LoggerFactory => _discoverySubsystem.LoggerFactory;

	public MotherboardDriverCreationContext
	(
		SystemManagementBiosMotherboardDiscoverySubsystem discoverySubsystem,
		ImmutableArray<MotherboardDeviceKey> discoveredKeys
	)
	{
		_discoverySubsystem = discoverySubsystem;
		DiscoveredKeys = discoveredKeys;
	}
}
