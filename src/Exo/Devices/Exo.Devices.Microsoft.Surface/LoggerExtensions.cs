using DeviceTools.SurfaceSerialHub;
using Microsoft.Extensions.Logging;

namespace Exo.Devices.Microsoft.Surface;

internal static partial class LoggerExtensions
{
	[LoggerMessage(Level = LogLevel.Information, Message = "Surface Serial Hub Firmware Version is {Version}.")]
	public static partial void SurfaceSerialHubFirmwareVersion(this ILogger logger, TargetCategories.SurfaceAggregatorModule.GetFirmwareVersion.Response version);
}
