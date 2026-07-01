using System;
using EconSim.Domain;
using EconSim.Simulation;
using UnityEngine;

namespace EconSim.Presentation
{
    public sealed class AgentRepresentativeView : MonoBehaviour
    {
        [SerializeField] private float moveSpeed = 3f;

        private AgentData agent;
        private SimulationWorld world;
        private MapView mapView;

        public int AgentId { get; private set; }

        public float MoveSpeed
        {
            get => moveSpeed;
            set => moveSpeed = value;
        }

        public void Bind(AgentData agentData, SimulationWorld simulationWorld, MapView map)
        {
            agent = agentData ?? throw new ArgumentNullException(nameof(agentData));
            world = simulationWorld ?? throw new ArgumentNullException(nameof(simulationWorld));
            mapView = map ?? throw new ArgumentNullException(nameof(map));
            AgentId = agent.Id;

            transform.position = ResolveTargetPosition();
        }

        public void Refresh()
        {
            if (agent == null || world == null || mapView == null)
            {
                return;
            }

            var targetPosition = ResolveTargetPosition();
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
        }

        private void Update()
        {
            Refresh();
        }

        private Vector3 ResolveTargetPosition()
        {
            var buildingId = agent.State switch
            {
                AgentState.Working => agent.WorkplaceBuildingId,
                AgentState.GoingToWork => agent.WorkplaceBuildingId,
                AgentState.GoingToMarket => world.Settlement.Market.BuildingId,
                AgentState.AtMarket => world.Settlement.Market.BuildingId,
                AgentState.Idle => agent.HomeBuildingId,
                _ => agent.HomeBuildingId
            };

            var building = FindBuilding(buildingId);
            var target = mapView.GridToWorld(building.GridX, building.GridY);
            return target + GetDeterministicOffset();
        }

        private BuildingData FindBuilding(int buildingId)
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

        private Vector3 GetDeterministicOffset()
        {
            var offsetX = ((AgentId % 5) - 2) * 0.25f;
            var offsetZ = ((AgentId / 5) % 2) * 0.25f;
            return new Vector3(offsetX, 0f, offsetZ);
        }
    }
}
