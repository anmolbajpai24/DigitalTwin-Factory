using Kloudspot.DigitalTwin.Core;
using Kloudspot.DigitalTwin.Facility;
using Kloudspot.DigitalTwin.Web;
using NUnit.Framework;
using UnityEngine;

namespace Kloudspot.DigitalTwin.Tests
{
    public class WebCommandTests
    {
        private readonly CameraInfo[] cameras =
        {
            new(0, "cctv-assembly", "Assembly", "assembly", Vector3.zero),
            new(4, "cctv-entrance", "Entrance Gate", "entrance", Vector3.zero)
        };

        [TestCase("assembly", ZoneId.Assembly)]
        [TestCase(" Storage ", ZoneId.Storage)]
        [TestCase("3", ZoneId.Inspection)]
        public void ParsesZoneNamesAndNumbers(string text, ZoneId expected)
        {
            Assert.IsTrue(WebCommands.TryParseZone(text, out ZoneId zone));
            Assert.AreEqual(expected, zone);
        }

        [TestCase("")]
        [TestCase("dispatch")]
        [TestCase("0")]
        [TestCase("5")]
        [TestCase("7")]
        public void RejectsUnknownZones(string text)
        {
            Assert.IsFalse(WebCommands.TryParseZone(text, out _));
        }

        [TestCase("cctv-entrance", 4)]
        [TestCase("CAM-05", 4)]
        [TestCase("cam-01", 0)]
        public void FindsCamerasByIdOrLabel(string text, int expected)
        {
            Assert.IsTrue(WebCommands.TryFindCamera(cameras, text, out int index));
            Assert.AreEqual(expected, index);
        }

        [Test]
        public void UnknownCameraIsRejected()
        {
            Assert.IsFalse(WebCommands.TryFindCamera(cameras, "cctv-roof", out int index));
            Assert.AreEqual(-1, index);
        }
    }
}
