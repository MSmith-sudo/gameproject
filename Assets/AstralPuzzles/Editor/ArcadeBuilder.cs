using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace AstralPuzzles.Editor {
// Explicit command only: importing scripts never injects objects into a scene.
public static class ArcadeBuilder {
    [MenuItem("Tools/Astral Puzzles/Create Standalone Arcade")]
    public static void Create() {
        if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        new GameObject("Astral Puzzle Arcade").AddComponent<PuzzleArcade>();
        EditorSceneManager.MarkSceneDirty(scene);
        Debug.Log("Standalone arcade created. Save the scene to keep it. Use the Buried Shards installer for title/music integration.");
    }
}}
