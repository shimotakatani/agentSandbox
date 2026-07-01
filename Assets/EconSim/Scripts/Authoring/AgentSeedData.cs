using System;

namespace EconSim.Authoring
{
    [Serializable]
    public sealed class AgentSeedData
    {
        public int Id;
        public string Name = string.Empty;
        public int HomeBuildingId;
        public int WorkplaceBuildingId;
        public int StartingFood;
        public int StartingWood;
        public int StartingMoney;
        public bool IsRepresentative;
    }
}
