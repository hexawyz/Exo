using System.Globalization;
using DeviceTools.SurfaceSerialHub.CommandModel;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Fan
	{
		public partial class GetFanSpeed
		{
			public struct Response : ISurfaceSerialHubResponseMessage<Fan, GetFanSpeed, Response>
			{
				public ushort RotationsPerMinute;

				public override string ToString() => string.Create(CultureInfo.InvariantCulture, $"{RotationsPerMinute} RPM");
			}
		}
	}
}
