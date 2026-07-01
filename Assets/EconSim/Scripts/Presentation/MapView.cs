using UnityEngine;

namespace EconSim.Presentation
{
    public sealed class MapView : MonoBehaviour
    {
        [SerializeField] private float cellSize = 2f;

        public float CellSize
        {
            get => cellSize;
            set => cellSize = value;
        }

        public Vector3 GridToWorld(int gridX, int gridY)
        {
            return new Vector3(gridX * cellSize, 0f, gridY * cellSize);
        }
    }
}
