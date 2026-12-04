using System.Collections.Generic;
using System.IO;
using AstralPuzzles;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BuriedShardsRetro.Editor
{
    public static class RetroMenuInstaller
    {
        [MenuItem("Tools/Buried Shards/Create Retro Menu and Puzzle Arcade")]
        public static void Create()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
            string folder = AssetDatabase.GenerateUniqueAssetPath("Assets/BuriedShardsRetro/Generated");
            AssetDatabase.CreateFolder("Assets/BuriedShardsRetro", Path.GetFileName(folder));
            string suffix = Path.GetFileName(folder).Replace(" ", "").Replace("Generated", "");
            string titleName = "BuriedShardsRetroTitle" + suffix;
            string puzzleName = "BuriedShardsPuzzleArcade" + suffix;
            string questName = "BuriedShardsVerticalRuins" + suffix;
            string titlePath = folder + "/" + titleName + ".unity";
            string puzzlePath = folder + "/" + puzzleName + ".unity";
            string questPath = folder + "/" + questName + ".unity";

            var puzzleScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AddCamera();
            var arcade = new GameObject("Astral Gardens Puzzle Arcade");
            arcade.AddComponent<PuzzleArcade>();
            arcade.AddComponent<PuzzleTitleReturn>().titleScene = titleName;
            EditorSceneManager.SaveScene(puzzleScene, puzzlePath);

            var questScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var level = new GameObject("Canopy Ascent").AddComponent<BuriedShardsPlatformer.VerticalRuinsStage>();
            level.titleScene = titleName; level.puzzleScene = puzzleName;
            EditorSceneManager.SaveScene(questScene, questPath);

            var titleScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            AddCamera();
            var title = new GameObject("Retro Title Menu").AddComponent<RetroTitleScreen>();
            title.questScene = questName; title.puzzleScene = puzzleName;
            EditorSceneManager.SaveScene(titleScene, titlePath);

            var build = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            build.Add(new EditorBuildSettingsScene(titlePath, true));
            build.Add(new EditorBuildSettingsScene(puzzlePath, true));
            build.Add(new EditorBuildSettingsScene(questPath, true));
            EditorBuildSettings.scenes = build.ToArray();
            AssetDatabase.SaveAssets(); Selection.activeGameObject = title.gameObject;
            Debug.Log("Retro menu and real puzzle arcade created in " + folder +
                ". Press Play. Put " + titleName + " first in the active Build Profile scene list for a title-first build.");
        }

        private static void AddCamera()
        {
            // The persistent music service supplies a listener if no other one exists.
            var camera = new GameObject("Display Camera").AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = GardenPixels.Ink; camera.cullingMask = 0;
            camera.transform.position = new Vector3(0, 0, -10);
        }
    }
}
