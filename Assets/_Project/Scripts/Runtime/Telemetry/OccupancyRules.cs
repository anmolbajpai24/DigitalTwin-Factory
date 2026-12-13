namespace Kloudspot.DigitalTwin.Telemetry
{
    public enum OccupancyLevel
    {
        Normal,
        Busy,
        OverLimit
    }

    public static class OccupancyRules
    {
        private const int BusyPercent = 75;
        private const int AlertPercent = 90;

        // Whole numbers: 20 * 0.9f rounds down to 17
        public static int AlertThreshold(int capacity) => capacity * AlertPercent / 100;

        public static OccupancyLevel Level(int occupancy, int capacity)
        {
            if (occupancy > AlertThreshold(capacity)) return OccupancyLevel.OverLimit;
            return occupancy * 100 >= capacity * BusyPercent ? OccupancyLevel.Busy : OccupancyLevel.Normal;
        }
    }
}
