using System.Collections.Generic;

namespace Kloudspot.DigitalTwin.Telemetry
{
    // Occupancy and footfall are worker headcount, as if counted from CCTV.
    public sealed class ZoneTelemetry
    {
        public const int FirstShiftHour = 6;

        public ZoneTelemetry(float outputPerHour, float outputChangePercent, float temperatureC, float humidityPercent, float co2Ppm, float vibrationMmPerSec,
            float powerKw, int occupancy, int capacity, int footfallToday, IReadOnlyList<float> outputHistory, IReadOnlyList<int> hourlyHeadcount)
        {
            OutputPerHour = outputPerHour;
            OutputChangePercent = outputChangePercent;
            TemperatureC = temperatureC;
            HumidityPercent = humidityPercent;
            Co2Ppm = co2Ppm;
            VibrationMmPerSec = vibrationMmPerSec;
            PowerKw = powerKw;
            Occupancy = occupancy;
            Capacity = capacity;
            FootfallToday = footfallToday;
            OutputHistory = outputHistory;
            HourlyHeadcount = hourlyHeadcount;
        }

        public float OutputPerHour { get; }
        public float OutputChangePercent { get; }
        public float TemperatureC { get; }
        public float HumidityPercent { get; }
        public float Co2Ppm { get; }
        public float VibrationMmPerSec { get; }
        public float PowerKw { get; }
        public int Occupancy { get; }
        public int Capacity { get; }
        public int FootfallToday { get; }

        public const int StepsPerHour = 6;
        public const int HistoryHours = 8;

        // Output per hour over the last eight hours in 10 minute steps, oldest first.
        public IReadOnlyList<float> OutputHistory { get; }

        // One value per hour of the day shift, starting at FirstShiftHour.
        public IReadOnlyList<int> HourlyHeadcount { get; }

        public int PeakHour
        {
            get
            {
                int best = 0;
                for (int i = 1; i < HourlyHeadcount.Count; i++)
                {
                    if (HourlyHeadcount[i] > HourlyHeadcount[best]) best = i;
                }

                return FirstShiftHour + best;
            }
        }
    }
}
