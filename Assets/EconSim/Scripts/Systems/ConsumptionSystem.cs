using System;
using EconSim.Domain;
using EconSim.Simulation;

namespace EconSim.Systems
{
    public sealed class ConsumptionSystem
    {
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

            if (world.CurrentTick != 120)
            {
                return;
            }

            var foodRow = world.Settlement.Market.GetRow(ResourceType.Food);
            foreach (var agent in world.Settlement.Agents)
            {
                var food = agent.Inventory.GetAmount(ResourceType.Food);
                if (food >= 1)
                {
                    agent.Inventory.SetAmount(ResourceType.Food, food - 1);
                    continue;
                }

                foodRow.Demand++;
            }
        }
    }
}
