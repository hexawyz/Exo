namespace DeviceTools.Acpi;

public struct BatteryInformationHeader
{
	public BatteryPowerUnit PowerUnit;
	public uint DesignCapacity;
	public uint LastFullChargeCapacity;
	public BatteryTechnology BatteryTechnology;
	public uint DesignVoltage;
	public uint WarningDesignCapacity;
	public uint LowDesignCapacity;
	public uint BatteryCapacityGranularity1;
	public uint BatteryCapacityGranularity2;
	public string ModelNumber;
	public string SerialNumber;
	public string BatteryType;
	public string OemInformation;
}
