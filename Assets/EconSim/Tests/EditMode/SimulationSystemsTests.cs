using System;
using System.Linq;
using EconSim.Domain;
using EconSim.Simulation;
using EconSim.Systems;
using NUnit.Framework;

namespace EconSim.Tests
{
    public sealed class SimulationSystemsTests
    {
        [Test]
        public void SimulationClock_AdvancesTick()
        {
            var settings = new SimulationSettings();
            var world = CreateWorld(settings);
            var clock = new SimulationClock();

            clock.Tick(world, settings);

            Assert.AreEqual(0, world.CurrentDay);
            Assert.AreEqual(1, world.CurrentTick);
        }

        [Test]
        public void SimulationClock_StartsNextDayAfterLastTick()
        {
            var settings = new SimulationSettings();
            var world = CreateWorld(settings);
            var clock = new SimulationClock();
            world.SetTime(2, 143);

            clock.Tick(world, settings);

            Assert.AreEqual(3, world.CurrentDay);
            Assert.AreEqual(0, world.CurrentTick);
        }

        [Test]
        public void SimulationClock_RejectsInvalidTicksPerDay()
        {
            var settings = new SimulationSettings { TicksPerDay = 0 };
            var world = CreateWorld(settings);
            var clock = new SimulationClock();

            Assert.Throws<ArgumentOutOfRangeException>(() => clock.Tick(world, settings));
        }

        [Test]
        public void DayCycleSystem_ResetsMarketDailyCountersAtDayStart()
        {
            var settings = new SimulationSettings();
            var world = CreateWorld(settings);
            var row = world.Settlement.Market.GetRow(ResourceType.Food);
            row.Demand = 7;
            row.Supply = 11;
            row.DailyDelta = 3;
            var system = new DayCycleSystem();

            system.Tick(world, settings);

            Assert.AreEqual(0, row.Demand);
            Assert.AreEqual(0, row.Supply);
            Assert.AreEqual(0, row.DailyDelta);
        }

        [Test]
        public void AgentRoutineSystem_SetsAtHomeBeforeWork()
        {
            var settings = new SimulationSettings();
            var world = CreateWorld(settings);
            var system = new AgentRoutineSystem();
            world.SetTime(0, 35);

            system.Tick(world, settings);

            Assert.AreEqual(AgentState.AtHome, world.Settlement.Agents[0].State);
        }

        [Test]
        public void AgentRoutineSystem_SetsWorkingDuringWorkTicks()
        {
            var settings = new SimulationSettings();
            var world = CreateWorld(settings);
            var system = new AgentRoutineSystem();
            world.SetTime(0, 36);

            system.Tick(world, settings);

            Assert.AreEqual(AgentState.Working, world.Settlement.Agents[0].State);
        }

        [Test]
        public void AgentRoutineSystem_SetsMarketStatesAfterWork()
        {
            var settings = new SimulationSettings();
            var world = CreateWorld(settings);
            var system = new AgentRoutineSystem();

            world.SetTime(0, 84);
            system.Tick(world, settings);
            Assert.AreEqual(AgentState.GoingToMarket, world.Settlement.Agents[0].State);

            world.SetTime(0, 96);
            system.Tick(world, settings);
            Assert.AreEqual(AgentState.AtMarket, world.Settlement.Agents[0].State);
        }

        [Test]
        public void AgentRoutineSystem_SetsIdleWhenWorkplaceIsInvalid()
        {
            var settings = new SimulationSettings();
            var world = CreateWorld(settings);
            var system = new AgentRoutineSystem();
            world.Settlement.Agents[0].WorkplaceBuildingId = 999;
            world.SetTime(0, 36);

            system.Tick(world, settings);

            Assert.AreEqual(AgentState.Idle, world.Settlement.Agents[0].State);
        }

