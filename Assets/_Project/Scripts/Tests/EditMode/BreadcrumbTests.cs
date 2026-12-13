using Kloudspot.DigitalTwin.Core;
using Kloudspot.DigitalTwin.Facility;
using Kloudspot.DigitalTwin.UI;
using NUnit.Framework;
using UnityEngine;

namespace Kloudspot.DigitalTwin.Tests
{
    public class BreadcrumbTests
    {
        [Test]
        public void ZoneViewListsEveryStep()
        {
            Assert.AreEqual("Overview  >  Interior  >  Assembly", Breadcrumbs.Build(ViewState.Zone, ZoneId.Assembly, null));
        }

        [Test]
        public void InteriorCameraSitsUnderItsZone()
        {
            var camera = new CameraInfo(2, "cctv-assembly", "Assembly", "assembly", Vector3.zero);
            Assert.AreEqual("Overview  >  Interior  >  Assembly  >  CAM-03", Breadcrumbs.Build(ViewState.Cctv, ZoneId.Storage, camera));
        }

        [Test]
        public void ExteriorCameraSitsUnderOverview()
        {
            var camera = new CameraInfo(0, "cctv-entrance", "Entrance Gate", "entrance", Vector3.zero);
            Assert.IsFalse(camera.IsInterior);
            Assert.AreEqual("Overview  >  CAM-01", Breadcrumbs.Build(ViewState.Cctv, ZoneId.Assembly, camera));
        }
    }
}
