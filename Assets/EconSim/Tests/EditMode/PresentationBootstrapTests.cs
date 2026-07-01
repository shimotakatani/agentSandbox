using EconSim.Authoring;
using EconSim.Bootstrap;
using EconSim.Presentation;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EconSim.Tests
{
    public sealed class PresentationBootstrapTests
    {
        [Test]
        public void MapView_ConvertsGridToWorld()
        {
            var mapObject = new GameObject("MapView_Test");
            var mapView = mapObject.AddComponent<MapView>();
            mapView.CellSize = 2f;

            var position = mapView.GridToWorld(4, 2);

            Assert.AreEqual(new Vector3(8f, 0f, 4f), position);
            Object.DestroyImmediate(mapObject);
        }

        [Test]
        public void AgentRepresentativeSpawner_CreatesOnlyRepresentativeAgents()
        {
            var scenario = AssetDatabase.LoadAssetAtPath<EconSimScenarioAsset>("Assets/EconSim/Data/Scenario_0_1.asset");
            var world = EconSimScenarioFactory.CreateWorld(scenario);
            var agentsRoot = new GameObject("AgentsRoot_Test");
            var prefabObject = new GameObject("AgentRepresentative_Prefab_Test");
            var mapObject = new GameObject("MapView_Test");
            var sceneRefsObject = new GameObject("SceneRefs_Test");
            var spawnerObject = new GameObject("AgentRepresentativeSpawner_Test");

            var sceneRefs = sceneRefsObject.AddComponent<SceneRefs>();
            sceneRefs.AgentsRoot = agentsRoot.transform;
            sceneRefs.AgentRepresentativePrefab = prefabObject.AddComponent<AgentRepresentativeView>();
            var mapView = mapObject.AddComponent<MapView>();
            var spawner = spawnerObject.AddComponent<AgentRepresentativeSpawner>();

            spawner.Initialize(world, scenario, sceneRefs, mapView);

            Assert.AreEqual(100, world.Settlement.Agents.Count);
            Assert.AreEqual(10, agentsRoot.transform.childCount);

            Object.DestroyImmediate(spawnerObject);
            Object.DestroyImmediate(sceneRefsObject);
            Object.DestroyImmediate(mapObject);
            Object.DestroyImmediate(prefabObject);
            Object.DestroyImmediate(agentsRoot);
        }

        [Test]
        public void EconSimScene_HasRequiredReferences()
        {
            EditorSceneManager.OpenScene("Assets/EconSim/Scenes/EconSim_0_1.unity", OpenSceneMode.Single);

            var sceneRefs = Object.FindAnyObjectByType<SceneRefs>();
            var ground = GameObject.Find("Ground");

            Assert.NotNull(sceneRefs);
            Assert.NotNull(sceneRefs.Scenario);
            Assert.NotNull(sceneRefs.MapRoot);
            Assert.NotNull(sceneRefs.BuildingsRoot);
            Assert.NotNull(sceneRefs.AgentsRoot);
            Assert.NotNull(sceneRefs.MainCamera);
            Assert.NotNull(sceneRefs.SunLight);
            Assert.NotNull(sceneRefs.HousePrefab);
            Assert.NotNull(sceneRefs.FarmPrefab);
            Assert.NotNull(sceneRefs.MarketPrefab);
            Assert.NotNull(sceneRefs.AgentRepresentativePrefab);
            Assert.NotNull(ground);
            Assert.NotNull(ground.GetComponent<MapView>());
        }
    }
}
