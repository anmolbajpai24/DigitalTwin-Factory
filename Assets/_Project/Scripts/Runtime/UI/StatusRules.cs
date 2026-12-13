using Kloudspot.DigitalTwin.Telemetry;

namespace Kloudspot.DigitalTwin.UI
{
    // One place that decides the colour, so panels, pins and rows always agree.
    public static class StatusRules
    {
        public static StatusTone Occupancy(OccupancyLevel level) => level switch
        {
            OccupancyLevel.OverLimit => StatusTone.Bad,
            OccupancyLevel.Busy => StatusTone.Warning,
            _ => StatusTone.Good
        };

        // Common indoor CO2 bands in parts per million
        public static StatusTone AirQuality(float co2Ppm) =>
            co2Ppm < 800f ? StatusTone.Good : co2Ppm < 1200f ? StatusTone.Warning : StatusTone.Bad;

        // A faulted machine outranks a crowded floor.
        public static StatusTone Zone(int faults, OccupancyLevel level)
        {
            if (faults > 0 || level == OccupancyLevel.OverLimit) return StatusTone.Bad;
            return level == OccupancyLevel.Busy ? StatusTone.Warning : StatusTone.Good;
        }
    }
}
