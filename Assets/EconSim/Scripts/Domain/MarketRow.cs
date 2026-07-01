namespace EconSim.Domain
{
    public sealed class MarketRow
    {
        public ResourceType Resource { get; set; }

        public int Stock { get; set; }

        public int Demand { get; set; }

        public int Supply { get; set; }

        public decimal Price { get; set; }

        public int DailyDelta { get; set; }
    }
}
