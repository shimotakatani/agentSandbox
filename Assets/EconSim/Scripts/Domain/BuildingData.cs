namespace EconSim.Domain
{
    public sealed class BuildingData
    {
        public int Id { get; set; }

        public BuildingType Type { get; set; }

        public string Name { get; set; } = string.Empty;

        public int GridX { get; set; }

        public int GridY { get; set; }

        public ResourceInventory Storage { get; } = new();
    }
}
