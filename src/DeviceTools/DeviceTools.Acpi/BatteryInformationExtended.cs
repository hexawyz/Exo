namespace DeviceTools.Acpi;

public struct BatteryInformationExtended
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
	public string? ModelNumber;
	public string? SerialNumber;
	public string? BatteryType;
	public string? OemInformation;
}

public struct BatteryInformationExtendedRevision1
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
	public string? ModelNumber;
	public string? SerialNumber;
	public string? BatteryType;
	public string? OemInformation;
	public BatterySwappingCapability BatterySwappingCapability;
}
