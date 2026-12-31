using DeviceTools.SurfaceSerialHub.CommandModel;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Thermal
	{
		public sealed partial class GetTemperature : ISurfaceSerialHubResponseCommand<Thermal, GetTemperature, GetTemperature.Response>, ISurfaceSerialHubCommandWithInstanceId
		{
			static byte ISurfaceSerialHubCommand.CommandId => 1;
			private GetTemperature() { }
		}

		public sealed partial class GetSensorsInformation : ISurfaceSerialHubResponseCommand<Thermal, GetSensorsInformation, GetSensorsInformation.Response>, ISurfaceSerialHubCommandWithoutInstanceId
		{
			static byte ISurfaceSerialHubCommand.CommandId => 13;
			private GetSensorsInformation() { }
		}

		public sealed partial class GetSensorInformation : ISurfaceSerialHubResponseCommand<Thermal, GetSensorInformation, GetSensorInformation.Response>, ISurfaceSerialHubCommandWithInstanceId
		{
			static byte ISurfaceSerialHubCommand.CommandId => 14;
			private GetSensorInformation() { }
		}
	}
}
