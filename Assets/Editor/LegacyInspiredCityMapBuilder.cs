#if UNITY_EDITOR
using LegacyRP.World;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace LegacyRP.EditorTools
{
    public static class LegacyInspiredCityMapBuilder
    {
        [MenuItem("LEGACY RP/World/Build RP City Map Blockout")]
        public static void Build()
        {
            GameObject existing = GameObject.Find("LEGACY RP City Map");
            if (existing != null)
            {
                if (!EditorUtility.DisplayDialog("LEGACY RP City Map",
                    "A generated city root already exists. Replace it?", "Replace", "Cancel"))
                    return;
                Object.DestroyImmediate(existing);
            }

            var root = new GameObject("LEGACY RP City Map");
            var map = root.AddComponent<LegacyCityMapBlockout>();

            Material ground = CreateMaterial("LEGACY Ground Grey", new Color(0.28f, 0.31f, 0.29f));
            Material road = CreateMaterial("LEGACY Asphalt", new Color(0.10f, 0.11f, 0.12f));
            Material buildings = CreateMaterial("LEGACY Buildings Greybox", new Color(0.42f, 0.44f, 0.47f));
            Material landmarks = CreateMaterial("LEGACY Landmark Greybox", new Color(0.55f, 0.25f, 0.22f));

            var so = new SerializedObject(map);
            so.FindProperty("groundMaterial").objectReferenceValue = ground;
            so.FindProperty("roadMaterial").objectReferenceValue = road;
            so.FindProperty("buildingMaterial").objectReferenceValue = buildings;
            so.FindProperty("landmarkMaterial").objectReferenceValue = landmarks;
            so.FindProperty("generateOnStart").boolValue = false;
            so.ApplyModifiedPropertiesWithoutUndo();

            map.Generate();
            Selection.activeGameObject = root;
            EditorSceneManager.MarkSceneDirty(root.scene);
            Debug.Log("Original LEGACY RP city blockout generated. Replace greybox buildings with licensed art assets before production.");
        }

        private static Material CreateMaterial(string name, Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (shader == null) shader = Shader.Find("Standard");
            var material = new Material(shader) { name = name, color = color };
            return material;
        }
    }
}
#endif