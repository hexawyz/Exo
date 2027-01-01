using DeviceTools.SurfaceSerialHub.CommandModel;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Thermal
	{
		public sealed partial class SetProchotTripPoint
		{
			public readonly struct Request(ushort temperature) : ISurfaceSerialHubRequestMessage<Thermal, SetProchotTripPoint, Request>
			{
				public readonly ushort Temperature = temperature;
			}
		}
	}
}
