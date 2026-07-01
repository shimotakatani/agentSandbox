namespace EconSim.Simulation
{
    public sealed class SimulationSettings
    {
        public int AgentsCount { get; set; } = 100;

        public int RepresentativeAgentsCount { get; set; } = 10;

        public int TicksPerDay { get; set; } = 144;

        public int MinutesPerTick { get; set; } = 10;

        public int StartingFood { get; set; } = 5;

        public int StartingWood { get; set; } = 0;

        public int StartingMoney { get; set; } = 25;
    }
}