        [Test]
        public void ProductionSystem_FarmWorkersProduceFoodAtProductionTicks()
        {
            var settings = new SimulationSettings();
            var world = CreateWorld(settings);
            var routine = new AgentRoutineSystem();
            var production = new ProductionSystem();
            var farm = world.Settlement.Buildings.Single(building => building.Type == BuildingType.Farm);
            world.SetTime(0, 48);
            routine.Tick(world, settings);

            production.Tick(world, settings);

            Assert.AreEqual(settings.AgentsCount, farm.Storage.GetAmount(ResourceType.Food));
        }

        [Test]
        public void ConsumptionSystem_AgentConsumesFoodAtConsumptionTick()
        {
            var settings = new SimulationSettings { AgentsCount = 1, StartingFood = 1 };
            var world = CreateWorld(settings);
            var system = new ConsumptionSystem();
            world.SetTime(0, 120);

            system.Tick(world, settings);

            Assert.AreEqual(0, world.Settlement.Agents[0].Inventory.GetAmount(ResourceType.Food));
            Assert.AreEqual(0, world.Settlement.Market.GetRow(ResourceType.Food).Demand);
        }

        [Test]
        public void ConsumptionSystem_AddsFoodDemandWhenAgentHasNoFood()
        {
            var settings = new SimulationSettings { AgentsCount = 1, StartingFood = 0 };
            var world = CreateWorld(settings);
            var system = new ConsumptionSystem();
            world.SetTime(0, 120);

            system.Tick(world, settings);

            Assert.AreEqual(1, world.Settlement.Market.GetRow(ResourceType.Food).Demand);
        }

        [Test]
        public void MarketSystem_UpdatesRowsForFoodWoodMoney()
        {
            var settings = new SimulationSettings();
            var world = CreateWorld(settings);
            var farm = world.Settlement.Buildings.Single(building => building.Type == BuildingType.Farm);
            var marketBuilding = world.Settlement.Buildings.Single(building => building.Type == BuildingType.Market);
            var dayCycle = new DayCycleSystem();
            var market = new MarketSystem(dayCycle);
            farm.Storage.SetAmount(ResourceType.Food, 12);
            marketBuilding.Storage.SetAmount(ResourceType.Food, 4);
            marketBuilding.Storage.SetAmount(ResourceType.Wood, 6);
            marketBuilding.Storage.SetAmount(ResourceType.Money, 8);

            dayCycle.Tick(world, settings);
            market.Tick(world, settings);

            Assert.AreEqual(4, world.Settlement.Market.GetRow(ResourceType.Food).Stock);
            Assert.AreEqual(12, world.Settlement.Market.GetRow(ResourceType.Food).Supply);
            Assert.AreEqual(6, world.Settlement.Market.GetRow(ResourceType.Wood).Stock);
            Assert.AreEqual(8, world.Settlement.Market.GetRow(ResourceType.Money).Stock);
            Assert.AreEqual(2508, world.Settlement.Market.GetRow(ResourceType.Money).Supply);
        }

        [Test]
        public void MarketSystem_IncreasesFoodPriceWhenDemandExceedsSupply()
        {
            var settings = new SimulationSettings();
            var world = CreateWorld(settings);
            var dayCycle = new DayCycleSystem();
            var market = new MarketSystem(dayCycle);
            var foodRow = world.Settlement.Market.GetRow(ResourceType.Food);
            foodRow.Demand = 5;

            market.Tick(world, settings);

            Assert.AreEqual(3m, foodRow.Price);
        }

        [Test]
        public void MarketSystem_LeavesStockZeroWhenMarketBuildingIsMissing()
        {
            var settings = new SimulationSettings();
            var world = CreateWorld(settings);
            var dayCycle = new DayCycleSystem();
            var market = new MarketSystem(dayCycle);
            world.Settlement.Market.BuildingId = 999;

            market.Tick(world, settings);

            Assert.AreEqual(0, world.Settlement.Market.GetRow(ResourceType.Food).Stock);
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
