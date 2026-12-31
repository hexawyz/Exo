using System.Globalization;
using DeviceTools.SurfaceSerialHub.CommandModel;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Fan
	{
		public partial class GetFanCount
		{
			public struct Response : ISurfaceSerialHubResponseMessage<Fan, GetFanCount, Response>
			{
				public byte FanCount;

				public override string ToString() => FanCount.ToString(CultureInfo.InvariantCulture);
			}
		}
	}
}
