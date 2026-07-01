using System;
using EconSim.Domain;
using EconSim.Systems;

namespace EconSim.Simulation
{
    public sealed class SimulationWorld
    {
        private readonly DayCycleSystem dayCycleSystem = new();
        private readonly AgentRoutineSystem agentRoutineSystem = new();
        private readonly ProductionSystem productionSystem = new();
        private readonly ConsumptionSystem consumptionSystem = new();
        private readonly SimulationClock simulationClock = new();
        private readonly MarketSystem marketSystem;

        public SimulationWorld(SettlementData settlement)
        {
            Settlement = settlement ?? throw new ArgumentNullException(nameof(settlement));
            marketSystem = new MarketSystem(dayCycleSystem);
        }

        public SettlementData Settlement { get; }

        public int CurrentDay { get; private set; }

        public int CurrentTick { get; private set; }

        public void Tick(SimulationSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            dayCycleSystem.Tick(this, settings);
            agentRoutineSystem.Tick(this, settings);
            productionSystem.Tick(this, settings);
            consumptionSystem.Tick(this, settings);
            marketSystem.Tick(this, settings);
            simulationClock.Tick(this, settings);
        }

        public void RunTicks(SimulationSettings settings, int tickCount)
        {
            if (tickCount < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(tickCount), "Tick count cannot be negative.");
            }

            for (var i = 0; i < tickCount; i++)
            {
                Tick(settings);
            }
        }

        public void RunOneDay(SimulationSettings settings)
        {
            if (settings == null)
            {
                throw new ArgumentNullException(nameof(settings));
            }

            RunTicks(settings, settings.TicksPerDay);
        }

        public void SetTime(int currentDay, int currentTick)
        {
            if (currentDay < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(currentDay), "Current day cannot be negative.");
            }

            if (currentTick < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(currentTick), "Current tick cannot be negative.");
            }

            CurrentDay = currentDay;
            CurrentTick = currentTick;
        }
    }
}
