using System;
using System.Collections.Generic;
using EconSim.Domain;
using EconSim.Simulation;

namespace EconSim.Systems
{
    public sealed class DayCycleSystem
    {
        private readonly Dictionary<ResourceType, int> stockAtStartOfDay = new();
        private int lastStartedDay = -1;

        public void Tick(SimulationWorld world, SimulationSettings settings)
        {
            if (world == null)
            {
                throw new ArgumentNullException(nameof(world));
            }

            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            if (world.CurrentTick != 0 || world.CurrentDay == lastStartedDay)
            {
                return;
            }

            lastStartedDay = world.CurrentDay;
            stockAtStartOfDay.Clear();

            foreach (var row in world.Settlement.Market.Rows)
            {
                stockAtStartOfDay[row.Resource] = row.Stock;
                row.Demand = 0;
                row.Supply = 0;
                row.DailyDelta = 0;
            }
        }

        public int GetStockAtStartOfDay(ResourceType resource)
        {
            return stockAtStartOfDay.TryGetValue(resource, out var stock) ? stock : 0;
        }
    }
}
