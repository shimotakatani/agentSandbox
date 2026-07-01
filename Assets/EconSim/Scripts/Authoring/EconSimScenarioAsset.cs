using System.Collections.Generic;
using EconSim.Simulation;
using UnityEngine;

namespace EconSim.Authoring
{
    [CreateAssetMenu(menuName = "EconSim/Scenario", fileName = "EconSimScenario")]
    public sealed class EconSimScenarioAsset : ScriptableObject
    {
        public string ScenarioId = string.Empty;
        public string DisplayName = string.Empty;
        public SimulationSettings Settings = new();
        public List<ResourceDefinitionAsset> Resources = new();
        public List<BuildingDefinitionAsset> BuildingDefinitions = new();
        public List<BuildingSeedData> Buildings = new();
        public int MarketBuildingId = 3;
        public int DefaultHomeBuildingId = 1;
        public int DefaultWorkplaceBuildingId = 2;

        public IReadOnlyList<int> GetRepresentativeAgentIds()
        {
            var count = Settings == null ? 0 : Settings.RepresentativeAgentsCount;
            var ids = new List<int>(count);

            for (var i = 1; i <= count; i++)
            {
                ids.Add(i);
            }

            return ids;
        }
    }
}
