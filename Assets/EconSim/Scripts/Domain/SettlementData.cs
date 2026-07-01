using System.Collections.Generic;

namespace EconSim.Domain
{
    public sealed class SettlementData
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public List<AgentData> Agents { get; } = new();

        public List<BuildingData> Buildings { get; } = new();

        public MarketData Market { get; set; } = new();
    }
}
