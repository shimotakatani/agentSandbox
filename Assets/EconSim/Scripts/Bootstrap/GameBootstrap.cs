using System;
using EconSim.Authoring;
using EconSim.Presentation;
using EconSim.Simulation;
using UnityEngine;

namespace EconSim.Bootstrap
{
    public sealed class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private SceneRefs sceneRefs;
        [SerializeField] private MapView mapView;
        [SerializeField] private BuildingViewSpawner buildingViewSpawner;
        [SerializeField] private AgentRepresentativeSpawner agentRepresentativeSpawner;
        [SerializeField] private SimulationTicker simulationTicker;

        public SimulationWorld World { get; private set; }

        private void Awake()
        {
            sceneRefs = sceneRefs != null ? sceneRefs : GetComponent<SceneRefs>();
            mapView = mapView != null ? mapView : FindAnyObjectByType<MapView>();
            buildingViewSpawner = buildingViewSpawner != null ? buildingViewSpawner : GetComponent<BuildingViewSpawner>();
            agentRepresentativeSpawner = agentRepresentativeSpawner != null ? agentRepresentativeSpawner : GetComponent<AgentRepresentativeSpawner>();
            simulationTicker = simulationTicker != null ? simulationTicker : GetComponent<SimulationTicker>();

            ValidateReferences();

            World = EconSimScenarioFactory.CreateWorld(sceneRefs.Scenario);
            buildingViewSpawner.Initialize(World, sceneRefs, mapView);
            agentRepresentativeSpawner.Initialize(World, sceneRefs.Scenario, sceneRefs, mapView);
            simulationTicker.Initialize(World, sceneRefs.Scenario.Settings);
            sceneRefs.MarketTableView.Initialize(World);
            sceneRefs.SimulationStatusView.Initialize(World, sceneRefs.Scenario.Settings);
            sceneRefs.SimulationControlsView.Initialize(simulationTicker);
        }

        private void ValidateReferences()
        {
            if (sceneRefs == null)
            {
                throw new InvalidOperationException("SceneRefs is not assigned.");
            }

            if (sceneRefs.Scenario == null)
            {
                throw new InvalidOperationException("EconSim scenario is not assigned.");
            }

            if (mapView == null)
            {
                throw new InvalidOperationException("MapView is not assigned.");
            }

            if (buildingViewSpawner == null)
            {
                throw new InvalidOperationException("BuildingViewSpawner is not assigned.");
            }

            if (agentRepresentativeSpawner == null)
            {
                throw new InvalidOperationException("AgentRepresentativeSpawner is not assigned.");
            }

            if (simulationTicker == null)
            {
                throw new InvalidOperationException("SimulationTicker is not assigned.");
            }

            if (sceneRefs.MarketTableView == null)
            {
                throw new InvalidOperationException("MarketTableView is not assigned.");
            }

            if (sceneRefs.SimulationStatusView == null)
            {
                throw new InvalidOperationException("SimulationStatusView is not assigned.");
            }

            if (sceneRefs.SimulationControlsView == null)
            {
                throw new InvalidOperationException("SimulationControlsView is not assigned.");
            }
        }
    }
}
