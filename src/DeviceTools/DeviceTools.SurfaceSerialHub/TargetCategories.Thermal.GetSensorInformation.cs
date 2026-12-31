using System.Runtime.InteropServices;
using DeviceTools.SurfaceSerialHub.CommandModel;
using DeviceTools.SurfaceSerialHub.NativeTypes;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Thermal
	{
		public sealed partial class GetSensorInformation
		{
			[StructLayout(LayoutKind.Sequential, Pack = 1)]
			public readonly struct Response : ISurfaceSerialHubResponseMessage<Thermal, GetSensorInformation, Response>
			{
				public readonly ushort Version;
				public readonly byte SensorType;
				public readonly FixedString18 SensorName;
			}
		}
	}
}
