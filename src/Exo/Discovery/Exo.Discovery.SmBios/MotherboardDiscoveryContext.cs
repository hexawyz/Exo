using System.Collections.Immutable;
using DeviceTools.Firmware;

namespace Exo.Discovery;

public sealed class MotherboardDiscoveryContext : IComponentDiscoveryContext<MotherboardDeviceKey, MotherboardDriverCreationContext>
{
	private readonly SystemManagementBiosMotherboardDiscoverySubsystem _discoverySubsystem;
	public ImmutableArray<MotherboardDeviceKey> DiscoveredKeys { get; }
	private readonly Guid _factoryId;

	public MotherboardDiscoveryContext
	(
		SystemManagementBiosMotherboardDiscoverySubsystem discoverySubsystem,
		int baseboardIndex,
		Guid factoryId
	)
	{
		_discoverySubsystem = discoverySubsystem;
		DiscoveredKeys = [(MotherboardDeviceKey)baseboardIndex];
		_factoryId = factoryId;
	}

	public async ValueTask<ComponentCreationParameters<MotherboardDeviceKey, MotherboardDriverCreationContext>> PrepareForCreationAsync(CancellationToken cancellationToken)
	{
		return new ComponentCreationParameters<MotherboardDeviceKey, MotherboardDriverCreationContext>(DiscoveredKeys, new(_discoverySubsystem, DiscoveredKeys), [_factoryId]);
	}
}
