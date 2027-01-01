using DeviceTools.SurfaceSerialHub.CommandModel;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface SurfaceAggregatorModule : ISurfaceSerialHubTargetCategory
	{
		static SurfaceSerialHubTargetCategory ISurfaceSerialHubTargetCategory.TargetCategory => SurfaceSerialHubTargetCategory.SurfaceAggregatorModule;
	}

	public partial interface Battery : ISurfaceSerialHubTargetCategory
	{
		static SurfaceSerialHubTargetCategory ISurfaceSerialHubTargetCategory.TargetCategory => SurfaceSerialHubTargetCategory.Battery;
	}

	public partial interface Thermal : ISurfaceSerialHubTargetCategory
	{
		static SurfaceSerialHubTargetCategory ISurfaceSerialHubTargetCategory.TargetCategory => SurfaceSerialHubTargetCategory.Thermal;
	}

	public partial interface Fan : ISurfaceSerialHubTargetCategory
	{
		static SurfaceSerialHubTargetCategory ISurfaceSerialHubTargetCategory.TargetCategory => SurfaceSerialHubTargetCategory.Fan;
	}

	public partial interface Microcontroller : ISurfaceSerialHubTargetCategory
	{
		static SurfaceSerialHubTargetCategory ISurfaceSerialHubTargetCategory.TargetCategory => SurfaceSerialHubTargetCategory.Microcontroller;
	}
}
