using DeviceTools.SurfaceSerialHub.CommandModel;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Fan
	{
		public sealed partial class GetFanSpeed : ISurfaceSerialHubResponseCommand<Fan, GetFanSpeed, GetFanSpeed.Response>, ISurfaceSerialHubCommandWithInstanceId
		{
			static byte ISurfaceSerialHubCommand.CommandId => 1;
			private GetFanSpeed() { }
		}

		public sealed partial class GetFanCount : ISurfaceSerialHubResponseCommand<Fan, GetFanCount, GetFanCount.Response>, ISurfaceSerialHubCommandWithoutInstanceId
		{
			static byte ISurfaceSerialHubCommand.CommandId => 3;
			private GetFanCount() { }
		}
	}
}
