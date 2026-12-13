using System.Text;
using Kloudspot.DigitalTwin.Core;
using Kloudspot.DigitalTwin.Facility;

namespace Kloudspot.DigitalTwin.UI
{
    public static class Breadcrumbs
    {
        private const string Separator = "  >  ";

        public static string Build(ViewState state, ZoneId zone, CameraInfo? camera)
        {
            var text = new StringBuilder("Overview");

            if (state == ViewState.Interior) text.Append(Separator).Append("Interior");
            if (state == ViewState.Zone) text.Append(Separator).Append("Interior").Append(Separator).Append(zone);
            if (state == ViewState.Cctv && camera.HasValue)
            {
                if (camera.Value.TryGetZone(out ZoneId cameraZone))
                {
                    text.Append(Separator).Append("Interior").Append(Separator).Append(cameraZone);
                }

                text.Append(Separator).Append(camera.Value.ShortName);
            }

            return text.ToString();
        }
    }
}
