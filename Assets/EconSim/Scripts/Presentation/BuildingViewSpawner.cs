using System;
using EconSim.Bootstrap;
using EconSim.Domain;
using EconSim.Simulation;
using UnityEngine;

namespace EconSim.Presentation
{
    public sealed class BuildingViewSpawner : MonoBehaviour
    {
        public void Initialize(SimulationWorld world, SceneRefs sceneRefs, MapView mapView)
        {
            if (world == null)
            {
                throw new ArgumentNullException(nameof(world));
            }

            if (sceneRefs == null)
            {
                throw new ArgumentNullException(nameof(sceneRefs));
            }

            if (mapView == null)
            {
                throw new ArgumentNullException(nameof(mapView));
            }

            if (sceneRefs.BuildingsRoot == null)
            {
                throw new InvalidOperationException("BuildingsRoot is not assigned.");
            }

            foreach (var building in world.Settlement.Buildings)
            {
                var prefab = GetPrefab(sceneRefs, building.Type);
                var position = mapView.GridToWorld(building.GridX, building.GridY);
                var view = Instantiate(prefab, position, Quaternion.identity, sceneRefs.BuildingsRoot);
                view.name = $"{building.Type}_{building.Id}";
                view.Bind(building);
            }
        }

        private static BuildingView GetPrefab(SceneRefs sceneRefs, BuildingType buildingType)
        {
            var prefab = buildingType switch
            {
                BuildingType.House => sceneRefs.HousePrefab,
                BuildingType.Farm => sceneRefs.FarmPrefab,
                BuildingType.Market => sceneRefs.MarketPrefab,
                _ => null
            };

            if (prefab == null)
            {
                throw new InvalidOperationException($"Building prefab is not assigned for type {buildingType}.");
            }

            return prefab;
        }
    }
}
