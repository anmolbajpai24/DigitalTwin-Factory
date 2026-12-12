using Kloudspot.DigitalTwin.Facility;
using NUnit.Framework;

namespace Kloudspot.DigitalTwin.Tests
{
    public class FacilityNamingTests
    {
        [TestCase("CNC_01", ZoneId.Assembly)]
        [TestCase("PackingTable_02", ZoneId.Packaging)]
        [TestCase("Packing_Pallet_03", ZoneId.Packaging)]
        [TestCase("QC_Desk_01", ZoneId.Inspection)]
        [TestCase("Staging_Pallet_04", ZoneId.Storage)]
        public void ResolvesZoneByPrefix(string name, ZoneId expected)
        {
            Assert.IsTrue(FacilityNaming.TryGetZone(name, out ZoneId zone));
            Assert.AreEqual(expected, zone);
        }

        [TestCase("Dispatch_Pallet_01")]
        [TestCase("Roof_Control")]
        public void OtherObjectsAreNotInAZone(string name)
        {
            Assert.IsFalse(FacilityNaming.TryGetZone(name, out _));
        }

        [TestCase("Forklift_02", true)]
        [TestCase("AirCompressor_01", true)]
        [TestCase("AirReceiver_01", false)]
        [TestCase("PartsPallet_01", false)]
        public void RecognisesMachines(string name, bool expected)
        {
            Assert.AreEqual(expected, FacilityNaming.IsMachine(name));
        }
    }
}
