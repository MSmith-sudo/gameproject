using System.Collections;
using AstralPuzzles;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BuriedShardsRetro
{
    // One persistent owner means the music doesn't restart at every scene change.
    public class RetroSceneFlow : MonoBehaviour
    {
        public static RetroSceneFlow Instance { get; private set; }
        public static RetroSceneFlow Get()
        {
            if (Instance == null) new GameObject("Retro Music and Scene Fades").AddComponent<RetroSceneFlow>();
            return Instance;
        }
        public string HomeScene { get; set; }
        public bool IsBusy { get; private set; }
        public float Volume { get; private set; }
        public bool Muted { get; private set; }
        public float FadeSeconds = 0.45f;
        private float opacity;
        private AudioSource music;
        private AudioListener ownListener;
        private const string VolumeKey = "BuriedShards.MusicVolume";
        private const string MuteKey = "BuriedShards.MusicMuted";

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this; DontDestroyOnLoad(gameObject);
            music = gameObject.AddComponent<AudioSource>();
            music.playOnAwake = false; music.loop = true; music.spatialBlend = 0;
            music.clip = Resources.Load<AudioClip>("BuriedShardsRetro/MenuMusic");
            ownListener = gameObject.AddComponent<AudioListener>();
            Volume = Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 0.5f));
            Muted = PlayerPrefs.GetInt(MuteKey, 0) == 1;
            ApplyAudio(); SyncListener();
        }

        public void PlayMusic(string resource = null)
        {
            SyncListener();
            if (!string.IsNullOrEmpty(resource)) { var clip = Resources.Load<AudioClip>(resource); if (clip != null && clip != music.clip) { music.Stop(); music.clip = clip; } }
            if (music.clip != null && !music.isPlaying) music.Play();
        }
        public void SetVolume(float value)
        {
            Volume = Mathf.Clamp01(value); PlayerPrefs.SetFloat(VolumeKey, Volume); ApplyAudio();
        }
        public void SetMuted(bool value)
        {
            Muted = value; PlayerPrefs.SetInt(MuteKey, value ? 1 : 0); ApplyAudio();
        }
        private void ApplyAudio()
        {
            music.volume = Volume * (1f - opacity * 0.7f); music.mute = Muted;
        }
        private void SyncListener()
        {
            bool another = false;
            foreach (var listener in FindObjectsByType<AudioListener>())
                if (listener != ownListener && listener.isActiveAndEnabled) another = true;
            ownListener.enabled = !another;
        }

        public bool Go(string scene, out string error, bool keepMusic = true)
        {
            error = "";
            if (IsBusy) return false;
            if (string.IsNullOrWhiteSpace(scene) || !Application.CanStreamedLevelBeLoaded(scene))
            {
                error = "ADD THE DESTINATION SCENE TO YOUR ACTIVE BUILD PROFILE.";
                return false;
            }
            IsBusy = true; PlayerPrefs.Save();
            StartCoroutine(ChangeScene(scene, keepMusic)); return true;
        }

        private IEnumerator Fade(float target)
        {
            while (!Mathf.Approximately(opacity, target))
            {
                opacity = Mathf.MoveTowards(opacity, target, Time.unscaledDeltaTime / Mathf.Max(0.05f, FadeSeconds));
                ApplyAudio(); yield return null;
            }
        }
        private IEnumerator ChangeScene(string scene, bool keepMusic)
        {
            // Time-independent fades also work if gameplay was paused.
            yield return Fade(1f);
            Time.timeScale = 1;
            var operation = SceneManager.LoadSceneAsync(scene);
            while (!operation.isDone) yield return null;
            SyncListener();
            if (keepMusic) PlayMusic(); else music.Stop();
            // Let the destination draw underneath the fully opaque curtain.
            yield return null;
            yield return Fade(0f);
            IsBusy = false;
        }

        private void OnGUI()
        {
            if (!IsBusy) return;
            GUI.depth = -10000;
            // Eat input before either menu or puzzle GUI can react during a fade.
            var evt = Event.current;
            if (evt.isMouse || evt.isKey || evt.type == EventType.ScrollWheel) evt.Use();
            Matrix4x4 previous = GUI.matrix; GUI.matrix = Matrix4x4.identity;
            RetroPixels.Fill(new Rect(0, 0, Screen.width, Screen.height), new Color(0.025f, 0.05f, 0.065f, opacity));
            GUI.matrix = previous;
        }
        private void OnApplicationPause(bool paused) { if (paused) PlayerPrefs.Save(); }
        private void OnApplicationQuit() { PlayerPrefs.Save(); }
        private void OnDestroy() { if (Instance == this) Instance = null; }
    }
}
