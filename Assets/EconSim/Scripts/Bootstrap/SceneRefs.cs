using EconSim.Authoring;
using EconSim.Presentation;
using EconSim.Presentation.UI;
using UnityEngine;

namespace EconSim.Bootstrap
{
    public sealed class SceneRefs : MonoBehaviour
    {
        public EconSimScenarioAsset Scenario;
        public Transform MapRoot;
        public Transform BuildingsRoot;
        public Transform AgentsRoot;
        public Camera MainCamera;
        public Light SunLight;
        public Canvas MainCanvas;
        public MarketTableView MarketTableView;
        public SimulationStatusView SimulationStatusView;
        public SimulationControlsView SimulationControlsView;
        public BuildingView HousePrefab;
        public BuildingView FarmPrefab;
        public BuildingView MarketPrefab;
        public AgentRepresentativeView AgentRepresentativePrefab;
    }
}
