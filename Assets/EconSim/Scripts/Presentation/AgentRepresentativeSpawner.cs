using System;
using EconSim.Authoring;
using EconSim.Bootstrap;
using EconSim.Domain;
using EconSim.Simulation;
using UnityEngine;

namespace EconSim.Presentation
{
    public sealed class AgentRepresentativeSpawner : MonoBehaviour
    {
        public void Initialize(SimulationWorld world, EconSimScenarioAsset scenario, SceneRefs sceneRefs, MapView mapView)
        {
            if (world == null)
            {
                throw new ArgumentNullException(nameof(world));
            }

            if (scenario == null)
            {
                throw new ArgumentNullException(nameof(scenario));
            }

            if (sceneRefs == null)
            {
                throw new ArgumentNullException(nameof(sceneRefs));
            }

            if (mapView == null)
            {
                throw new ArgumentNullException(nameof(mapView));
            }

            if (sceneRefs.AgentsRoot == null)
            {
                throw new InvalidOperationException("AgentsRoot is not assigned.");
            }

            if (sceneRefs.AgentRepresentativePrefab == null)
            {
                throw new InvalidOperationException("AgentRepresentativePrefab is not assigned.");
            }

            var spawnedCount = 0;
            foreach (var agentId in scenario.GetRepresentativeAgentIds())
            {
                var agent = FindAgent(world, agentId);
                var home = FindBuilding(world, agent.HomeBuildingId);
                var position = mapView.GridToWorld(home.GridX, home.GridY);
                var view = Instantiate(sceneRefs.AgentRepresentativePrefab, position, Quaternion.identity, sceneRefs.AgentsRoot);
                view.name = $"AgentRepresentative_{agent.Id}";
                view.Bind(agent, world, mapView);
                spawnedCount++;
            }

            if (spawnedCount != scenario.Settings.RepresentativeAgentsCount)
            {
                throw new InvalidOperationException(
                    $"Spawned {spawnedCount} representative agents, expected {scenario.Settings.RepresentativeAgentsCount}.");
            }
        }

        private static AgentData FindAgent(SimulationWorld world, int agentId)
        {
            foreach (var agent in world.Settlement.Agents)
            {
                if (agent.Id == agentId)
                {
                    return agent;
                }
            }

            throw new InvalidOperationException($"Representative agent with id {agentId} was not found.");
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

            throw new InvalidOperationException($"Building with id {buildingId} was not found.");
        }
    }
}
