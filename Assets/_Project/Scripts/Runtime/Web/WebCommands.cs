using System;
using System.Collections.Generic;
using Kloudspot.DigitalTwin.Core;
using Kloudspot.DigitalTwin.Facility;

namespace Kloudspot.DigitalTwin.Web
{
    // Turns the strings a web page sends into ids the app understands.
    public static class WebCommands
    {
        // "assembly", "Assembly" or "1"
        public static bool TryParseZone(string text, out ZoneId zone)
        {
            zone = default;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string trimmed = text.Trim();
            if (int.TryParse(trimmed, out int number))
            {
                if (number < 1 || number > Enum.GetValues(typeof(ZoneId)).Length) return false;
                zone = (ZoneId)(number - 1);
                return true;
            }

            return Enum.TryParse(trimmed, true, out zone) && Enum.IsDefined(typeof(ZoneId), zone);
        }

        // Accepts the payload id ("cctv-entrance") or the label shown in the UI ("CAM-05").
        public static bool TryFindCamera(IReadOnlyList<CameraInfo> cameras, string text, out int index)
        {
            index = -1;
            if (string.IsNullOrWhiteSpace(text)) return false;

            string trimmed = text.Trim();
            foreach (CameraInfo camera in cameras)
            {
                if (!string.Equals(camera.CameraId, trimmed, StringComparison.OrdinalIgnoreCase)
                    && !string.Equals(camera.ShortName, trimmed, StringComparison.OrdinalIgnoreCase)) continue;

                index = camera.Index;
                return true;
            }

            return false;
        }
    }
}
