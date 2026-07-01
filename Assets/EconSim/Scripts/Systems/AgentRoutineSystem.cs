using System;
using EconSim.Domain;
using EconSim.Simulation;

namespace EconSim.Systems
{
    public sealed class AgentRoutineSystem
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

            foreach (var agent in world.Settlement.Agents)
            {
                agent.State = GetStateForAgent(world, agent);
            }
        }

        private static AgentState GetStateForAgent(SimulationWorld world, AgentData agent)
        {
            var hasHome = HasBuilding(world, agent.HomeBuildingId);
            if (!hasHome)
            {
                return AgentState.Idle;
            }

            var tick = world.CurrentTick;

            if (tick <= 35)
            {
                return AgentState.AtHome;
            }

            if (tick <= 83)
            {
                var workplace = FindBuilding(world, agent.WorkplaceBuildingId);
                return workplace != null && workplace.Type == BuildingType.Farm ? AgentState.Working : AgentState.Idle;
            }

            if (tick <= 95)
            {
                return AgentState.GoingToMarket;
            }

            if (tick <= 107)
            {
                return AgentState.AtMarket;
            }

            return AgentState.AtHome;
        }

        private static bool HasBuilding(SimulationWorld world, int buildingId)
        {
            return FindBuilding(world, buildingId) != null;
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
