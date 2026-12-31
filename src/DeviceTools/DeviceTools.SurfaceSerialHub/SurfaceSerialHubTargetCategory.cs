namespace DeviceTools.SurfaceSerialHub;

public enum SurfaceSerialHubTargetCategory : byte
{
	/// <summary>SAM</summary>
	SurfaceAggregatorModule = 0x01,
	/// <summary>BAT</summary>
	Battery = 0x02,
	/// <summary>TMP</summary>
	Thermal = 0x03,
	/// <summary>PMC</summary>
	Power = 0x04,
	/// <summary>FAN</summary>
	Fan = 0x05,
	/// <summary>PoM</summary>
	PoM = 0x06,
	/// <summary>DBG</summary>
	Debug = 0x07,
	/// <summary>KBD</summary>
	Keyboard = 0x08,
	/// <summary>FWU</summary>
	FirmwareUpdate = 0x09,
	/// <summary>UNI</summary>
	UnitTest = 0x0A,
	/// <summary>LPC</summary>
	LowPinCount = 0x0B,
	/// <summary>TCL</summary>
	Log = 0x0C,
	/// <summary>SFL</summary>
	SurfLink = 0x0D,
	/// <summary>KIP</summary>
	KeyboardInterfaceProcessor = 0x0E,
	/// <summary>EXT</summary>
	Extension = 0x0F,
	/// <summary>BLD</summary>
	Blade = 0x10,
	/// <summary>BAS</summary>
	Base = 0x11,
	/// <summary>SEN</summary>
	Sensor = 0x12,
	/// <summary>SRQ</summary>
	SecurityRequest = 0x13,
	/// <summary>MCU</summary>
	Microcontroller = 0x14,
	/// <summary>HID</summary>
	Hid = 0x15,
	/// <summary>TCH</summary>
	Touchpad = 0x16,
	/// <summary>BKL</summary>
	Backlight = 0x17,
	/// <summary>TAM</summary>
	TAM = 0x18,
	/// <summary>ACC</summary>
	Accessory = 0x19,
	/// <summary>UFI</summary>
	Uefi = 0x1A,
	/// <summary>USC</summary>
	UsbC = 0x1B,
	/// <summary>PEN</summary>
	Pen = 0x1C,
	/// <summary>VID</summary>
	Video = 0x1D,
	/// <summary>AUD</summary>
	Audio = 0x1E,
	/// <summary>SMC</summary>
	SystemManagementController = 0x1F,
	/// <summary>KPD</summary>
	Keypad = 0x20,
	/// <summary>REG</summary>
	HostRegister = 0x21,
	/// <summary>SPT</summary>
	SurfacePowerTracker = 0x22,
	/// <summary>SYS</summary>
	System = 0x23,
	/// <summary>ACC</summary>
	AccessorySecurity = 0x24,
	/// <summary>SHB</summary>
	SensorHub = 0x25,
	/// <summary>POS</summary>
	Posture = 0x26
}
