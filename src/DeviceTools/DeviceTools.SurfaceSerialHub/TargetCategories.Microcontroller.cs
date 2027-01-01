using DeviceTools.SurfaceSerialHub.CommandModel;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Microcontroller
	{
		public sealed partial class AssertProchot : ISurfaceSerialHubBasicCommand<Microcontroller, AssertProchot>, ISurfaceSerialHubCommandWithoutInstanceId
		{
			public static byte CommandId => 20;
			static bool ISurfaceSerialHubCommand.IsSynchronous => false;
			private AssertProchot() { }
		}

		public sealed partial class DeassertProchot : ISurfaceSerialHubBasicCommand<Microcontroller, DeassertProchot>, ISurfaceSerialHubCommandWithoutInstanceId
		{
			public static byte CommandId => 21;
			static bool ISurfaceSerialHubCommand.IsSynchronous => false;
			private DeassertProchot() { }
		}
	}
}
