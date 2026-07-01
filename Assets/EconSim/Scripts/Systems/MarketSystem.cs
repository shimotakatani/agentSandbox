using System;
using EconSim.Domain;
using EconSim.Simulation;

namespace EconSim.Systems
{
    public sealed class MarketSystem
    {
        private const decimal BaseFoodPrice = 2m;
        private const decimal BaseWoodPrice = 3m;
        private const decimal BaseMoneyPrice = 1m;

        private readonly DayCycleSystem dayCycleSystem;

        public MarketSystem(DayCycleSystem dayCycleSystem)
        {
            this.dayCycleSystem = dayCycleSystem ?? throw new ArgumentNullException(nameof(dayCycleSystem));
        }

        public void Tick(SimulationWorld world, SimulationSettings settings)
        {
            if (world == null)
            {
                throw new ArgumentNullException(nameof(world));
            }

            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            UpdateRow(world, ResourceType.Food, BaseFoodPrice);
            UpdateRow(world, ResourceType.Wood, BaseWoodPrice);
            UpdateRow(world, ResourceType.Money, BaseMoneyPrice);
        }

        private void UpdateRow(SimulationWorld world, ResourceType resource, decimal basePrice)
        {
            var row = world.Settlement.Market.GetRow(resource);
            row.Stock = GetMarketStock(world, resource);
            row.Supply = GetSupply(world, resource);

            if (resource != ResourceType.Food)
            {
                row.Demand = 0;
            }

            row.Price = CalculatePrice(basePrice, row.Demand, row.Supply);
            row.DailyDelta = row.Stock - dayCycleSystem.GetStockAtStartOfDay(resource);
        }

        private static int GetMarketStock(SimulationWorld world, ResourceType resource)
        {
            var marketBuildingId = world.Settlement.Market.BuildingId;
            foreach (var building in world.Settlement.Buildings)
            {
                if (building.Id == marketBuildingId && building.Type == BuildingType.Market)
                {
                    return building.Storage.GetAmount(resource);
                }
            }

            return 0;
        }

        private static int GetSupply(SimulationWorld world, ResourceType resource)
        {
            return resource switch
            {
                ResourceType.Food => GetFoodSupply(world),
                ResourceType.Wood => GetWoodSupply(world),
                ResourceType.Money => GetMoneySupply(world),
                _ => 0
            };
        }

        private static int GetFoodSupply(SimulationWorld world)
        {
            var supply = 0;
            foreach (var building in world.Settlement.Buildings)
            {
                if (building.Type == BuildingType.Farm)
                {
                    supply += building.Storage.GetAmount(ResourceType.Food);
                }
            }

            return supply;
        }

        private static int GetWoodSupply(SimulationWorld world)
        {
            var supply = 0;
            foreach (var building in world.Settlement.Buildings)
            {
                supply += building.Storage.GetAmount(ResourceType.Wood);
            }

            return supply;
        }

        private static int GetMoneySupply(SimulationWorld world)
        {
            var supply = 0;
            foreach (var agent in world.Settlement.Agents)
            {
                supply += agent.Inventory.GetAmount(ResourceType.Money);
            }

            foreach (var building in world.Settlement.Buildings)
            {
                supply += building.Storage.GetAmount(ResourceType.Money);
            }

            return supply;
        }

        private static decimal CalculatePrice(decimal basePrice, int demand, int supply)
        {
            if (demand > supply)
            {
                return basePrice + 1m;
            }

            if (supply > demand)
            {
                return Math.Max(1m, basePrice - 1m);
            }

            return basePrice;
        }
    }
}
