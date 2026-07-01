using System;
using System.Linq;
using EconSim.Authoring;
using EconSim.Domain;
using EconSim.Simulation;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace EconSim.Tests
{
    public sealed class ScenarioAuthoringTests
    {
        [Test]
        public void ScenarioFactory_CreatesWorldWithOneSettlement()
        {
            var scenario = CreateScenario();

            var world = EconSimScenarioFactory.CreateWorld(scenario);

            Assert.NotNull(world.Settlement);
            Assert.AreEqual("EconSim 0.1", world.Settlement.Name);
        }

        [Test]
        public void ScenarioFactory_CreatesExactly100Agents()
        {
            var scenario = CreateScenario();

            var world = EconSimScenarioFactory.CreateWorld(scenario);

            Assert.AreEqual(100, world.Settlement.Agents.Count);
        }

        [Test]
        public void ScenarioFactory_CreatesExactlyThreeBuildings()
        {
            var scenario = CreateScenario();

            var world = EconSimScenarioFactory.CreateWorld(scenario);

            Assert.AreEqual(3, world.Settlement.Buildings.Count);
        }

        [Test]
        public void ScenarioFactory_CreatesMarketWithFoodWoodMoneyRows()
        {
            var scenario = CreateScenario();

            var world = EconSimScenarioFactory.CreateWorld(scenario);

            Assert.NotNull(world.Settlement.Market.GetRow(ResourceType.Food));
            Assert.NotNull(world.Settlement.Market.GetRow(ResourceType.Wood));
            Assert.NotNull(world.Settlement.Market.GetRow(ResourceType.Money));
        }

        [Test]
        public void ScenarioFactory_AssignsHomeAndWorkplaceToEveryAgent()
        {
            var scenario = CreateScenario();

            var world = EconSimScenarioFactory.CreateWorld(scenario);

            Assert.True(world.Settlement.Agents.All(agent => agent.HomeBuildingId == 1));
            Assert.True(world.Settlement.Agents.All(agent => agent.WorkplaceBuildingId == 2));
        }

        [Test]
        public void ScenarioFactory_AssignsStartingInventoryToEveryAgent()
        {
            var scenario = CreateScenario();

            var world = EconSimScenarioFactory.CreateWorld(scenario);

            Assert.True(world.Settlement.Agents.All(agent => agent.Inventory.GetAmount(ResourceType.Food) == 5));
            Assert.True(world.Settlement.Agents.All(agent => agent.Inventory.GetAmount(ResourceType.Wood) == 0));
            Assert.True(world.Settlement.Agents.All(agent => agent.Inventory.GetAmount(ResourceType.Money) == 25));
        }

        [Test]
        public void ScenarioFactory_RepresentativeCountIsTen()
        {
            var scenario = CreateScenario();

            var representativeIds = scenario.GetRepresentativeAgentIds();

            Assert.AreEqual(10, representativeIds.Count);
            CollectionAssert.AreEqual(Enumerable.Range(1, 10), representativeIds);
        }

        [Test]
        public void ScenarioFactory_WorldRunsOneDayWithoutExceptions()
        {
            var scenario = CreateScenario();
            var world = EconSimScenarioFactory.CreateWorld(scenario);

            Assert.DoesNotThrow(() => world.RunOneDay(scenario.Settings));
        }

        [Test]
        public void ScenarioFactory_LoadsScenarioAssetAndCreatesWorld()
        {
            var scenario = AssetDatabase.LoadAssetAtPath<EconSimScenarioAsset>("Assets/EconSim/Data/Scenario_0_1.asset");

            var world = EconSimScenarioFactory.CreateWorld(scenario);

            Assert.AreEqual("econ_sim_0_1", scenario.ScenarioId);
            Assert.AreEqual(100, world.Settlement.Agents.Count);
            Assert.AreEqual(3, world.Settlement.Buildings.Count);
            Assert.AreEqual(10, scenario.GetRepresentativeAgentIds().Count);
        }

        [Test]
        public void ScenarioFactory_ThrowsForMissingMarketBuilding()
        {
            var scenario = CreateScenario();
            scenario.Buildings.RemoveAll(building => building.Definition.Type == BuildingType.Market);

            var exception = Assert.Throws<InvalidOperationException>(() => EconSimScenarioFactory.CreateWorld(scenario));

            StringAssert.Contains("missing market building", exception.Message);
        }

        [Test]
        public void ScenarioFactory_ThrowsWhenRepresentativeCountExceedsAgentsCount()
        {
            var scenario = CreateScenario();
            scenario.Settings.AgentsCount = 9;
            scenario.Settings.RepresentativeAgentsCount = 10;

            var exception = Assert.Throws<InvalidOperationException>(() => EconSimScenarioFactory.CreateWorld(scenario));

            StringAssert.Contains("representative count > agents count", exception.Message);
        }

        private static EconSimScenarioAsset CreateScenario()
        {
            var food = CreateResource(ResourceType.Food, "Food", 2m);
            var wood = CreateResource(ResourceType.Wood, "Wood", 3m);
            var money = CreateResource(ResourceType.Money, "Money", 1m);
            var house = CreateBuildingDefinition(BuildingType.House, "House", isResidence: true);
            var farm = CreateBuildingDefinition(BuildingType.Farm, "Farm", isWorkplace: true);
            var market = CreateBuildingDefinition(BuildingType.Market, "Market", isMarket: true);
            var scenario = ScriptableObject.CreateInstance<EconSimScenarioAsset>();

            scenario.ScenarioId = "econ_sim_0_1";
            scenario.DisplayName = "EconSim 0.1";
            scenario.Settings = new SimulationSettings
            {
                AgentsCount = 100,
                RepresentativeAgentsCount = 10,
                TicksPerDay = 144,
                MinutesPerTick = 10,
                StartingFood = 5,
                StartingWood = 0,
                StartingMoney = 25
            };
            scenario.Resources.AddRange(new[] { food, wood, money });
            scenario.BuildingDefinitions.AddRange(new[] { house, farm, market });
            scenario.Buildings.Add(new BuildingSeedData { Id = 1, Definition = house, Name = "Common House", GridX = 0, GridY = 0 });
            scenario.Buildings.Add(new BuildingSeedData { Id = 2, Definition = farm, Name = "Village Farm", GridX = 4, GridY = 0 });
            scenario.Buildings.Add(new BuildingSeedData { Id = 3, Definition = market, Name = "Village Market", GridX = 2, GridY = 2 });
            scenario.MarketBuildingId = 3;
            scenario.DefaultHomeBuildingId = 1;
            scenario.DefaultWorkplaceBuildingId = 2;

            return scenario;
        }

        private static ResourceDefinitionAsset CreateResource(ResourceType type, string displayName, decimal basePrice)
        {
            var resource = ScriptableObject.CreateInstance<ResourceDefinitionAsset>();
            resource.Type = type;
            resource.DisplayName = displayName;
            resource.BasePrice = basePrice;
            return resource;
        }

        private static BuildingDefinitionAsset CreateBuildingDefinition(
            BuildingType type,
            string displayName,
            bool isResidence = false,
            bool isWorkplace = false,
            bool isMarket = false)
        {
            var definition = ScriptableObject.CreateInstance<BuildingDefinitionAsset>();
            definition.Type = type;
            definition.DisplayName = displayName;
            definition.IsResidence = isResidence;
            definition.IsWorkplace = isWorkplace;
            definition.IsMarket = isMarket;
            return definition;
        }
    }
}
