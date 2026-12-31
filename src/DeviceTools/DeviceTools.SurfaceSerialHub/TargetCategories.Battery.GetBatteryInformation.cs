using System.Runtime.InteropServices;
using DeviceTools.Acpi;
using DeviceTools.SurfaceSerialHub.CommandModel;
using DeviceTools.SurfaceSerialHub.NativeTypes;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Battery
	{
		public sealed partial class GetBatteryInformation
		{
			[StructLayout(LayoutKind.Sequential, Pack = 1)]
			public struct Response : ISurfaceSerialHubResponseMessage<Battery, GetBatteryInformation, Response>
			{
				public byte Revision;
				public BatteryPowerUnit PowerUnit;
				public uint DesignCapacity;
				public uint LastFullChargeCapacity;
				public BatteryTechnology BatteryTechnology;
				public uint DesignVoltage;
				public uint WarningDesignCapacity;
				public uint LowDesignCapacity;
				public uint CycleCount;
				public uint MeasurementAccuracy;
				public uint MaxSamplingTime;
				public uint MinSamplingTime;
				public uint MaxAveragingInterval;
				public uint MinAveragingInterval;
				public uint BatteryCapacityGranularity1;
				public uint BatteryCapacityGranularity2;
				public FixedString21 ModelNumber;
				public FixedString11 SerialNumber;
				public FixedString5 BatteryType;
				public FixedString21 OemInformation;

				public BatteryInformationExtended ToBatteryInformation()
					=> new()
					{
						Revision = Revision,
						PowerUnit = PowerUnit,
						DesignCapacity = DesignCapacity,
						LastFullChargeCapacity = LastFullChargeCapacity,
						BatteryTechnology = BatteryTechnology,
						DesignVoltage = DesignVoltage,
						WarningDesignCapacity = WarningDesignCapacity,
						LowDesignCapacity = LowDesignCapacity,
						CycleCount = CycleCount,
						MeasurementAccuracy = MeasurementAccuracy,
						MaxSamplingTime = MaxSamplingTime,
						MinSamplingTime = MinSamplingTime,
						MaxAveragingInterval = MaxAveragingInterval,
						MinAveragingInterval = MinAveragingInterval,
						BatteryCapacityGranularity1 = BatteryCapacityGranularity1,
						BatteryCapacityGranularity2 = BatteryCapacityGranularity2,
						ModelNumber = ModelNumber.ToString(),
						SerialNumber = SerialNumber.ToString(),
						BatteryType = BatteryType.ToString(),
						OemInformation = OemInformation.ToString(),
					};
			}
		}
	}
}
