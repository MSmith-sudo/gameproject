using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace AstralPuzzles.Editor {

[InitializeOnLoad]
public static class ArcadeBuilder {

    static ArcadeBuilder() {
        EditorApplication.delayCall += AutoInject;
    }

    static void AutoInject() {
        // Don't touch anything while playing
        if(EditorApplication.isPlaying || EditorApplication.isPlayingOrWillChangePlaymode) return;

        if(Object.FindAnyObjectByType<PuzzleArcade>() != null) return;

        var allObjects = Object.FindObjectsByType<GameObject>();
        if(allObjects.Length == 0) return;

        InjectArcade();
    }

    static void InjectArcade() {

        var go = new GameObject("Astral Puzzle Arcade");
        go.AddComponent<PuzzleArcade>();

        var cam = Object.FindAnyObjectByType<Camera>();
        if(cam != null) {
            cam.clearFlags      = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.035f, 0.045f, 0.085f, 1f);
            cam.orthographic    = false;
            cam.transform.position = new Vector3(0f, 0f, -10f);
        }

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("[AstralPuzzles] PuzzleArcade added to scene automatically. Press Play ▶ to start.");
    }

    [MenuItem("Tools/Astral Puzzles/Setup Arcade Scene", false, 1)]
    public static void Create() {
        if(Object.FindAnyObjectByType<PuzzleArcade>() != null) {
            Debug.Log("[AstralPuzzles] PuzzleArcade already in scene.");
            return;
        }
        InjectArcade();
    }

    [MenuItem("Tools/Astral Puzzles/Play Now", false, 2)]
    public static void PlayNow() {
        if(Object.FindAnyObjectByType<PuzzleArcade>() == null) {
            InjectArcade();
        }
        EditorApplication.isPlaying = true;
    }

    [MenuItem("Tools/Astral Puzzles/Play Now", true)]
    static bool PlayNowValidate() => !EditorApplication.isPlaying;
}

}
