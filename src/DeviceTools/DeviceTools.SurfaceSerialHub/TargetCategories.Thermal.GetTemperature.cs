using System.Globalization;
using DeviceTools.SurfaceSerialHub.CommandModel;

namespace DeviceTools.SurfaceSerialHub;

public static partial class TargetCategories
{
	public partial interface Thermal
	{
		public sealed partial class GetTemperature
		{
			public readonly struct Response : ISurfaceSerialHubResponseMessage<Thermal, GetTemperature, Response>
			{
				public readonly ushort Temperature;

				public override string ToString()
				{
					var (q, r) = ushort.DivRem(Temperature, 100);
					return string.Create(CultureInfo.InvariantCulture, $"{q}.{r}°C");
				}
			}
		}
	}
}
