using System.Linq;
using EconSim.Domain;
using EconSim.Simulation;
using NUnit.Framework;

namespace EconSim.Tests
{
    public sealed class DomainModelTests
    {
        [Test]
        public void CanCreateWorldWithOneHundredAgents()
        {
            var world = CreateWorld();

            Assert.AreEqual(100, world.Settlement.Agents.Count);
        }

        [Test]
        public void EachAgentHasHomeAndWorkplace()
        {
            var world = CreateWorld();

            foreach (var agent in world.Settlement.Agents)
            {
                Assert.Greater(agent.HomeBuildingId, 0);
                Assert.Greater(agent.WorkplaceBuildingId, 0);
            }
        }

        [Test]
        public void SettlementHasExactlyOneMarketBuilding()
        {
            var world = CreateWorld();

            var marketCount = world.Settlement.Buildings.Count(building => building.Type == BuildingType.Market);

            Assert.AreEqual(1, marketCount);
        }

        [Test]
        public void MarketContainsAllResourceRows()
        {
            var market = new MarketData();

            Assert.AreEqual(ResourceType.Food, market.GetRow(ResourceType.Food).Resource);
            Assert.AreEqual(ResourceType.Wood, market.GetRow(ResourceType.Wood).Resource);
            Assert.AreEqual(ResourceType.Money, market.GetRow(ResourceType.Money).Resource);
        }

        [Test]
        public void RepresentativeAgentsCountDoesNotExceedAgentsCount()
        {
            var settings = new SimulationSettings();

            Assert.LessOrEqual(settings.RepresentativeAgentsCount, settings.AgentsCount);
        }

        [Test]
        public void DomainModelCanBeCreatedWithoutUnityScene()
        {
            var world = CreateWorld();

            Assert.NotNull(world);
            Assert.NotNull(world.Settlement);
            Assert.NotNull(world.Settlement.Market);
        }

        private static SimulationWorld CreateWorld()
        {
            var settings = new SimulationSettings();
            var house = new BuildingData
            {
                Id = 1,
                Type = BuildingType.House,
                Name = "House",
                GridX = 0,
                GridY = 0
            };
            var farm = new BuildingData
            {
                Id = 2,
                Type = BuildingType.Farm,
                Name = "Farm",
                GridX = 1,
                GridY = 0
            };
            var marketBuilding = new BuildingData
            {
                Id = 3,
                Type = BuildingType.Market,
                Name = "Market",
                GridX = 2,
                GridY = 0
            };
            var settlement = new SettlementData
            {
                Id = 1,
                Name = "Test Settlement",
                Market = new MarketData { BuildingId = marketBuilding.Id }
            };

            settlement.Buildings.Add(house);
            settlement.Buildings.Add(farm);
            settlement.Buildings.Add(marketBuilding);

            for (var i = 0; i < settings.AgentsCount; i++)
            {
                var agent = new AgentData
                {
                    Id = i + 1,
                    Name = $"Agent {i + 1}",
                    HomeBuildingId = house.Id,
                    WorkplaceBuildingId = farm.Id,
                    State = AgentState.AtHome
                };

                agent.Inventory.SetAmount(ResourceType.Food, settings.StartingFood);
                agent.Inventory.SetAmount(ResourceType.Wood, settings.StartingWood);
                agent.Inventory.SetAmount(ResourceType.Money, settings.StartingMoney);
                settlement.Agents.Add(agent);
            }

            return new SimulationWorld(settlement);
        }
    }
}
