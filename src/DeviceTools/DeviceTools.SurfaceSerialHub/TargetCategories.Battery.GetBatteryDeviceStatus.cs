using DeviceTools.Acpi;
using DeviceTools.SurfaceSerialHub.CommandModel;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Battery
	{
		public sealed partial class GetBatteryDeviceStatus
		{
			public readonly struct Response: ISurfaceSerialHubResponseMessage<Battery, GetBatteryDeviceStatus, Response>
			{
				public readonly DeviceStatus Status;
			}
		}
	}
}
