using System.Globalization;
using EconSim.Domain;
using EconSim.Simulation;

namespace EconSim.Presentation.UI
{
    public static class MarketUiFormatter
    {
        public static string FormatResource(ResourceType resource)
        {
            return resource.ToString();
        }

        public static string FormatInteger(int value)
        {
            return value.ToString(CultureInfo.InvariantCulture);
        }

        public static string FormatPrice(decimal value)
        {
            return decimal.Truncate(value) == value
                ? value.ToString("0", CultureInfo.InvariantCulture)
                : value.ToString("0.##", CultureInfo.InvariantCulture);
        }

        public static string FormatDailyDelta(int value)
        {
            if (value > 0)
            {
                return $"+{value.ToString(CultureInfo.InvariantCulture)}";
            }

            return value.ToString(CultureInfo.InvariantCulture);
        }

        public static string FormatTimeOfDay(SimulationWorld world, SimulationSettings settings)
        {
            var totalMinutes = world.CurrentTick * settings.MinutesPerTick;
            var hours = totalMinutes / 60;
            var minutes = totalMinutes % 60;
            return $"{hours:00}:{minutes:00}";
        }

        public static string FormatTick(SimulationWorld world, SimulationSettings settings)
        {
            return $"Tick {world.CurrentTick.ToString(CultureInfo.InvariantCulture)} / {settings.TicksPerDay.ToString(CultureInfo.InvariantCulture)}";
        }
    }
}
