using DeviceTools.SurfaceSerialHub.CommandModel;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Thermal
	{
		public sealed partial class GetTemperature : ISurfaceSerialHubResponseCommand<Thermal, GetTemperature, GetTemperature.Response>, ISurfaceSerialHubCommandWithInstanceId
		{
			public static byte CommandId => 1;
			private GetTemperature() { }
		}

		public sealed partial class GetSensorsInformation : ISurfaceSerialHubResponseCommand<Thermal, GetSensorsInformation, GetSensorsInformation.Response>, ISurfaceSerialHubCommandWithoutInstanceId
		{
			public static byte CommandId => 13;
			private GetSensorsInformation() { }
		}

		public sealed partial class GetSensorInformation : ISurfaceSerialHubResponseCommand<Thermal, GetSensorInformation, GetSensorInformation.Response>, ISurfaceSerialHubCommandWithInstanceId
		{
			public static byte CommandId => 14;
			private GetSensorInformation() { }
		}

		public sealed partial class GetProchotStatus : ISurfaceSerialHubResponseCommand<Thermal, GetProchotStatus, GetProchotStatus.Response>, ISurfaceSerialHubCommandWithoutInstanceId
		{
			public static byte CommandId => 26;
			private GetProchotStatus() { }
		}

		public sealed partial class ClearProchotStatus : ISurfaceSerialHubRequestCommand<Thermal, ClearProchotStatus, ClearProchotStatus.Request>, ISurfaceSerialHubCommandWithoutInstanceId
		{
			public static byte CommandId => 30;
			static bool ISurfaceSerialHubCommand.IsSynchronous => false;
			private ClearProchotStatus() { }
		}

		public sealed partial class GetVoltageRegulatorAndChargerProchotStatus : ISurfaceSerialHubResponseCommand<Thermal, GetVoltageRegulatorAndChargerProchotStatus, GetVoltageRegulatorAndChargerProchotStatus.Response>, ISurfaceSerialHubCommandWithoutInstanceId
		{
			public static byte CommandId => 31;
			private GetVoltageRegulatorAndChargerProchotStatus() { }
		}

		public sealed partial class SetProchotTripPoint : ISurfaceSerialHubRequestCommand<Thermal, SetProchotTripPoint, SetProchotTripPoint.Request>, ISurfaceSerialHubCommandWithoutInstanceId
		{
			public static byte CommandId => 37;
			static bool ISurfaceSerialHubCommand.IsSynchronous => false;
			private SetProchotTripPoint() { }
		}
	}
}
