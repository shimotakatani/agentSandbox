using System.Linq;
using EconSim.Domain;
using EconSim.Simulation;
using NUnit.Framework;

namespace EconSim.Tests
{
    public sealed class OneDaySimulationTests
    {
        [Test]
        public void OneDaySimulation_RunsFullDayWithoutExceptions()
        {
            var settings = new SimulationSettings();
            var world = CreateWorld(settings);

            Assert.DoesNotThrow(() => world.RunOneDay(settings));
        }

        [Test]
        public void OneDaySimulation_AdvancesToNextDayTickZero()
        {
            var settings = new SimulationSettings();
            var world = CreateWorld(settings);

            world.RunOneDay(settings);

            Assert.AreEqual(1, world.CurrentDay);
            Assert.AreEqual(0, world.CurrentTick);
        }

        [Test]
        public void OneDaySimulation_ProducesFoodAndUpdatesMarketRows()
        {
            var settings = new SimulationSettings();
            var world = CreateWorld(settings);
            var farm = world.Settlement.Buildings.Single(building => building.Type == BuildingType.Farm);

            world.RunOneDay(settings);

            Assert.Greater(farm.Storage.GetAmount(ResourceType.Food), 0);
            Assert.NotNull(world.Settlement.Market.GetRow(ResourceType.Food));
            Assert.NotNull(world.Settlement.Market.GetRow(ResourceType.Wood));
            Assert.NotNull(world.Settlement.Market.GetRow(ResourceType.Money));
        }

        [Test]
        public void OneDaySimulation_RecordsFoodDemandWhenAgentsHaveNoFood()
        {
            var settings = new SimulationSettings { StartingFood = 0 };
            var world = CreateWorld(settings);

            world.RunTicks(settings, 121);

            Assert.Greater(world.Settlement.Market.GetRow(ResourceType.Food).Demand, 0);
        }

        private static SimulationWorld CreateWorld(SimulationSettings settings)
        {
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
