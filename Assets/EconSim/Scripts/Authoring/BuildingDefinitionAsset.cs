using EconSim.Domain;
using UnityEngine;

namespace EconSim.Authoring
{
    [CreateAssetMenu(menuName = "EconSim/Building Definition", fileName = "BuildingDefinition")]
    public sealed class BuildingDefinitionAsset : ScriptableObject
    {
        public BuildingType Type;
        public string DisplayName = string.Empty;
        public string Description = string.Empty;
        public bool IsResidence;
        public bool IsWorkplace;
        public bool IsMarket;
        public Sprite Icon;
        public GameObject Prefab;
    }
}
