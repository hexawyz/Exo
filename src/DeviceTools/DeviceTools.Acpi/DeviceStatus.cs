namespace DeviceTools.Acpi;

[Flags]
public enum DeviceStatus
{
	None = 0,
	Present = 0b00001,
	Enabled = 0b00010,
	ShowInUi = 0b00100,
	Functioning = 0b01000,
	BatteryPresent = 0b10000,
}
