using System;
using System.Collections.Generic;
using Kloudspot.DigitalTwin.Telemetry;
using Kloudspot.DigitalTwin.UI;
using NUnit.Framework;

namespace Kloudspot.DigitalTwin.Tests
{
    public class DashboardRuleTests
    {
        [TestCase(14, 20, OccupancyLevel.Normal)]
        [TestCase(15, 20, OccupancyLevel.Busy)]
        [TestCase(18, 20, OccupancyLevel.Busy)]
        [TestCase(19, 20, OccupancyLevel.OverLimit)]
        public void OccupancyLevelsFollowCapacity(int occupancy, int capacity, OccupancyLevel level)
        {
            Assert.AreEqual(level, OccupancyRules.Level(occupancy, capacity));
        }

        [Test]
        public void AlertThresholdIsNinetyPercent()
        {
            Assert.AreEqual(18, OccupancyRules.AlertThreshold(20));
        }

        [Test]
        public void AFaultTurnsTheZoneRed()
        {
            Assert.AreEqual(StatusTone.Bad, StatusRules.Zone(1, OccupancyLevel.Normal));
            Assert.AreEqual(StatusTone.Warning, StatusRules.Zone(0, OccupancyLevel.Busy));
            Assert.AreEqual(StatusTone.Good, StatusRules.Zone(0, OccupancyLevel.Normal));
        }

        [Test]
        public void ClockLabelsEndAtTheCurrentStep()
        {
            string[] labels = TimeSeries.ClockLabels(new DateTime(2026, 12, 13, 12, 7, 30), 7, 10);
            Assert.AreEqual("11:00", labels[0]);
            Assert.AreEqual("12:00", labels[6]);
        }

        [Test]
        public void LatestTakesTheEndOfTheHistory()
        {
            CollectionAssert.AreEqual(new[] { 3f, 4f }, TimeSeries.Latest(new[] { 1f, 2f, 3f, 4f }, 2));
        }

        [Test]
        public void EqualPeaksAreBothListed()
        {
            var peaks = new List<int>();
            string text = TimeSeries.PeakText(new[] { 8, 18, 9, 18 }, 6, peaks);
            Assert.AreEqual("07:00-08:00, 09:00-10:00", text);
            CollectionAssert.AreEqual(new[] { 1, 3 }, peaks);
        }
    }
}
