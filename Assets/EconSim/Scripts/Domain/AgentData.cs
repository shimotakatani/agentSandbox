namespace EconSim.Domain
{
    public sealed class AgentData
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public int HomeBuildingId { get; set; }

        public int WorkplaceBuildingId { get; set; }

        public AgentState State { get; set; } = AgentState.Idle;

        public ResourceInventory Inventory { get; } = new();
    }
}
