namespace DeviceTools.Acpi;

[Flags]
public enum BatteryState : uint
{
	/// <summary>Indicates that the battery is discharging.</summary>
	Discharging = 0b0001,
	/// <summary>Indicates that the battery is charging.</summary>
	Charging = 0b0010,
	/// <summary>Indicates that the battery is in the critical energy state.</summary>
	Critical = 0b0100,
	/// <summary>Indicates that the battery is in the Battery Charge Limiting state.</summary>
	ChargeLimiting = 0b1000,
}
