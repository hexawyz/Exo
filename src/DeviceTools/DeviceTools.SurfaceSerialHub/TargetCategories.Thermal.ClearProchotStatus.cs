using DeviceTools.SurfaceSerialHub.CommandModel;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Thermal
	{
		public sealed partial class ClearProchotStatus
		{
			public readonly struct Request(ProchotReasons reason) : ISurfaceSerialHubRequestMessage<Thermal, ClearProchotStatus, Request>
			{
				public readonly ProchotReasons Reason = reason;
			}
		}
	}
}
