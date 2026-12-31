using DeviceTools.SurfaceSerialHub.CommandModel;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Battery
	{
		public sealed partial class GetBatteryDeviceStatus : ISurfaceSerialHubResponseCommand<Battery, GetBatteryDeviceStatus, GetBatteryDeviceStatus.Response>, ISurfaceSerialHubCommandWithoutInstanceId
		{
			public static byte CommandId => 1;
			private GetBatteryDeviceStatus() { }
		}

		public sealed partial class GetBatteryInformation : ISurfaceSerialHubResponseCommand<Battery, GetBatteryInformation, GetBatteryInformation.Response>, ISurfaceSerialHubCommandWithoutInstanceId
		{
			public static byte CommandId => 2;
			private GetBatteryInformation() { }
		}

		public sealed partial class GetBatteryStatus : ISurfaceSerialHubResponseCommand<Battery, GetBatteryStatus, GetBatteryStatus.Response>, ISurfaceSerialHubCommandWithoutInstanceId
		{
			public static byte CommandId => 3;
			private GetBatteryStatus() { }
		}

		public sealed partial class IsPsuConnected : ISurfaceSerialHubResponseCommand<Battery, IsPsuConnected, IsPsuConnected.Response>, ISurfaceSerialHubCommandWithoutInstanceId
		{
			public static byte CommandId => 13;
			private IsPsuConnected() { }
		}
	}
}
