using DeviceTools.SurfaceSerialHub.CommandModel;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Battery
	{
		public sealed partial class IsPsuConnected
		{
			public readonly struct Response : ISurfaceSerialHubResponseMessage<Battery, IsPsuConnected, Response>
			{
				private readonly uint _isPsuConnected;
				public bool IsPsuConnected => _isPsuConnected != 0;
			}
		}
	}
}
