using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PUC.MVVM.Services
{
    public class MapOpener : IMapOpener
    {
        public async Task OpenAsync(double? latitude, double? longitude, string? label = null)
        {
            // ✅ 1) Check nullables -> ottieni double
            if (latitude is not double lat || longitude is not double lon)
                throw new ArgumentException("Coordinate mancanti o non valide (lat/long null).");

            var name = string.IsNullOrWhiteSpace(label) ? "Destinazione" : label;

            // ✅ 2) Usa sempre InvariantCulture negli URL (punto come separatore decimale)
            string latStr = lat.ToString(CultureInfo.InvariantCulture);
            string lonStr = lon.ToString(CultureInfo.InvariantCulture);

#if ANDROID
            // 1) Google Maps (se presente) - navigazione diretta
            var gmapsNav = new Uri($"google.navigation:q={latStr},{lonStr}");
            if (await Launcher.CanOpenAsync(gmapsNav))
            {
                await Launcher.OpenAsync(gmapsNav);
                return;
            }

            // 2) Schema geo: (chooser / app predefinita). Qui mostriamo anche il label.
            var geo = new Uri($"geo:{latStr},{lonStr}?q={latStr},{lonStr}({Uri.EscapeDataString(name)})");
            if (await Launcher.CanOpenAsync(geo))
            {
                await Launcher.OpenAsync(geo);
                return;
            }

            // 3) Fallback cross-platform
            await Map.OpenAsync(lat, lon, new MapLaunchOptions { Name = name });
            return;

#elif IOS
        // 1) Prova Google Maps se installata
        var gmaps = new Uri($"comgooglemaps://?q={latStr},{lonStr}&zoom=14");
        if (await Launcher.CanOpenAsync(gmaps))
        {
            await Launcher.OpenAsync(gmaps);
            return;
        }

        // 2) Fallback: Apple Maps
        await Map.OpenAsync(lat, lon, new MapLaunchOptions { Name = name });
        return;

#else   // Windows / MacCatalyst / altri
        await Map.OpenAsync(lat, lon, new MapLaunchOptions { Name = name });
        return;
#endif
        }
    }
}
