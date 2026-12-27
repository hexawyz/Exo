namespace DeviceTools.Acpi;

public struct BatteryStatus
{
	/// <summary>Charging state of the battery.</summary>
	/// <remarks><see cref="BatteryState.Charging"/> and <see cref="BatteryState.Discharging"/> are mutually exclusive.</remarks>
	public BatteryState State;
	/// <summary></summary>
	/// <remarks>Expressed in mW or mA depending on the Power Unit. <see cref="uint.MaxValue"/> indicates unknown voltage.</remarks>
	public uint PresentRate;
	/// <summary>Estimated remaining battery capacity.</summary>
	/// <remarks>Expressed in mWh or mAh depending on the Power Unit. <see cref="uint.MaxValue"/> indicates unknown voltage.</remarks>
	public uint RemainingCapacity;
	/// <summary>Voltage across the battery's terminals.</summary>
	/// <remarks>Expressed in mV. <see cref="uint.MaxValue"/> indicates unknown voltage.</remarks>
	public uint PresentVoltage;
}
