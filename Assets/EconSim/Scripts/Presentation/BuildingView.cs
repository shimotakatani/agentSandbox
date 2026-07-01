using EconSim.Domain;
using UnityEngine;

namespace EconSim.Presentation
{
    public sealed class BuildingView : MonoBehaviour
    {
        [SerializeField] private TextMesh nameLabel;

        public int BuildingId { get; private set; }

        public BuildingType BuildingType { get; private set; }

        public void Bind(BuildingData building)
        {
            BuildingId = building.Id;
            BuildingType = building.Type;

            if (nameLabel != null)
            {
                nameLabel.text = building.Name;
            }
        }
    }
}
