using System.Linq;
using Kloudspot.DigitalTwin.UI;
using NUnit.Framework;

namespace Kloudspot.DigitalTwin.Tests
{
    public class ChartMathTests
    {
        [Test]
        public void DonutSweepsAddUpToAFullCircle()
        {
            float[] sweeps = ChartMath.SliceSweeps(new float[] { 16, 2, 2, 2 });
            Assert.AreEqual(360f, sweeps.Sum(), 0.001f);
            Assert.AreEqual(360f * 16 / 22, sweeps[0], 0.001f);
        }

        [Test]
        public void EmptyDonutDrawsNothing()
        {
            Assert.AreEqual(0f, ChartMath.SliceSweeps(new float[] { 0, 0 }).Sum());
        }

        [TestCase(880f, 4, 250f, 1000f)]
        [TestCase(1110f, 5, 250f, 1250f)]
        [TestCase(18f, 4, 5f, 20f)]
        [TestCase(0.12f, 4, 0.05f, 0.15f)]
        public void AxisUsesRoundSteps(float dataMax, int ticks, float step, float axisMax)
        {
            Assert.AreEqual(step, ChartMath.NiceStep(dataMax, ticks), 0.0001f);
            Assert.AreEqual(axisMax, ChartMath.AxisMax(dataMax, ticks), 0.0001f);
        }

        [Test]
        public void BarsScaleToTheAxisAndStayInside()
        {
            Assert.AreEqual(50f, ChartMath.BarHeight(500f, 1000f, 100f), 0.001f);
            Assert.AreEqual(100f, ChartMath.BarHeight(1500f, 1000f, 100f), 0.001f);
            Assert.AreEqual(0f, ChartMath.BarHeight(-5f, 1000f, 100f), 0.001f);
            Assert.AreEqual(0f, ChartMath.BarHeight(5f, 0f, 100f), 0.001f);
        }
    }
}
