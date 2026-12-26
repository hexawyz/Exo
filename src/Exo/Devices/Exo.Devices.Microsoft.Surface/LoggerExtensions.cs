using DeviceTools.SurfaceSerialHub;
using Microsoft.Extensions.Logging;

namespace Exo.Devices.Microsoft.Surface;

internal static partial class LoggerExtensions
{
	[LoggerMessage(Level = LogLevel.Information, Message = "Found Surface Serial Hub Version {Version}.")]
	public static partial void SurfaceSerialHubFoundVersion(this ILogger logger, SurfaceSerialHubVersion version);
}
