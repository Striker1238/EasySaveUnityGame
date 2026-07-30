using UnityEditor;
using UnityEngine;

namespace EasySaveUnityGameSystem.Editor
{
    public static class ESUGSystemBootstrapMenu
    {
        private const string MenuPath = "GameObject/ESUGSystem/ESUGSystem Bootstrap";

        [MenuItem(MenuPath, false, 10)]
        private static void CreateBootstrap(MenuCommand command)
        {
            var go = new GameObject("ESUGSystemBootstrap");
            GameObjectUtility.SetParentAndAlign(go, command.context as GameObject);

            var bootstrap = go.AddComponent<ESUGSystemBootstrap>();
            AssignSettings(bootstrap);

            Undo.RegisterCreatedObjectUndo(go, "Create ESUGSystem Bootstrap");
            Selection.activeGameObject = go;
        }

        [MenuItem(MenuPath, true)]
        private static bool ValidateCreateBootstrap()
        {
            return Object.FindFirstObjectByType<ESUGSystemBootstrap>() == null;
        }

        private static void AssignSettings(ESUGSystemBootstrap bootstrap)
        {
            var guids = AssetDatabase.FindAssets($"t:{nameof(ESUGSystemSettings)}");
            if (guids.Length != 1)
            {
                Debug.LogWarning(
                    guids.Length == 0
                        ? "[ESUGSystemBootstrap]: no ESUGSettings asset found, assign it manually."
                        : "[ESUGSystemBootstrap]: several ESUGSettings assets found, assign one manually.",
                    bootstrap);
                return;
            }

            var path = AssetDatabase.GUIDToAssetPath(guids[0]);
            var settings = AssetDatabase.LoadAssetAtPath<ESUGSystemSettings>(path);

            var serialized = new SerializedObject(bootstrap);
            serialized.FindProperty("settings").objectReferenceValue = settings;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
