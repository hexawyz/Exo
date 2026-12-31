using DeviceTools.Acpi;
using DeviceTools.SurfaceSerialHub.CommandModel;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Battery
	{
		public sealed partial class GetBatteryStatus
		{
			public readonly struct Response : ISurfaceSerialHubResponseMessage<Battery, GetBatteryStatus, Response>
			{
				public readonly BatteryStatus Status;
			}
		}
	}
}
