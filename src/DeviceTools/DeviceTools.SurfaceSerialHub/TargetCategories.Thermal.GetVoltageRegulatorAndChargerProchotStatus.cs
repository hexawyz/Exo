using DeviceTools.SurfaceSerialHub.CommandModel;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Thermal
	{
		public sealed partial class GetVoltageRegulatorAndChargerProchotStatus
		{
			public readonly struct Response : ISurfaceSerialHubResponseMessage<Thermal, GetVoltageRegulatorAndChargerProchotStatus, Response>
			{
				public readonly VoltageRegulatorAndChargerProchotReason Reason;
			}
		}
	}
}
