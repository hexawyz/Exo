using DeviceTools.SurfaceSerialHub.CommandModel;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Thermal
	{
		public sealed partial class GetProchotStatus
		{
			public readonly struct Response : ISurfaceSerialHubResponseMessage<Thermal, GetProchotStatus, Response>
			{
				public readonly ProchotReasons Reason;
			}
		}
	}
}
