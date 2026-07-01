using EconSim.Authoring;
using EconSim.Presentation;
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
        public BuildingView HousePrefab;
        public BuildingView FarmPrefab;
        public BuildingView MarketPrefab;
        public AgentRepresentativeView AgentRepresentativePrefab;
    }
}
