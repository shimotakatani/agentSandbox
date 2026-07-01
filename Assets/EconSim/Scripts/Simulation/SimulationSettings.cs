using System;
using UnityEngine;

namespace EconSim.Simulation
{
    [Serializable]
    public sealed class SimulationSettings
    {
        [SerializeField] private int agentsCount = 100;
        [SerializeField] private int representativeAgentsCount = 10;
        [SerializeField] private int ticksPerDay = 144;
        [SerializeField] private int minutesPerTick = 10;
        [SerializeField] private int startingFood = 5;
        [SerializeField] private int startingWood;
        [SerializeField] private int startingMoney = 25;

        public int AgentsCount
        {
            get => agentsCount;
            set => agentsCount = value;
        }

        public int RepresentativeAgentsCount
        {
            get => representativeAgentsCount;
            set => representativeAgentsCount = value;
        }

        public int TicksPerDay
        {
            get => ticksPerDay;
            set => ticksPerDay = value;
        }

        public int MinutesPerTick
        {
            get => minutesPerTick;
            set => minutesPerTick = value;
        }

        public int StartingFood
        {
            get => startingFood;
            set => startingFood = value;
        }

        public int StartingWood
        {
            get => startingWood;
            set => startingWood = value;
        }

        public int StartingMoney
        {
            get => startingMoney;
            set => startingMoney = value;
        }
    }
}
