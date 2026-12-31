using DeviceTools.SurfaceSerialHub;
using Microsoft.Extensions.Logging;

namespace Exo.Devices.Microsoft.Surface;

internal static partial class LoggerExtensions
{
	[LoggerMessage(Level = LogLevel.Information, Message = "Surface Serial Hub Firmware Version is {Version}.")]
	public static partial void SurfaceSerialHubFirmwareVersion(this ILogger logger, TargetCategories.SurfaceAggregatorModule.GetFirmwareVersion.Response version);

	[LoggerMessage(Level = LogLevel.Information, Message = "Device has a battery.")]
	public static partial void SurfaceSerialHubBatteryFound(this ILogger logger);

	[LoggerMessage(Level = LogLevel.Information, Message = "Device has {TemperatureSensorCount} temperature sensors.")]
	public static partial void SurfaceSerialHubTemperatureSensorCount(this ILogger logger, byte temperatureSensorCount);

	[LoggerMessage(Level = LogLevel.Debug, Message = "Temperature sensor {TemperatureSensorIndex} is {TemperatureSensorName}.")]
	public static partial void SurfaceSerialHubTemperatureSensorName(this ILogger logger, byte temperatureSensorIndex, string? temperatureSensorName);

	[LoggerMessage(Level = LogLevel.Information, Message = "Device has {FanCount} fans.")]
	public static partial void SurfaceSerialHubFanCount(this ILogger logger, byte fanCount);
}
