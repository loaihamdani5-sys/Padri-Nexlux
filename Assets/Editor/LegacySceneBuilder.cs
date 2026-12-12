#if UNITY_EDITOR
using LegacyRP.Core;
using LegacyRP.Player;
using LegacyRP.UI;
using LegacyRP.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace LegacyRP.EditorTools {
    public static class LegacySceneBuilder {
        [MenuItem("LEGACY RP/Build Prototype Scene")]
        public static void BuildPrototypeScene() {
            EnsureFolder("Assets", "Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
            scene.name = "LEGACY_Prototype";

            var bootstrap = new GameObject("GameBootstrap");
            bootstrap.AddComponent<GameBootstrap>();

            var sun = Object.FindObjectOfType<Light>();
            if (sun) {
                sun.name = "LEGACY Sun";
                sun.transform.rotation = Quaternion.Euler(42f, -30f, 0f);
                var clock = new GameObject("WorldClock").AddComponent<DayNightCycle>();
                var so = new SerializedObject(clock);
                so.FindProperty("sun").objectReferenceValue = sun;
                so.ApplyModifiedPropertiesWithoutUndo();
            }

            var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "TEMPORARY Greybox Ground - replace with approved FiveM-derived map";
            ground.transform.localScale = new Vector3(80f, 1f, 80f);
            ground.GetComponent<Renderer>().sharedMaterial = MakeMaterial(new Color(0.16f, 0.19f, 0.17f));

            var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            player.name = "TEMPORARY Player Placeholder";
            player.transform.position = new Vector3(0f, 1.1f, 0f);
            var capsuleCollider = player.GetComponent<CapsuleCollider>();
            Object.DestroyImmediate(capsuleCollider);
            var characterController = player.AddComponent<CharacterController>();
            characterController.height = 1.8f;
            characterController.radius = 0.35f;
            characterController.center = new Vector3(0f, 0.9f, 0f);
            var controller = player.AddComponent<ThirdPersonController>();

            var cameraObject = Camera.main ? Camera.main.gameObject : new GameObject("Main Camera");
            cameraObject.name = "Main Camera";
            var camera = cameraObject.GetComponent<Camera>();
            if (!camera) camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            cameraObject.transform.position = new Vector3(0f, 3f, -6f);
            var orbit = cameraObject.GetComponent<ThirdPersonCamera>();
            if (!orbit) orbit = cameraObject.AddComponent<ThirdPersonCamera>();
            orbit.SetTarget(player.transform);
            controller.SetCamera(cameraObject.transform);

            var canvasObject = new GameObject("Mobile HUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.matchWidthOrHeight = 0.5f;

            if (!Object.FindObjectOfType<EventSystem>())
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var joystick = CreatePanel(canvas.transform, "Movement Joystick", new Vector2(0f, 0f),
                new Vector2(0f, 0f), new Vector2(0.06f, 0.08f), new Vector2(0.28f, 0.38f),
                new Color(0.02f, 0.02f, 0.02f, 0.42f));
            var handle = CreatePanel(joystick.transform, "Handle", new Vector2(0.5f, 0.5f),
                new Vector2(0.5f, 0.5f), new Vector2(0.25f, 0.25f), new Vector2(0.75f, 0.75f),
                new Color(0.8f, 0.08f, 0.08f, 0.85f));
            var joy = joystick.AddComponent<MobileJoystick>();
            var joySO = new SerializedObject(joy);
            joySO.FindProperty("background").objectReferenceValue = joystick.GetComponent<RectTransform>();
            joySO.FindProperty("handle").objectReferenceValue = handle.GetComponent<RectTransform>();
            joySO.ApplyModifiedPropertiesWithoutUndo();

            var sprint = CreatePanel(canvas.transform, "SPRINT", new Vector2(1f, 0f),
                new Vector2(1f, 0f), new Vector2(-0.18f, 0.10f), new Vector2(-0.04f, 0.26f),
                new Color(0.55f, 0.04f, 0.04f, 0.82f));
            var sprintText = new GameObject("Label", typeof(RectTransform), typeof(Text));
            sprintText.transform.SetParent(sprint.transform, false);
            var label = sprintText.GetComponent<Text>();
            label.text = "SPRINT";
            label.alignment = TextAnchor.MiddleCenter;
            label.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.fontSize = 26;
            label.color = Color.white;
            var labelRect = sprintText.GetComponent<RectTransform>();
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = Vector2.zero;
            labelRect.offsetMax = Vector2.zero;

            var bridge = canvasObject.AddComponent<MobilePlayerInputBridge>();
            var bridgeSO = new SerializedObject(bridge);
            bridgeSO.FindProperty("movementJoystick").objectReferenceValue = joy;
            bridgeSO.FindProperty("player").objectReferenceValue = controller;
            bridgeSO.ApplyModifiedPropertiesWithoutUndo();
            sprint.AddComponent<MobileHoldButton>().SetBridge(bridge);

            EditorSceneManager.MarkSceneDirty(scene);
            EditorSceneManager.SaveScene(scene, "Assets/Scenes/LEGACY_Prototype.unity");
            AssetDatabase.SaveAssets();
            Selection.activeGameObject = player;
            Debug.Log("LEGACY prototype scene created. This is a temporary greybox only; import the approved, licensed source map and art before production.");
        }

        private static void EnsureFolder(string parent, string folder) {
            string path = parent + "/" + folder;
            if (!AssetDatabase.IsValidFolder(path)) AssetDatabase.CreateFolder(parent, folder);
        }

        private static GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
            Vector2 offsetMin, Vector2 offsetMax, Color color) {
            var go = new GameObject(name, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin * new Vector2(1920f, 1080f);
            rect.offsetMax = offsetMax * new Vector2(1920f, 1080f);
            go.GetComponent<Image>().color = color;
            return go;
        }

        private static Material MakeMaterial(Color color) {
            var shader = Shader.Find("Universal Render Pipeline/Lit");
            if (!shader) shader = Shader.Find("Standard");
            var material = new Material(shader) { color = color };
            return material;
        }
    }
}
#endif