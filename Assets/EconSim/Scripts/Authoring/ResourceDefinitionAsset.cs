using EconSim.Domain;
using UnityEngine;

namespace EconSim.Authoring
{
    [CreateAssetMenu(menuName = "EconSim/Resource Definition", fileName = "ResourceDefinition")]
    public sealed class ResourceDefinitionAsset : ScriptableObject
    {
        [SerializeField] private int basePrice = 1;

        public ResourceType Type;
        public string DisplayName = string.Empty;
        public string Description = string.Empty;
        public Sprite Icon;

        public decimal BasePrice
        {
            get => basePrice;
            set => basePrice = decimal.ToInt32(value);
        }
    }
}
