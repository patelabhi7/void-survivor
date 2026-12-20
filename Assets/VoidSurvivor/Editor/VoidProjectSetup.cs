using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace VoidSurvivor
{
    // Runs once per editor session. No manual script attachment is required.
    public static class VoidProjectSetup
    {
        public const string ScenePath = "Assets/VoidSurvivor/Scenes/VoidSurvivor.unity";
        [InitializeOnLoadMethod]
        static void OnLoad() { EditorApplication.delayCall += OpenOnFirstImport; }
        static void OpenOnFirstImport()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode || SessionState.GetBool("VoidFinalOpened", false)) return;
            SessionState.SetBool("VoidFinalOpened", true);
            if (!System.IO.File.Exists(ScenePath)) Create();
            else
            {
                Configure();
                if (!SceneManager.GetActiveScene().isDirty && SceneManager.GetActiveScene().path != ScenePath)
                    OpenExistingOrRepair();
            }
        }
        static void Configure()
        {
            PlayerSettings.companyName = "Abhiz Gamez";
            PlayerSettings.productName = "VOID SURVIVOR";
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        }
        [MenuItem("Void Survivor/Open Game")]
        public static void Open()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            if (!System.IO.File.Exists(ScenePath)) Create();
            else { Configure(); OpenExistingOrRepair(); }
        }
        static void OpenExistingOrRepair()
        {
            try { EditorSceneManager.OpenScene(ScenePath); }
            catch (System.Exception e)
            {
                Debug.LogWarning("Included scene could not open; regenerating it: " + e.Message);
                Create();
            }
        }
        [MenuItem("Void Survivor/Repair Game Scene")]
        public static void Repair()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            Create();
        }
        static void Create()
        {
            if (!AssetDatabase.IsValidFolder("Assets/VoidSurvivor/Scenes"))
                AssetDatabase.CreateFolder("Assets/VoidSurvivor", "Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            new GameObject("VOID SURVIVOR — Game Controller").AddComponent<VoidGame>();
            EditorSceneManager.SaveScene(scene, ScenePath);
            Configure();
            AssetDatabase.SaveAssets();
            Debug.Log("VOID SURVIVOR is ready. Press Play.");
        }
    }
}
