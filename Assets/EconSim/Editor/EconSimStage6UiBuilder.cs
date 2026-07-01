using EconSim.Bootstrap;
using EconSim.Presentation.UI;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace EconSim.Editor
{
    public static class EconSimStage6UiBuilder
    {
        private const string Root = "Assets/EconSim";
        private const string ScenePath = Root + "/Scenes/EconSim_0_1.unity";
        private const string DefaultFontPath = "Assets/SharedAssets/TextMeshPro/Resources/FontsAndMaterials/LiberationSansSDF.asset";
        private const string TmpSettingsPath = Root + "/Resources/TMP Settings.asset";

        [MenuItem("EconSim/Build Stage 6 UI")]
        public static void Build()
        {
            EnsureFolders();

            var rowPrefab = CreateMarketTableRowPrefab();
            var tablePrefab = CreateMarketTablePrefab(rowPrefab);
            var statusPrefab = CreateSimulationStatusPrefab();
            var controlsPrefab = CreateSimulationControlsPrefab();

            AddUiToScene(tablePrefab, statusPrefab, controlsPrefab);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        private static void EnsureFolders()
        {
            EnsureFolder("Assets", "EconSim");
            EnsureFolder(Root, "Prefabs");
            EnsureFolder($"{Root}/Prefabs", "UI");
            EnsureFolder(Root, "Materials");
            EnsureFolder($"{Root}/Materials", "UI");
            EnsureFolder(Root, "Resources");
            EnsureTmpSettings();
        }

        private static void EnsureFolder(string parent, string child)
        {
            var path = $"{parent}/{child}";
            if (!AssetDatabase.IsValidFolder(path))
            {
                AssetDatabase.CreateFolder(parent, child);
            }
        }

        private static MarketTableRowView CreateMarketTableRowPrefab()
        {
            var root = CreateUiObject("MarketTableRow_Prefab");
            var layout = root.AddComponent<HorizontalLayoutGroup>();
            layout.childControlWidth = true;
            layout.childForceExpandWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandHeight = true;
            layout.spacing = 8f;

            var rowView = root.AddComponent<MarketTableRowView>();
            rowView.ResourceText = AddCell(root.transform, "ResourceText", TextAlignmentOptions.Left);
            rowView.StockText = AddCell(root.transform, "StockText", TextAlignmentOptions.Right);
            rowView.DemandText = AddCell(root.transform, "DemandText", TextAlignmentOptions.Right);
            rowView.SupplyText = AddCell(root.transform, "SupplyText", TextAlignmentOptions.Right);
            rowView.PriceText = AddCell(root.transform, "PriceText", TextAlignmentOptions.Right);
            rowView.DailyDeltaText = AddCell(root.transform, "DailyDeltaText", TextAlignmentOptions.Right);

            SetSize(root, 660f, 28f);
            const string path = Root + "/Prefabs/UI/MarketTableRow_Prefab.prefab";
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<MarketTableRowView>(path);
        }

        private static MarketTableView CreateMarketTablePrefab(MarketTableRowView rowPrefab)
        {
            var root = CreatePanelRoot("MarketTable_Prefab", new Vector2(700f, 170f));

            var title = AddPositionedText(root.transform, "Title", "Market", 22f, TextAlignmentOptions.Left, new Vector2(16f, -12f), new Vector2(220f, 30f));
            title.fontStyle = FontStyles.Bold;

            var header = CreateUiObject("HeaderRow", root.transform);
            Anchor(header.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(16f, -48f), new Vector2(660f, 26f));
            var headerBackground = header.AddComponent<Image>();
            headerBackground.color = new Color(0.1f, 0.12f, 0.15f, 0.92f);
            AddHeaderCell(header.transform, "ResourceHeader", "Resource", TextAlignmentOptions.Left, 0f);
            AddHeaderCell(header.transform, "StockHeader", "Stock", TextAlignmentOptions.Right, 116f);
            AddHeaderCell(header.transform, "DemandHeader", "Demand", TextAlignmentOptions.Right, 224f);
            AddHeaderCell(header.transform, "SupplyHeader", "Supply", TextAlignmentOptions.Right, 332f);
            AddHeaderCell(header.transform, "PriceHeader", "Price", TextAlignmentOptions.Right, 440f);
            AddHeaderCell(header.transform, "DailyDeltaHeader", "Daily Delta", TextAlignmentOptions.Right, 548f);

            var rowsRoot = CreateUiObject("RowsRoot", root.transform);
            Anchor(rowsRoot.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(16f, -80f), new Vector2(660f, 84f));
            var rowsLayout = rowsRoot.AddComponent<VerticalLayoutGroup>();
            rowsLayout.spacing = 3f;
            rowsLayout.childControlHeight = true;
            rowsLayout.childControlWidth = true;
            rowsLayout.childForceExpandHeight = false;
            rowsLayout.childForceExpandWidth = true;

            var tableView = root.AddComponent<MarketTableView>();
            tableView.RowsRoot = rowsRoot.transform;
            tableView.RowPrefab = rowPrefab;

            const string path = Root + "/Prefabs/UI/MarketTable_Prefab.prefab";
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<MarketTableView>(path);
        }

        private static SimulationStatusView CreateSimulationStatusPrefab()
        {
            var root = CreatePanelRoot("SimulationStatus_Prefab", new Vector2(300f, 166f));

            var view = root.AddComponent<SimulationStatusView>();
            view.DayText = AddPositionedText(root.transform, "DayText", "Day 0", 20f, TextAlignmentOptions.Left, new Vector2(16f, -12f), new Vector2(260f, 26f));
            view.TickText = AddPositionedText(root.transform, "TickText", "Tick 0 / 144", 18f, TextAlignmentOptions.Left, new Vector2(16f, -42f), new Vector2(260f, 24f));
            view.TimeOfDayText = AddPositionedText(root.transform, "TimeOfDayText", "00:00", 30f, TextAlignmentOptions.Left, new Vector2(16f, -70f), new Vector2(260f, 38f));
            view.AgentsText = AddPositionedText(root.transform, "AgentsText", "Agents 100", 18f, TextAlignmentOptions.Left, new Vector2(16f, -112f), new Vector2(260f, 24f));
            view.VisibleAgentsText = AddPositionedText(root.transform, "VisibleAgentsText", "Visible 10", 18f, TextAlignmentOptions.Left, new Vector2(16f, -138f), new Vector2(260f, 24f));

            const string path = Root + "/Prefabs/UI/SimulationStatus_Prefab.prefab";
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<SimulationStatusView>(path);
        }

        private static SimulationControlsView CreateSimulationControlsPrefab()
        {
            var root = CreatePanelRoot("SimulationControls_Prefab", new Vector2(380f, 136f));

            var view = root.AddComponent<SimulationControlsView>();

            var buttonsRow = CreateUiObject("ButtonsRow", root.transform);
            Anchor(buttonsRow.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(14f, -14f), new Vector2(352f, 42f));

            view.PauseResumeButton = AddButton(buttonsRow.transform, "PauseResumeButton", "Pause", out var pauseLabel);
            Anchor(view.PauseResumeButton.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(0f, 0f), new Vector2(170f, 42f));
            view.PauseResumeLabel = pauseLabel;
            view.StepButton = AddButton(buttonsRow.transform, "StepButton", "Step", out _);
            Anchor(view.StepButton.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(182f, 0f), new Vector2(170f, 42f));

            view.SpeedLabel = AddPositionedText(root.transform, "SpeedLabel", "Tick: 0.10s", 16f, TextAlignmentOptions.Left, new Vector2(14f, -66f), new Vector2(330f, 22f));
            view.SpeedSlider = AddSlider(root.transform, "SpeedSlider");
            Anchor(view.SpeedSlider.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(14f, -96f), new Vector2(352f, 24f));

            const string path = Root + "/Prefabs/UI/SimulationControls_Prefab.prefab";
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
            return AssetDatabase.LoadAssetAtPath<SimulationControlsView>(path);
        }

        private static void AddUiToScene(
            MarketTableView tablePrefab,
            SimulationStatusView statusPrefab,
            SimulationControlsView controlsPrefab)
        {
            var scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            tablePrefab = AssetDatabase.LoadAssetAtPath<MarketTableView>($"{Root}/Prefabs/UI/MarketTable_Prefab.prefab");
            statusPrefab = AssetDatabase.LoadAssetAtPath<SimulationStatusView>($"{Root}/Prefabs/UI/SimulationStatus_Prefab.prefab");
            controlsPrefab = AssetDatabase.LoadAssetAtPath<SimulationControlsView>($"{Root}/Prefabs/UI/SimulationControls_Prefab.prefab");

            var sceneRefs = Object.FindAnyObjectByType<SceneRefs>();
            if (sceneRefs == null)
            {
                throw new MissingReferenceException("SceneRefs was not found in EconSim_0_1 scene.");
            }

            DestroyIfExists("MainCanvas");
            DestroyIfExists("EventSystem");

            var canvasObject = new GameObject("MainCanvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            var status = PrefabUtility.InstantiatePrefab(statusPrefab.gameObject, canvasObject.transform) as GameObject;
            status.name = "SimulationStatusPanel";
            Anchor(status.GetComponent<RectTransform>(), new Vector2(0f, 1f), new Vector2(18f, -18f), new Vector2(300f, 166f));

            var market = PrefabUtility.InstantiatePrefab(tablePrefab.gameObject, canvasObject.transform) as GameObject;
            market.name = "MarketPanel";
            Anchor(market.GetComponent<RectTransform>(), new Vector2(1f, 1f), new Vector2(-18f, -18f), new Vector2(700f, 170f));

            var controls = PrefabUtility.InstantiatePrefab(controlsPrefab.gameObject, canvasObject.transform) as GameObject;
            controls.name = "SimulationControlsPanel";
            Anchor(controls.GetComponent<RectTransform>(), new Vector2(0f, 0f), new Vector2(18f, 18f), new Vector2(380f, 136f));

            var eventSystem = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));

            sceneRefs.MainCanvas = canvas;
            sceneRefs.SimulationStatusView = status.GetComponent<SimulationStatusView>();
            sceneRefs.MarketTableView = market.GetComponent<MarketTableView>();
            sceneRefs.SimulationControlsView = controls.GetComponent<SimulationControlsView>();
            EditorUtility.SetDirty(sceneRefs);
            EditorUtility.SetDirty(eventSystem);
            EditorUtility.SetDirty(canvasObject);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, ScenePath);
        }

        private static GameObject CreatePanelRoot(string name, Vector2 size)
        {
            var root = CreateUiObject(name);
            SetSize(root, size.x, size.y);
            var image = root.AddComponent<Image>();
            image.color = new Color(0.05f, 0.06f, 0.07f, 0.82f);
            return root;
        }

        private static GameObject CreateUiObject(string name, Transform parent = null)
        {
            var gameObject = new GameObject(name, typeof(RectTransform));
            if (parent != null)
            {
                gameObject.transform.SetParent(parent, false);
            }

            return gameObject;
        }

        private static TextMeshProUGUI AddCell(Transform parent, string name, TextAlignmentOptions alignment)
        {
            var text = AddText(parent, name, string.Empty, 16f, alignment);
            SetLayoutSize(text.gameObject, 96f, 28f);
            return text;
        }

        private static TextMeshProUGUI AddHeaderCell(Transform parent, string name, string value, TextAlignmentOptions alignment, float x)
        {
            var text = AddPositionedText(parent, name, value, 15f, alignment, new Vector2(x, -2f), new Vector2(104f, 22f));
            text.fontStyle = FontStyles.Bold;
            return text;
        }

        private static TextMeshProUGUI AddText(Transform parent, string name, string value, float fontSize, TextAlignmentOptions alignment)
        {
            var gameObject = CreateUiObject(name, parent);
            var text = gameObject.AddComponent<TextMeshProUGUI>();
            var font = LoadDefaultFont();
            text.font = font;
            text.fontSharedMaterial = font.material;
            text.text = value;
            text.fontSize = fontSize;
            text.color = new Color(0.92f, 0.95f, 0.98f);
            text.alignment = alignment;
            text.enableWordWrapping = false;
            text.raycastTarget = false;
            text.overflowMode = TextOverflowModes.Overflow;
            SetLayoutSize(gameObject, 120f, fontSize + 8f);
            return text;
        }

        private static TextMeshProUGUI AddPositionedText(
            Transform parent,
            string name,
            string value,
            float fontSize,
            TextAlignmentOptions alignment,
            Vector2 anchoredPosition,
            Vector2 size)
        {
            var text = AddText(parent, name, value, fontSize, alignment);
            Object.DestroyImmediate(text.GetComponent<LayoutElement>());
            Anchor(text.rectTransform, new Vector2(0f, 1f), anchoredPosition, size);
            return text;
        }

        private static TMP_FontAsset LoadDefaultFont()
        {
            var font = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(DefaultFontPath);
            if (font == null)
            {
                throw new MissingReferenceException($"Default TMP font was not found at {DefaultFontPath}.");
            }

            return font;
        }

        private static void EnsureTmpSettings()
        {
            if (AssetDatabase.LoadAssetAtPath<TMP_Settings>(TmpSettingsPath) != null)
            {
                return;
            }

            var settings = ScriptableObject.CreateInstance<TMP_Settings>();
            settings.name = "TMP Settings";
            AssetDatabase.CreateAsset(settings, TmpSettingsPath);
            EditorUtility.SetDirty(settings);
        }

        private static Button AddButton(Transform parent, string name, string label, out TextMeshProUGUI labelText)
        {
            var gameObject = CreateUiObject(name, parent);
            var image = gameObject.AddComponent<Image>();
            image.color = new Color(0.18f, 0.22f, 0.27f, 0.95f);
            var button = gameObject.AddComponent<Button>();
            var colors = button.colors;
            colors.normalColor = new Color(0.18f, 0.22f, 0.27f, 0.95f);
            colors.highlightedColor = new Color(0.26f, 0.32f, 0.38f, 1f);
            colors.pressedColor = new Color(0.11f, 0.14f, 0.18f, 1f);
            colors.selectedColor = colors.highlightedColor;
            button.colors = colors;
            SetLayoutSize(gameObject, 150f, 42f);

            labelText = AddText(gameObject.transform, "Label", label, 18f, TextAlignmentOptions.Center);
            Object.DestroyImmediate(labelText.GetComponent<LayoutElement>());
            Stretch(labelText.rectTransform);
            return button;
        }

        private static Slider AddSlider(Transform parent, string name)
        {
            var root = CreateUiObject(name, parent);
            SetLayoutSize(root, 330f, 24f);
            var slider = root.AddComponent<Slider>();
            slider.minValue = 0.02f;
            slider.maxValue = 0.5f;
            slider.value = 0.1f;

            var background = CreateUiObject("Background", root.transform);
            var backgroundImage = background.AddComponent<Image>();
            backgroundImage.color = new Color(0.16f, 0.18f, 0.21f, 1f);
            Stretch(background.GetComponent<RectTransform>());

            var fillArea = CreateUiObject("Fill Area", root.transform);
            Stretch(fillArea.GetComponent<RectTransform>(), new RectOffset(8, 8, 8, 8));
            var fill = CreateUiObject("Fill", fillArea.transform);
            var fillImage = fill.AddComponent<Image>();
            fillImage.color = new Color(0.42f, 0.67f, 0.95f, 1f);
            Stretch(fill.GetComponent<RectTransform>());

            var handleArea = CreateUiObject("Handle Slide Area", root.transform);
            Stretch(handleArea.GetComponent<RectTransform>(), new RectOffset(8, 8, 0, 0));
            var handle = CreateUiObject("Handle", handleArea.transform);
            var handleImage = handle.AddComponent<Image>();
            handleImage.color = new Color(0.9f, 0.95f, 1f, 1f);
            SetSize(handle, 18f, 24f);

            slider.fillRect = fill.GetComponent<RectTransform>();
            slider.handleRect = handle.GetComponent<RectTransform>();
            slider.targetGraphic = handleImage;
            slider.direction = Slider.Direction.LeftToRight;
            return slider;
        }

        private static void Anchor(RectTransform rectTransform, Vector2 anchor, Vector2 anchoredPosition, Vector2 size)
        {
            rectTransform.anchorMin = anchor;
            rectTransform.anchorMax = anchor;
            rectTransform.pivot = anchor;
            rectTransform.anchoredPosition = anchoredPosition;
            rectTransform.sizeDelta = size;
        }

        private static void Stretch(RectTransform rectTransform)
        {
            Stretch(rectTransform, new RectOffset());
        }

        private static void Stretch(RectTransform rectTransform, RectOffset padding)
        {
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = new Vector2(padding.left, padding.bottom);
            rectTransform.offsetMax = new Vector2(-padding.right, -padding.top);
        }

        private static void SetSize(GameObject gameObject, float width, float height)
        {
            var rectTransform = gameObject.GetComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(width, height);
        }

        private static void SetLayoutSize(GameObject gameObject, float width, float height)
        {
            SetSize(gameObject, width, height);
            var layout = gameObject.AddComponent<LayoutElement>();
            layout.preferredWidth = width;
            layout.preferredHeight = height;
            layout.minHeight = height;
        }

        private static void DestroyIfExists(string objectName)
        {
            var existing = GameObject.Find(objectName);
            if (existing != null)
            {
                Object.DestroyImmediate(existing);
            }
        }
    }
}
