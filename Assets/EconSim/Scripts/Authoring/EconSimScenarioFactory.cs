using System;
using System.Collections.Generic;
using EconSim.Domain;
using EconSim.Simulation;

namespace EconSim.Authoring
{
    public static class EconSimScenarioFactory
    {
        public static SimulationWorld CreateWorld(EconSimScenarioAsset scenario)
        {
            ValidateScenario(scenario);

            var settlement = new SettlementData
            {
                Id = 1,
                Name = scenario.DisplayName,
                Market = new MarketData { BuildingId = scenario.MarketBuildingId }
            };

            foreach (var seed in scenario.Buildings)
            {
                settlement.Buildings.Add(new BuildingData
                {
                    Id = seed.Id,
                    Type = seed.Definition.Type,
                    Name = seed.Name,
                    GridX = seed.GridX,
                    GridY = seed.GridY
                });
            }

            for (var i = 0; i < scenario.Settings.AgentsCount; i++)
            {
                var agent = new AgentData
                {
                    Id = i + 1,
                    Name = $"Agent {i + 1}",
                    HomeBuildingId = scenario.DefaultHomeBuildingId,
                    WorkplaceBuildingId = scenario.DefaultWorkplaceBuildingId,
                    State = AgentState.AtHome
                };

                agent.Inventory.SetAmount(ResourceType.Food, scenario.Settings.StartingFood);
                agent.Inventory.SetAmount(ResourceType.Wood, scenario.Settings.StartingWood);
                agent.Inventory.SetAmount(ResourceType.Money, scenario.Settings.StartingMoney);
                settlement.Agents.Add(agent);
            }

            return new SimulationWorld(settlement);
        }

        private static void ValidateScenario(EconSimScenarioAsset scenario)
        {
            if (scenario == null)
            {
                throw new ArgumentNullException(nameof(scenario));
            }

            if (scenario.Settings == null)
            {
                throw new InvalidOperationException("missing simulation settings");
            }

            if (scenario.Settings.AgentsCount <= 0)
            {
                throw new InvalidOperationException("agents count <= 0");
            }

            if (scenario.Settings.RepresentativeAgentsCount > scenario.Settings.AgentsCount)
            {
                throw new InvalidOperationException("representative count > agents count");
            }

            ValidateResources(scenario.Resources);
            ValidateBuildingDefinitions(scenario.BuildingDefinitions);
            ValidateBuildings(scenario);
        }

        private static void ValidateResources(IReadOnlyCollection<ResourceDefinitionAsset> resources)
        {
            if (resources == null)
            {
                throw new InvalidOperationException("missing resource definition");
            }

            RequireResource(resources, ResourceType.Food);
            RequireResource(resources, ResourceType.Wood);
            RequireResource(resources, ResourceType.Money);
        }

        private static void RequireResource(IEnumerable<ResourceDefinitionAsset> resources, ResourceType type)
        {
            foreach (var resource in resources)
            {
                if (resource != null && resource.Type == type)
                {
                    return;
                }
            }

            throw new InvalidOperationException("missing resource definition");
        }

        private static void ValidateBuildingDefinitions(IReadOnlyCollection<BuildingDefinitionAsset> definitions)
        {
            if (definitions == null)
            {
                throw new InvalidOperationException("missing building definition");
            }

            RequireBuildingDefinition(definitions, BuildingType.House);
            RequireBuildingDefinition(definitions, BuildingType.Farm);
            RequireBuildingDefinition(definitions, BuildingType.Market);
        }

        private static void RequireBuildingDefinition(IEnumerable<BuildingDefinitionAsset> definitions, BuildingType type)
        {
            foreach (var definition in definitions)
            {
                if (definition != null && definition.Type == type)
                {
                    return;
                }
            }

            throw new InvalidOperationException("missing building definition");
        }

        private static void ValidateBuildings(EconSimScenarioAsset scenario)
        {
            if (scenario.Buildings == null)
            {
                throw new InvalidOperationException("missing building definition");
            }

            var ids = new HashSet<int>();
            var hasHouse = false;
            var hasFarm = false;
            var hasMarket = false;

            foreach (var seed in scenario.Buildings)
            {
                if (seed == null || seed.Definition == null)
                {
                    throw new InvalidOperationException("missing building definition");
                }

                if (!ids.Add(seed.Id))
                {
                    throw new InvalidOperationException("duplicated building id");
                }

                hasHouse |= seed.Id == scenario.DefaultHomeBuildingId && seed.Definition.Type == BuildingType.House;
                hasFarm |= seed.Id == scenario.DefaultWorkplaceBuildingId && seed.Definition.Type == BuildingType.Farm;
                hasMarket |= seed.Id == scenario.MarketBuildingId && seed.Definition.Type == BuildingType.Market;
            }

            if (!hasMarket)
            {
                throw new InvalidOperationException("missing market building");
            }

            if (!hasHouse)
            {
                throw new InvalidOperationException("missing house building");
            }

            if (!hasFarm)
            {
                throw new InvalidOperationException("missing farm building");
            }
        }
    }
}
