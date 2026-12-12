using Kloudspot.DigitalTwin.Core;
using Kloudspot.DigitalTwin.Facility;
using NUnit.Framework;

namespace Kloudspot.DigitalTwin.Tests
{
    public class ViewStateMachineTests
    {
        private ViewStateMachine machine;
        private int changes;

        [SetUp]
        public void SetUp()
        {
            machine = new ViewStateMachine();
            changes = 0;
            machine.Changed += _ => changes++;
        }

        [Test]
        public void StartsInOverviewWithRoofOn()
        {
            Assert.AreEqual(ViewState.Overview, machine.State);
            Assert.IsFalse(machine.IsRoofOpen);
        }

        [Test]
        public void HomeInOverviewRaisesNothing()
        {
            machine.GoHome();
            Assert.AreEqual(0, changes);
        }

        [Test]
        public void ToggleRoofOpensThenCloses()
        {
            machine.ToggleRoof();
            Assert.AreEqual(ViewState.Interior, machine.State);
            machine.ToggleRoof();
            Assert.AreEqual(ViewState.Overview, machine.State);
        }

        [Test]
        public void SwitchingZoneRaisesAChange()
        {
            machine.ShowZone(ZoneId.Assembly);
            machine.ShowZone(ZoneId.Storage);
            Assert.AreEqual(2, changes);
            Assert.AreEqual(ZoneId.Storage, machine.Zone);
        }

        [Test]
        public void BackFromCctvReturnsToTheZoneItCameFrom()
        {
            machine.ShowZone(ZoneId.Packaging);
            machine.CycleCctv(6);
            machine.CycleCctv(6);
            machine.Back();
            Assert.AreEqual(ViewState.Zone, machine.State);
            Assert.AreEqual(ZoneId.Packaging, machine.Zone);
            Assert.AreEqual(-1, machine.CctvIndex);
        }

        [Test]
        public void CycleCctvWrapsAround()
        {
            machine.CycleCctv(2);
            machine.CycleCctv(2);
            machine.CycleCctv(2);
            Assert.AreEqual(0, machine.CctvIndex);
        }

        [Test]
        public void BackWalksZoneThenInteriorThenOverview()
        {
            machine.ShowZone(ZoneId.Inspection);
            machine.Back();
            Assert.AreEqual(ViewState.Interior, machine.State);
            machine.Back();
            Assert.AreEqual(ViewState.Overview, machine.State);
        }

        [Test]
        public void HomeAlwaysReturnsToOverview()
        {
            machine.ShowZone(ZoneId.Assembly);
            machine.ShowCctv(3);
            machine.GoHome();
            Assert.AreEqual(ViewState.Overview, machine.State);
        }
    }
}
