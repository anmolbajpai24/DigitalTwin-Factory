using System.Globalization;

namespace Kloudspot.DigitalTwin.UI
{
    // Invariant culture, so the dashboard reads the same on every machine and browser.
    public static class UiFormat
    {
        public static string Whole(float value) => value.ToString("#,0", CultureInfo.InvariantCulture);

        public static string One(float value) => value.ToString("0.0", CultureInfo.InvariantCulture);

        public static string Machines(int count) => count == 1 ? "Machine" : "Machines";

        public static string Two(float value) => value.ToString("0.00", CultureInfo.InvariantCulture);
    }
}
