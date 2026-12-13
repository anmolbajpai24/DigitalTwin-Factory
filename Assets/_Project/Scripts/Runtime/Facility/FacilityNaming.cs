using System;

namespace Kloudspot.DigitalTwin.Facility
{
    // The model has a flat hierarchy, so object name prefixes are the only grouping we get.
    public static class FacilityNaming
    {
        private static readonly string[][] ZonePrefixes =
        {
            new[] { "AssemblyCell_", "CNC_", "PartsPallet_", "ToolCabinet_" },
            new[] { "PackingTable_", "Packing_Pallet_", "RollerConveyor_", "StretchWrapper_" },
            new[] { "CMM_", "LabBench_", "QC_", "SurfacePlate_" },
            // Forklift_01 works the racks; Forklift_02 belongs to the dispatch dock below
            new[] { "Rack_", "Staging_Pallet_", "Forklift_01" }
        };

        // The loading dock outside the four zones. It has a CCTV camera but no zone panel.
        private static readonly string[] DispatchPrefixes =
        {
            "Dispatch_Pallet_", "Dock_Pallet_", "Dock_Leveller", "Box_Truck", "Forklift_02"
        };

        private static readonly string[] MachinePrefixes =
        {
            "CNC_", "AssemblyCell_", "CMM_", "StretchWrapper_", "RollerConveyor_",
            "AirCompressor_", "Chiller_", "Transformer_", "Forklift_"
        };

        public static bool TryGetZone(string objectName, out ZoneId zone)
        {
            for (int i = 0; i < ZonePrefixes.Length; i++)
            {
                if (!StartsWithAny(objectName, ZonePrefixes[i])) continue;
                zone = (ZoneId)i;
                return true;
            }

            zone = default;
            return false;
        }

        public static bool IsMachine(string objectName) => StartsWithAny(objectName, MachinePrefixes);

        public static bool IsDispatch(string objectName) => StartsWithAny(objectName, DispatchPrefixes);

        private static bool StartsWithAny(string name, string[] prefixes)
        {
            foreach (string prefix in prefixes)
            {
                if (name.StartsWith(prefix, StringComparison.Ordinal)) return true;
            }

            return false;
        }
    }
}
