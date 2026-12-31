using DeviceTools.SurfaceSerialHub.CommandModel;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface SurfaceAggregatorModule
	{
		public sealed partial class GetFirmwareVersion : ISurfaceSerialHubResponseCommand<SurfaceAggregatorModule, GetFirmwareVersion, GetFirmwareVersion.Response>, ISurfaceSerialHubCommandWithoutInstanceId
		{
			public static byte CommandId => 19;
			private GetFirmwareVersion() { }
		}
	}
}
