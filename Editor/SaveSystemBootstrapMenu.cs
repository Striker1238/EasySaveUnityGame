using UnityEditor;
using UnityEngine;

namespace EasySaveUnityGameSystem.Editor
{
    /// <summary>
    /// Adds "SaveSystem/Save System Bootstrap" to the Hierarchy right-click (Create) menu.
    /// </summary>
    public static class SaveSystemBootstrapMenu
    {
        private const string MenuPath = "GameObject/SaveSystem/Save System Bootstrap";

        [MenuItem(MenuPath, false, 10)]
        private static void CreateBootstrap(MenuCommand command)
        {
            var go = new GameObject("SaveSystemBootstrap");
            GameObjectUtility.SetParentAndAlign(go, command.context as GameObject);

            var bootstrap = go.AddComponent<SaveSystemBootstrap>();
            AssignSettings(bootstrap);

            Undo.RegisterCreatedObjectUndo(go, "Create Save System Bootstrap");
            Selection.activeGameObject = go;
        }

        [MenuItem(MenuPath, true)]
        private static bool ValidateCreateBootstrap()
        {
            return Object.FindFirstObjectByType<SaveSystemBootstrap>() == null;
        }

        /// <summary>
        /// Assigns the only SaveSystemSettings asset in the project, if exactly one exists.
        /// </summary>
        private static void AssignSettings(SaveSystemBootstrap bootstrap)
        {
            var guids = AssetDatabase.FindAssets($"t:{nameof(SaveSystemSettings)}");
            if (guids.Length != 1)
            {
                Debug.LogWarning(
                    guids.Length == 0
                        ? "[SaveSystemBootstrap]: no SaveSystemSettings asset found, assign it manually."
                        : "[SaveSystemBootstrap]: several SaveSystemSettings assets found, assign one manually.",
                    bootstrap);
                return;
            }

            var path = AssetDatabase.GUIDToAssetPath(guids[0]);
            var settings = AssetDatabase.LoadAssetAtPath<SaveSystemSettings>(path);

            var serialized = new SerializedObject(bootstrap);
            serialized.FindProperty("settings").objectReferenceValue = settings;
            serialized.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
