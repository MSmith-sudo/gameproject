using System;
using BuriedShardsAdventure;
using AstralPuzzles;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BuriedShardsRetro
{
    public class RetroTitleScreen : MonoBehaviour
    {
        [Header("Puzzle scene is wired to the included arcade by the installer")]
        public string questScene = "BuriedShardsVerticalRuins";
        public string puzzleScene = "BuriedShardsPuzzleArcade";
        private enum Page { Main, Settings, Controls, Credits, Exit, Character }
        private Page page;
        private int selection;
        private bool activate, mouseMoved;
        private Vector2 previousMouse;
        private Texture2D backdrop;
        private RetroSceneFlow flow;
        private string message = "";
        private static readonly Rect[] MainButtons = {
            new Rect(42, 227, 300, 60), new Rect(618, 227, 300, 60),
            new Rect(42, 332, 300, 60), new Rect(618, 332, 300, 60),
            new Rect(369, 418, 222, 46), new Rect(744, 509, 188, 22)
        };

        private void Awake()
        {
            RetroDisplay.EnsureCamera();
            flow = RetroSceneFlow.Get(); flow.HomeScene = SceneManager.GetActiveScene().name;
            flow.PlayMusic("BuriedShardsRetro/MenuMusic");
            backdrop = Resources.Load<Texture2D>("BuriedShardsRetro/TempleBackground");
            if (backdrop != null) backdrop.filterMode = FilterMode.Point;
        }

        private void Open(Page next) { page = next; selection = next == Page.Character ? Mathf.Clamp(PlayerPrefs.GetInt("BuriedShards.Hero", 0), 0, 1) : 0; message = ""; }
        private void Load(string scene, bool keepMusic)
        {
            flow.Go(scene, out message, keepMusic);
        }

        private void OnGUI()
        {
            GUI.depth = 0;
            Matrix4x4 saved = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
            GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 960 * scale) / 2,
                (Screen.height - 540 * scale) / 2, 0), Quaternion.identity, new Vector3(scale, scale, 1));
            try
            {
                mouseMoved = (Event.current.mousePosition - previousMouse).sqrMagnitude > 0.1f;
                previousMouse = Event.current.mousePosition;
                activate = false;
                HandleKeyboard();
                DrawWorld();
                if (page == Page.Main) DrawMenu(); else DrawPanel();
                // Very light scanlines finish the CRT-era look without hiding the art.
                for (int y = 0; y < 540; y += 4)
                    RetroPixels.Fill(new Rect(0, y, 960, 1), new Color(0, 0, 0, 0.045f));
            }
            finally { GUI.matrix = saved; }
        }

        private int ChoiceCount => page == Page.Main ? 6 : page == Page.Settings ? 5 : page == Page.Exit ? 2 : page == Page.Character ? 3 : 1;
        private void HandleKeyboard()
        {
            if (flow.IsBusy || Event.current.type != EventType.KeyDown) return;
            var evt = Event.current;
            if (evt.keyCode == KeyCode.Escape) { Open(page == Page.Main ? Page.Exit : Page.Main); evt.Use(); }
            else if (evt.keyCode == KeyCode.DownArrow || evt.keyCode == KeyCode.RightArrow || evt.keyCode == KeyCode.Tab)
            {
                int direction = evt.shift ? -1 : 1;
                selection = (selection + direction + ChoiceCount) % ChoiceCount; evt.Use();
            }
            else if (evt.keyCode == KeyCode.UpArrow || evt.keyCode == KeyCode.LeftArrow)
            { selection = (selection - 1 + ChoiceCount) % ChoiceCount; evt.Use(); }
            else if (evt.keyCode == KeyCode.Return || evt.keyCode == KeyCode.KeypadEnter || evt.keyCode == KeyCode.Space)
            { activate = true; evt.Use(); }
        }

        private void DrawWorld()
        {
            RetroPixels.Fill(new Rect(0, 0, 960, 540), RetroPixels.Ink);
            if (backdrop != null) GUI.DrawTexture(new Rect(0, 0, 960, 540), backdrop, ScaleMode.ScaleAndCrop);
            // Gentle, pixel-sized floating starlight; no side panel covering the ruins.
            for (int i = 0; i < 14; i++)
            {
                float x = 20 + (i * 173) % 920;
                float y = 180 + (i * 79) % 320 + Mathf.Round(Mathf.Sin(Time.unscaledTime * 0.6f + i) * 6);
                RetroPixels.Fill(new Rect(x, y, 2, 2), new Color(1, 0.85f, 0.45f, 0.65f));
            }
        }

        private void DrawMenu()
        {
            RetroPixels.Panel(new Rect(119, 25, 722, 128));
            RetroPixels.Text(new Rect(140, 44, 680, 12), "A FORGOTTEN KINGDOM AWAITS", 1, RetroPixels.Sky, true);
            RetroPixels.Text(new Rect(137, 73, 690, 42), "THE BURIED SHARDS", 6, RetroPixels.Ink, true);
            RetroPixels.Text(new Rect(134, 70, 690, 42), "THE BURIED SHARDS", 6, RetroPixels.Cream, true);
            RetroPixels.Text(new Rect(180, 127, 600, 12), "UNCOVER THE PAST. RECLAIM THE LIGHT.", 1, RetroPixels.Gold, true);
            RetroPixels.Sprite("crystal", new Vector2(89, 89), 4);
            RetroPixels.Sprite("crystal", new Vector2(871, 89), 4);
            Choice(MainButtons[0], "START YOUR QUEST", 0, () => Open(Page.Character), 2);
            Choice(MainButtons[1], "PUZZLE MODE", 1, () => Load(puzzleScene, true), 2);
            Choice(MainButtons[2], "SETTINGS", 2, () => Open(Page.Settings), 2);
            Choice(MainButtons[3], "CONTROLS", 3, () => Open(Page.Controls), 2);
            Choice(MainButtons[4], "EXIT", 4, () => Open(Page.Exit), 2);
            RetroPixels.Fill(new Rect(272, 478, 416, 24), new Color(0.035f, 0.12f, 0.12f, 0.85f));
            if (Mathf.FloorToInt(Time.unscaledTime * 1.5f) % 2 == 0)
                RetroPixels.Text(new Rect(200, 487, 560, 12), "PRESS ENTER TO SELECT", 1, RetroPixels.Cream, true);
            RetroPixels.Fill(new Rect(0, 505, 960, 35), new Color(0.035f, 0.12f, 0.12f, 0.9f));
            RetroPixels.Text(new Rect(28, 515, 640, 12), string.IsNullOrEmpty(message)
                ? "ARROWS / TAB: CHOOSE   ENTER: SELECT   ESC: BACK" : message, 1, RetroPixels.Cream);
            Choice(MainButtons[5], "MUSIC / CREDITS", 5, () => Open(Page.Credits), 1);
        }

        private void Choice(Rect rect, string text, int index, Action action, int size = 2)
        {
            if (!flow.IsBusy && mouseMoved && rect.Contains(Event.current.mousePosition)) selection = index;
            bool clicked = RetroPixels.Button(rect, text, !flow.IsBusy, selection == index, size);
            if (selection == index && rect.height > 30)
            {
                RetroPixels.Text(new Rect(rect.x + 11, rect.y + (rect.height - 7) / 2, 12, 12), "+", 1, RetroPixels.Cream);
                RetroPixels.Text(new Rect(rect.xMax - 18, rect.y + (rect.height - 7) / 2, 12, 12), "+", 1, RetroPixels.Cream);
            }
            if (flow.IsBusy) return;
            if (clicked || (activate && selection == index)) { activate = false; action(); }
        }

        private void StartHero(Hero hero)
        {
            AdventureSession.StartNew(hero); PlayerPrefs.SetInt("BuriedShards.Hero", (int)hero); PlayerPrefs.Save(); Load(questScene, true);
        }
        private static void DrawPortrait(string resource, Rect rect)
        {
            var texture = Resources.Load<Texture2D>(resource);
            if (texture != null) GUI.DrawTextureWithTexCoords(rect, texture, new Rect(0, 0.75f, 0.25f, 0.25f));
        }
        private void DrawPanel()
        {
            RetroPixels.Fill(new Rect(0, 0, 960, 540), new Color(0, 0, 0, 0.65f));
            RetroPixels.Panel(new Rect(140, 38, 680, 460));
            string title = page == Page.Settings ? "OPTIONS" : page == Page.Controls ? "HOW TO PLAY" : page == Page.Credits ? "SOUND AND VISION" : page == Page.Character ? "CHOOSE YOUR EXPLORER" : "LEAVE THE RUINS?";
            RetroPixels.Text(new Rect(165, 67, 630, 30), title, 3, RetroPixels.Gold, true);
            if (page == Page.Character)
            {
                RetroPixels.Text(new Rect(180, 120, 600, 30), "SAME MOVES. YOUR ADVENTURE.", 1, RetroPixels.Cream, true);
                DrawPortrait("VerticalRuins/Adventurer", new Rect(275, 165, 140, 140));
                DrawPortrait("LivingRuins/Riley", new Rect(545, 165, 140, 140));
                Choice(new Rect(225, 330, 240, 48), "OLI", 0, () => StartHero(Hero.Oli));
                Choice(new Rect(495, 330, 240, 48), "RILEY", 1, () => StartHero(Hero.Riley));
                Choice(new Rect(330, 433, 300, 42), "BACK", 2, () => Open(Page.Main));
            }
            else if (page == Page.Settings)
            {
                RetroPixels.Text(new Rect(190, 124, 580, 20), "MUSIC VOLUME: " + Mathf.RoundToInt(flow.Volume * 100), 2, RetroPixels.Cream, true);
                RetroPixels.Fill(new Rect(280, 159, 400, 16), RetroPixels.Ink);
                RetroPixels.Fill(new Rect(284, 163, 392 * flow.Volume, 8), RetroPixels.Gold);
                Choice(new Rect(218, 193, 250, 48), "VOLUME -", 0, () => flow.SetVolume(flow.Volume - 0.1f));
                Choice(new Rect(492, 193, 250, 48), "VOLUME +", 1, () => flow.SetVolume(flow.Volume + 0.1f));
                Choice(new Rect(280, 261, 400, 48), flow.Muted ? "MUSIC: MUTED" : "MUSIC: ON", 2, () => flow.SetMuted(!flow.Muted));
                Choice(new Rect(280, 329, 400, 48), "TOGGLE FULLSCREEN", 3, () =>
                {
                    if (!Application.isEditor && Application.platform != RuntimePlatform.WebGLPlayer) Screen.fullScreen = !Screen.fullScreen;
                    else message = "FULLSCREEN IS AVAILABLE IN DESKTOP BUILDS.";
                });
                RetroPixels.Text(new Rect(180, 394, 600, 18), message, 1, RetroPixels.Sky, true);
                Choice(new Rect(330, 433, 300, 42), "BACK", 4, () => { PlayerPrefs.Save(); Open(Page.Main); });
            }
            else if (page == Page.Controls)
            {
                string[] lines = { "MOVE: A / D OR LEFT / RIGHT", "LOOK UP: W / UP    CROUCH: S / DOWN", "RUN: HOLD SHIFT    JUMP: SPACE", "HIGH JUMP: CROUCH 0.8S THEN SPACE", "SLIDE: RUN THEN CROUCH    ROLL: E", "PUZZLES: CLICK BUTTONS / TILES", "F: UNEARTH SHARDS    R: RETRY" };
                for (int i = 0; i < lines.Length; i++) RetroPixels.Text(new Rect(175, 128 + i * 36, 610, 22), lines[i], 2, RetroPixels.Cream, true);
                Choice(new Rect(330, 433, 300, 42), "BACK", 0, () => Open(Page.Main));
            }
            else if (page == Page.Credits)
            {
                string[] lines = { "MENU AND PUZZLE MUSIC", "GAME LEVEL PIXEL QUEST LOOP", "ALEX MORGAN / PIXABAY", "", "THIRTEEN PUZZLES / ASTRAL GARDENS", "SUPPLIED BY THE PROJECT TEAM", "PIXEL FONT AND SPRITES: PUZZLE KIT", "BACKGROUND: ADAPTED MENU ART", "LEVEL: MONDAMUSIC / PIXABAY" };
                for (int i = 0; i < lines.Length; i++) RetroPixels.Text(new Rect(180, 130 + i * 32, 600, 20), lines[i], i == 1 ? 2 : 1, RetroPixels.Cream, true);
                Choice(new Rect(330, 433, 300, 42), "BACK", 0, () => Open(Page.Main));
            }
            else
            {
                RetroPixels.Text(new Rect(200, 163, 560, 70), Application.platform == RuntimePlatform.WebGLPlayer
                    ? "CLOSE THE BROWSER TAB TO LEAVE." : "YOUR MENU SETTINGS ARE SAVED. READY TO LEAVE?", 2, RetroPixels.Cream, true);
                Choice(new Rect(280, 287, 400, 48), "KEEP PLAYING", 0, () => Open(Page.Main));
                Choice(new Rect(280, 365, 400, 48), "EXIT GAME", 1, () =>
                {
                    PlayerPrefs.Save();
#if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
#else
                    if (Application.platform != RuntimePlatform.WebGLPlayer) Application.Quit();
#endif
                });
            }
        }
    }
}
