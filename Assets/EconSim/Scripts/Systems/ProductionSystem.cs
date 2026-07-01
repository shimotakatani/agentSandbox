using System;
using EconSim.Domain;
using EconSim.Simulation;

namespace EconSim.Systems
{
    public sealed class ProductionSystem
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

            if (world.CurrentTick != 48 && world.CurrentTick != 60 && world.CurrentTick != 72)
            {
                return;
            }

            foreach (var agent in world.Settlement.Agents)
            {
                if (agent.State != AgentState.Working)
                {
                    continue;
                }

                var workplace = FindBuilding(world, agent.WorkplaceBuildingId);
                if (workplace == null || workplace.Type != BuildingType.Farm)
                {
                    continue;
                }

                var currentFood = workplace.Storage.GetAmount(ResourceType.Food);
                workplace.Storage.SetAmount(ResourceType.Food, currentFood + 1);
            }
        }

        private static BuildingData FindBuilding(SimulationWorld world, int buildingId)
        {
            foreach (var building in world.Settlement.Buildings)
            {
                if (building.Id == buildingId)
                {
                    return building;
                }
            }

            return null;
        }
    }
}
