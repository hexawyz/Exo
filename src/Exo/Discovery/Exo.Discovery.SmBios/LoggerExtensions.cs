using Microsoft.Extensions.Logging;

namespace Exo.Discovery;

internal static partial class LoggerExtensions
{
	[LoggerMessage(Level = LogLevel.Debug, Message = "SMBIOS returned {BaseboardCount} Baseboard entries, which is an unsupported configuration.")]
	public static partial void MotherboardDiscoveryUnsupportedBaseboardCount(this ILogger logger, int baseboardCount);

	[LoggerMessage(Level = LogLevel.Debug, Message = "Motherboard discovery is starting…")]
	public static partial void MotherboardDiscoveryStarting(this ILogger logger);

	[LoggerMessage(Level = LogLevel.Debug, Message = "Motherboard discovery has started.")]
	public static partial void MotherboardDiscoveryStarted(this ILogger logger);

	[LoggerMessage(Level = LogLevel.Debug, Message = "Motherboard device found: {Manufacturer} - {Product}.")]
	public static partial void MotherboardDeviceArrival(this ILogger logger, string? manufacturer, string? product);

	[LoggerMessage(Level = LogLevel.Error, Message = "The factory did not define any valid keys for Motherboard discovery.")]
	public static partial void MotherboardFactoryMissingKeys(this ILogger logger);

	[LoggerMessage(Level = LogLevel.Error, Message = "The factory defines two keys for Manufacturer \"{Manufacturer}\".")]
	public static partial void MotherboardManufacturerDuplicateKey
	(
		this ILogger logger,
		string manufacturer
	);

	[LoggerMessage(Level = LogLevel.Error, Message = "The factory defines two keys for Manufacturer \"{Manufacturer}\" Product \"{Product}\".")]
	public static partial void MotherboardProductDuplicateKey
	(
		this ILogger logger,
		string manufacturer,
		string product
	);

	//[LoggerMessage(Level = LogLevel.Error, Message = "The factory defines two keys for Manufacturer \"{Manufacturer}\" Product \"{Product}\" Version \"{Version}\".")]
	//public static partial void MotherboardVersionedProductDuplicateKey
	//(
	//	this ILogger logger,
	//	string manufacturer,
	//	string product,
	//	string version
	//);

	[LoggerMessage(Level = LogLevel.Error, Message = "A factory for Manufacturer \"{Manufacturer}\" was already registered.")]
	public static partial void MotherboardManufacturerRegistrationConflict
	(
		this ILogger logger,
		string manufacturer
	);

	[LoggerMessage(Level = LogLevel.Error, Message = "A factory for Manufacturer \"{Manufacturer}\" Product \"{Product}\" was already registered.")]
	public static partial void MotherboardProductRegistrationConflict
	(
		this ILogger logger,
		string manufacturer,
		string product
	);

	//[LoggerMessage(Level = LogLevel.Error, Message = "A factory for Manufacturer \"{Manufacturer}\" Product \"{Product}\" Version \"{Version}\" was already registered.")]
	//public static partial void MotherboardVersionedProductRegistrationConflict
	//(
	//	this ILogger logger,
	//	string manufacturer,
	//	string product,
	//	string version
	//);
}
