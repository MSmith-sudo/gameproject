using AstralPuzzles;
using BuriedShardsAdventure;
using UnityEngine;

namespace BuriedShardsRetro
{
    // Adds a return route without changing any of the supplied puzzle rules.
    public class PuzzleTitleReturn : MonoBehaviour
    {
        public string titleScene = "BuriedShardsRetroTitle";
        private string error = "";
        private void Awake()
        {
            RetroSceneFlow.Get().PlayMusic(ShardChallenge.Active ? "LivingRuins/JungleMusic" : "BuriedShardsRetro/MenuMusic");
            var arcade = GetComponent<PuzzleArcade>();
            if (arcade != null) arcade.IsInputBlocked = () => RetroSceneFlow.Get().IsBusy;
        }
        private void OnGUI()
        {
            var flow = RetroSceneFlow.Get();
            GUI.depth = -500;
            Matrix4x4 saved = GUI.matrix;
            GUI.matrix = PuzzleCanvas.Matrix(Screen.width, Screen.height);
            if (RetroPixels.Button(new Rect(750, 0, 182, 18), ShardChallenge.Active ? "RETURN TO LEVEL" : "TITLE SCREEN", !flow.IsBusy, false, 1))
            { if (ShardChallenge.Active) ShardChallenge.ReturnToLevel(); else flow.Go(titleScene, out error); }
            if (!string.IsNullOrEmpty(error)) RetroPixels.Text(new Rect(20, 704, 910, 12), error, 1, RetroPixels.Cream, true);
            GUI.matrix = saved;
        }
    }
}
