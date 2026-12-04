using AstralPuzzles;
using UnityEngine;

namespace BuriedShardsRetro
{
    public class RetroQuestPreview : MonoBehaviour
    {
        public string titleScene;
        private string error = "";
        private void Awake() { RetroDisplay.EnsureCamera(); }
        private void OnGUI()
        {
            Matrix4x4 saved = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
            GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 960 * scale) / 2,
                (Screen.height - 540 * scale) / 2, 0), Quaternion.identity, new Vector3(scale, scale, 1));
            RetroPixels.Fill(new Rect(0, 0, 960, 540), RetroPixels.Deep);
            RetroPixels.Panel(new Rect(140, 100, 680, 340));
            RetroPixels.Text(new Rect(180, 140, 600, 30), "QUEST DESTINATION PREVIEW", 3, RetroPixels.Gold, true);
            RetroPixels.Text(new Rect(190, 212, 580, 100), "ASSIGN YOUR PLATFORMER LEVEL IN THE RETRO TITLE INSPECTOR. PUZZLE MODE ALREADY OPENS THE INCLUDED FIVE-PUZZLE ARCADE.", 2, RetroPixels.Cream, true);
            var flow = RetroSceneFlow.Get();
            if (RetroPixels.Button(new Rect(300, 355, 360, 48), "RETURN TO TITLE", !flow.IsBusy)) flow.Go(titleScene, out error);
            RetroPixels.Text(new Rect(180, 415, 600, 20), error, 1, RetroPixels.Cream, true);
            GUI.matrix = saved;
        }
    }
}
