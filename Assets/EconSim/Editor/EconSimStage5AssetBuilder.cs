using EconSim.Authoring;
using EconSim.Bootstrap;
using EconSim.Presentation;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EconSim.Editor
{
    public static class EconSimStage5AssetBuilder
    {
        private const string Root = "Assets/EconSim";

        [MenuItem("EconSim/Build Stage 5 Placeholder Scene")]
        public static void Build()
        {
            EnsureFolders();

            var mapMaterial = CreateMaterial("Materials/Map/MapGround_Mat.mat", new Color(0.45f, 0.56f, 0.48f));
            var houseMaterial = CreateMaterial("Materials/Buildings/House_Mat.mat", new Color(0.92f, 0.78f, 0.55f));
            var farmMaterial = CreateMaterial("Materials/Buildings/Farm_Mat.mat", new Color(0.25f, 0.62f, 0.27f));
            var marketMaterial = CreateMaterial("Materials/Buildings/Market_Mat.mat", new Color(0.24f, 0.43f, 0.82f));
            var agentMaterial = CreateMaterial("Materials/Agents/AgentRepresentative_Mat.mat", new Color(0.95f, 0.95f, 0.86f));

            var housePrefab = CreateBuildingPrefab("Prefabs/Buildings/House_Prefab.prefab", "House_Prefab", houseMaterial, new Vector3(1.5f, 1f, 1.5f));
            var farmPrefab = CreateBuildingPrefab("Prefabs/Buildings/Farm_Prefab.prefab", "Farm_Prefab", farmMaterial, new Vector3(2.5f, 0.2f, 2.5f));
            var marketPrefab = CreateBuildingPrefab("Prefabs/Buildings/Market_Prefab.prefab", "Market_Prefab", marketMaterial, new Vector3(2f, 1.2f, 2f));
            var agentPrefab = CreateAgentPrefab(agentMaterial);

            AssignBuildingPrefab("Data/Buildings/House.asset", housePrefab.gameObject);
            AssignBuildingPrefab("Data/Buildings/Farm.asset", farmPrefab.gameObject);
            AssignBuildingPrefab("Data/Buildings/Market.asset", marketPrefab.gameObject);

            CreateScene(mapMaterial, housePrefab, farmPrefab, marketPrefab, agentPrefab);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void EnsureFolders()
        {
            EnsureFolder("Assets", "EconSim");
            EnsureFolder(Root, "Scenes");
            EnsureFolder(Root, "Prefabs");
            EnsureFolder($"{Root}/Prefabs", "Buildings");
            EnsureFolder($"{Root}/Prefabs", "Agents");
            EnsureFolder(Root, "Materials");
            EnsureFolder($"{Root}/Materials", "Map");
            EnsureFolder($"{Root}/Materials", "Buildings");
            EnsureFolder($"{Root}/Materials", "Agents");
        }

        private static void EnsureFolder(string parent, string child)
        {
            var path = $"{parent}/{child}";
            if (!AssetDatabase.IsValidFolder(path))
            {
                AssetDatabase.CreateFolder(parent, child);
            }
        }

        private static Material CreateMaterial(string relativePath, Color color)
        {
            var path = $"{Root}/{relativePath}";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                AssetDatabase.CreateAsset(material, path);
            }

            material.color = color;
            if (material.HasProperty("_BaseColor"))
            {
                material.SetColor("_BaseColor", color);
            }

            EditorUtility.SetDirty(material);
            return material;
        }

        private static BuildingView CreateBuildingPrefab(string relativePath, string prefabName, Material material, Vector3 visualScale)
        {
            var root = new GameObject(prefabName);
            var view = root.AddComponent<BuildingView>();
            var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = "Visual";
            cube.transform.SetParent(root.transform, false);
            cube.transform.localPosition = Vector3.up * (visualScale.y * 0.5f);
            cube.transform.localScale = visualScale;
            cube.GetComponent<Renderer>().sharedMaterial = material;

            var path = $"{Root}/{relativePath}";
            var savedRoot = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return savedRoot.GetComponent<BuildingView>();
        }

        private static AgentRepresentativeView CreateAgentPrefab(Material material)
        {
            var root = new GameObject("AgentRepresentative_Prefab");
            var view = root.AddComponent<AgentRepresentativeView>();
            var capsule = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            capsule.name = "Visual";
            capsule.transform.SetParent(root.transform, false);
            capsule.transform.localPosition = Vector3.up * 0.4f;
            capsule.transform.localScale = new Vector3(0.4f, 0.8f, 0.4f);
            capsule.GetComponent<Renderer>().sharedMaterial = material;

            var path = $"{Root}/Prefabs/Agents/AgentRepresentative_Prefab.prefab";
            var savedRoot = PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return savedRoot.GetComponent<AgentRepresentativeView>();
        }

        private static void AssignBuildingPrefab(string relativePath, GameObject prefab)
        {
            var definition = AssetDatabase.LoadAssetAtPath<BuildingDefinitionAsset>($"{Root}/{relativePath}");
            definition.Prefab = prefab;
            EditorUtility.SetDirty(definition);
        }

        private static void CreateScene(
            Material mapMaterial,
            BuildingView housePrefab,
            BuildingView farmPrefab,
            BuildingView marketPrefab,
            AgentRepresentativeView agentPrefab)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var root = new GameObject("EconSimRoot");
            var sceneRefs = root.AddComponent<SceneRefs>();
            root.AddComponent<GameBootstrap>();
            root.AddComponent<BuildingViewSpawner>();
            root.AddComponent<AgentRepresentativeSpawner>();
            root.AddComponent<SimulationTicker>();

            var mapRoot = new GameObject("MapRoot").transform;
            var buildingsRoot = new GameObject("BuildingsRoot").transform;
            var agentsRoot = new GameObject("AgentsRoot").transform;

            var ground = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ground.name = "Ground";
            ground.transform.SetParent(mapRoot, false);
            ground.transform.position = new Vector3(4f, -0.05f, 2f);
            ground.transform.localScale = new Vector3(20f, 0.1f, 20f);
            ground.GetComponent<Renderer>().sharedMaterial = mapMaterial;
            ground.AddComponent<MapView>();

            var cameraObject = new GameObject("Main Camera");
            var camera = cameraObject.AddComponent<Camera>();
            cameraObject.tag = "MainCamera";
            camera.transform.position = new Vector3(8f, 12f, -10f);
            camera.transform.rotation = Quaternion.Euler(55f, 40f, 0f);
            camera.orthographic = true;
            camera.orthographicSize = 10f;

            var lightObject = new GameObject("Directional Light");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1f;
            light.transform.rotation = Quaternion.Euler(50f, -30f, 0f);

            sceneRefs.Scenario = AssetDatabase.LoadAssetAtPath<EconSimScenarioAsset>($"{Root}/Data/Scenario_0_1.asset");
            sceneRefs.MapRoot = mapRoot;
            sceneRefs.BuildingsRoot = buildingsRoot;
            sceneRefs.AgentsRoot = agentsRoot;
            sceneRefs.MainCamera = camera;
            sceneRefs.SunLight = light;
            sceneRefs.HousePrefab = housePrefab;
            sceneRefs.FarmPrefab = farmPrefab;
            sceneRefs.MarketPrefab = marketPrefab;
            sceneRefs.AgentRepresentativePrefab = agentPrefab;

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, $"{Root}/Scenes/EconSim_0_1.unity");
        }
    }
}
