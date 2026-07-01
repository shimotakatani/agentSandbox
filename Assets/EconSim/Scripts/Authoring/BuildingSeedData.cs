using System;

namespace EconSim.Authoring
{
    [Serializable]
    public sealed class BuildingSeedData
    {
        public int Id;
        public BuildingDefinitionAsset Definition;
        public string Name = string.Empty;
        public int GridX;
        public int GridY;
    }
}
