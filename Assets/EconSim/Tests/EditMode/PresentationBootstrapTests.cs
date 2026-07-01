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
            Assert.NotNull(sceneRefs.MainCanvas);
            Assert.NotNull(sceneRefs.MarketTableView);
            Assert.NotNull(sceneRefs.SimulationStatusView);
            Assert.NotNull(sceneRefs.SimulationControlsView);
            Assert.NotNull(sceneRefs.HousePrefab);
            Assert.NotNull(sceneRefs.FarmPrefab);
            Assert.NotNull(sceneRefs.MarketPrefab);
            Assert.NotNull(sceneRefs.AgentRepresentativePrefab);
            Assert.NotNull(ground);
            Assert.NotNull(ground.GetComponent<MapView>());

            var eventSystem = GameObject.Find("EventSystem");
            Assert.NotNull(eventSystem);
            AssertHasComponent(eventSystem, "UnityEngine.InputSystem.UI.InputSystemUIInputModule");
            AssertDoesNotHaveComponent(eventSystem, "UnityEngine.EventSystems.StandaloneInputModule");
        }

        [Test]
        public void EconSimUiPrefabs_HaveTextMeshProFonts()
        {
            Assert.NotNull(AssetDatabase.LoadAssetAtPath<Object>("Assets/EconSim/Resources/TMP Settings.asset"));
            AssertTextMeshProFontsAssigned("Assets/EconSim/Prefabs/UI/MarketTableRow_Prefab.prefab");
            AssertTextMeshProFontsAssigned("Assets/EconSim/Prefabs/UI/MarketTable_Prefab.prefab");
            AssertTextMeshProFontsAssigned("Assets/EconSim/Prefabs/UI/SimulationStatus_Prefab.prefab");
            AssertTextMeshProFontsAssigned("Assets/EconSim/Prefabs/UI/SimulationControls_Prefab.prefab");
        }

        private static void AssertHasComponent(GameObject gameObject, string componentTypeName)
        {
            foreach (var component in gameObject.GetComponents<MonoBehaviour>())
            {
                if (component != null && component.GetType().FullName == componentTypeName)
                {
                    return;
                }
            }

            Assert.Fail($"{gameObject.name} does not have {componentTypeName}.");
        }

        private static void AssertDoesNotHaveComponent(GameObject gameObject, string componentTypeName)
        {
            foreach (var component in gameObject.GetComponents<MonoBehaviour>())
            {
                Assert.AreNotEqual(componentTypeName, component.GetType().FullName);
            }
        }

        private static void AssertTextMeshProFontsAssigned(string prefabPath)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
            Assert.NotNull(prefab);

            var textCount = 0;
            foreach (var component in prefab.GetComponentsInChildren<MonoBehaviour>(true))
            {
                if (component == null || component.GetType().FullName != "TMPro.TextMeshProUGUI")
                {
                    continue;
                }

                textCount++;
                var fontProperty = component.GetType().GetProperty("font");
                var font = fontProperty?.GetValue(component);
                Assert.NotNull(font, $"{prefabPath} has TextMeshProUGUI without font asset.");

                var rectTransform = component.GetComponent<RectTransform>();
                Assert.Greater(rectTransform.rect.width, 0f, $"{prefabPath} has TextMeshProUGUI with zero width.");
                Assert.Greater(rectTransform.rect.height, 0f, $"{prefabPath} has TextMeshProUGUI with zero height.");
            }

            Assert.Greater(textCount, 0, $"{prefabPath} should contain TextMeshProUGUI components.");
        }
    }
}
