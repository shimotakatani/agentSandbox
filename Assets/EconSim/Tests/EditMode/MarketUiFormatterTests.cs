using EconSim.Domain;
using EconSim.Presentation.UI;
using EconSim.Simulation;
using NUnit.Framework;

namespace EconSim.Tests
{
    public sealed class MarketUiFormatterTests
    {
        [Test]
        public void SimulationStatusView_FormatsTimeOfDay()
        {
            var world = new SimulationWorld(new SettlementData());
            var settings = new SimulationSettings { MinutesPerTick = 10 };
            world.SetTime(0, 36);

            Assert.AreEqual("06:00", MarketUiFormatter.FormatTimeOfDay(world, settings));
        }

        [Test]
        public void MarketTableRowView_FormatsPositiveDailyDelta()
        {
            Assert.AreEqual("+7", MarketUiFormatter.FormatDailyDelta(7));
        }

        [Test]
        public void MarketTableRowView_FormatsNegativeDailyDelta()
        {
            Assert.AreEqual("-3", MarketUiFormatter.FormatDailyDelta(-3));
        }

        [Test]
        public void MarketTableRowView_FormatsIntegerAndFractionalPrices()
        {
            Assert.AreEqual("4", MarketUiFormatter.FormatPrice(4m));
            Assert.AreEqual("4.25", MarketUiFormatter.FormatPrice(4.25m));
        }
    }
}
