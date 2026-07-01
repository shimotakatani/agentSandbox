using System;
using EconSim.Domain;

namespace EconSim.Simulation
{
    public sealed class SimulationWorld
    {
        public SimulationWorld(SettlementData settlement)
        {
            Settlement = settlement ?? throw new ArgumentNullException(nameof(settlement));
        }

        public SettlementData Settlement { get; }

        public int CurrentDay { get; private set; }

        public int CurrentTick { get; private set; }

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
