using System.Runtime.InteropServices;
using DeviceTools.SurfaceSerialHub.CommandModel;
using DeviceTools.SurfaceSerialHub.NativeTypes;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Thermal
	{
		public sealed partial class GetSensorsInformation
		{
			[StructLayout(LayoutKind.Sequential, Pack = 1)]
			public readonly struct Response : ISurfaceSerialHubResponseMessage<Thermal, GetSensorsInformation, Response>
			{
				public readonly ushort Version;
				public readonly ushort ProfileCount;
				public readonly InlineByteArray51 InstanceIds;
			}
		}
	}
}
