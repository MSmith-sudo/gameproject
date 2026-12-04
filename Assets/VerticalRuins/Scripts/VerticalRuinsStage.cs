using System;
using BuriedShardsRetro;
using BuriedShardsAdventure;
using UnityEngine.SceneManagement;
using UnityEngine;

namespace BuriedShardsPlatformer
{
    // Saved scene bootstrap: all geometry uses RuinsLayout's explicit world coordinates.
    public class VerticalRuinsStage : MonoBehaviour
    {
        public string titleScene = "BuriedShardsRetroTitle";
        public string puzzleScene = "BuriedShardsPuzzleArcade";
        private const int Ground = 8, PlayerLayer = 9;
        private RuinsSprites sprites;
        private PlayerMovement2D player;
        private Rigidbody2D body;
        private BoxCollider2D playerBox;
        private Camera followCamera;
        private PhysicsMaterial2D grip;
        private LivingLevel living;
        private int checkpoint;
        private bool paused, finished;
        private float cameraVelocity;
        private string error = "";
        private RetroSceneFlow flow;

        private void Awake()
        {
            if (AdventureSession.Current == null) AdventureSession.StartNew((Hero)PlayerPrefs.GetInt("BuriedShards.Hero", 0));
            flow = RetroSceneFlow.Get(); flow.PlayMusic("LivingRuins/JungleMusic");
            try
            {
                sprites = new RuinsSprites(); sprites.Load();
                grip = new PhysicsMaterial2D("Ruins no-stick material") { friction = 0, bounciness = 0 };
                Physics2D.IgnoreLayerCollision(Ground, PlayerLayer, false);
                BuildWorld(); BuildPlayer(); BuildCamera();
                var run = AdventureSession.Current; checkpoint = run.Checkpoint;
                if (run.HasReturnPosition) { player.Respawn(new Vector2(run.ReturnX, run.ReturnY)); run.HasReturnPosition = false; }
                else player.Respawn(RuinsLayout.CheckpointFeet[checkpoint] + Vector2.up * RuinsLayout.StandingHeight / 2);
                ShardChallenge.Clear();
                living = gameObject.AddComponent<LivingLevel>(); living.Initialize(this, player);
            }
            catch (Exception exception) { error = exception.Message; Debug.LogException(exception); }
        }

        private SpriteRenderer Art(string name, Sprite sprite, Vector2 position, float width, float height, int order, Transform parent = null)
        {
            var obj = new GameObject(name);
            obj.transform.SetParent(parent != null ? parent : transform, false);
            obj.transform.position = position;
            var render = obj.AddComponent<SpriteRenderer>(); render.sprite = sprite; render.sortingOrder = order;
            obj.transform.localScale = new Vector3(width / sprite.bounds.size.x, height / sprite.bounds.size.y, 1);
            return render;
        }

        private void BuildWorld()
        {
            foreach (var ledge in RuinsLayout.Ledges) Platform(ledge);
            Ceiling("Crouch / slide arch", 4.5f, 5.4f, 3, RuinsLayout.PassageClearance);
            Ceiling("Roll passage", -6.4f, 14.5f, 2.8f, RuinsLayout.PassageClearance);
            // Backdrop ruins and trees have no colliders: only the clearly drawn ledges are solid.
            for (int i = 0; i < 7; i++)
            {
                Art("Distant ruin", sprites.World[5], new Vector2(i % 2 == 0 ? -10.5f : 10.5f, -1 + i * 4), 4, 6.5f, -20).color = new Color(0.22f, 0.43f, 0.4f, 0.65f);
            }
            Art("Trail tree", sprites.World[4], new Vector2(-9.5f, 0), 3.5f, 4.5f, -2);
            Art("Summit tree", sprites.World[4], new Vector2(3.9f, 21.9f), 2.5f, 3, -2);
            for (int i = 1; i < RuinsLayout.CheckpointFeet.Length; i++)
                Art("Checkpoint " + i, sprites.World[7], RuinsLayout.CheckpointFeet[i] - Vector2.up * 0.04f, 0.8f, 1.8f, 2);
            Art("Summit gate", sprites.World[3], new Vector2(2, 21.9f), 2.5f, 3, 1);

        }

        private void Platform(RuinsLayout.Ledge ledge)
        {
            var obj = new GameObject(ledge.name); obj.transform.SetParent(transform);
            obj.layer = Ground; obj.transform.position = new Vector3(ledge.x, ledge.y - 0.3f, 0);
            var collider = obj.AddComponent<BoxCollider2D>(); collider.size = new Vector2(ledge.width, 0.6f); collider.sharedMaterial = grip;
            if (ledge.y > 0)
            {
                var effector = obj.AddComponent<PlatformEffector2D>();
                effector.useOneWay = true; effector.useOneWayGrouping = true;
                effector.surfaceArc = 160; effector.useSideFriction = false;
                collider.usedByEffector = true;
            }
            int segments = Mathf.CeilToInt(ledge.width / 2.5f);
            float width = ledge.width / segments;
            for (int i = 0; i < segments; i++)
            {
                // Tight sprite bottom pivot: 1.1 units high, with the grass edge 0.15 above collision.
                Art(ledge.name + " grass", sprites.World[(i + (ledge.charged ? 1 : 0)) % 2],
                    new Vector2(ledge.x - ledge.width / 2 + width * (i + 0.5f), ledge.y - 0.95f), width + 0.03f, 1.1f, 0, obj.transform);
            }
        }

        private void Ceiling(string name, float x, float floor, float width, float clearance)
        {
            // Tall hanging masonry prevents bypassing the charged jumps by standing on the roof.
            const float thickness = 4f;
            var obj = new GameObject(name); obj.transform.SetParent(transform);
            obj.layer = Ground; obj.transform.position = new Vector3(x, floor + clearance + thickness / 2, 0);
            var collider = obj.AddComponent<BoxCollider2D>(); collider.size = new Vector2(width, thickness); collider.sharedMaterial = grip;
            Art(name + " stone", sprites.World[2], new Vector2(x, floor + clearance), width, thickness, 1, obj.transform);
        }

        private void BuildPlayer()
        {
            var obj = new GameObject("Adventurer"); obj.transform.SetParent(transform); obj.layer = PlayerLayer;
            obj.transform.position = RuinsLayout.CheckpointFeet[0] + Vector2.up * RuinsLayout.StandingHeight / 2;
            body = obj.AddComponent<Rigidbody2D>(); body.gravityScale = RuinsLayout.GravityScale;
            body.freezeRotation = true; body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous; body.linearDamping = 0;
            playerBox = obj.AddComponent<BoxCollider2D>();
            playerBox.size = new Vector2(RuinsLayout.PlayerWidth, RuinsLayout.StandingHeight); playerBox.sharedMaterial = grip;
            player = obj.AddComponent<PlayerMovement2D>(); player.Configure(1 << Ground); player.InputBlocked = true;
            var visual = new GameObject("Animated sprite"); visual.transform.SetParent(obj.transform, false);
            visual.transform.localPosition = Vector3.down * RuinsLayout.StandingHeight / 2;
            var renderer = visual.AddComponent<SpriteRenderer>(); renderer.sortingOrder = 10; renderer.sprite = sprites.Player[0];
            // The movement controller changes ONLY the collider. Authored low poses are not squashed a second time.
            obj.AddComponent<RuinsCharacterAnimation>().Initialize(player, renderer, sprites.Player);
        }

        private void BuildCamera()
        {
            var obj = new GameObject("Vertical follow camera"); obj.transform.SetParent(transform);
            followCamera = obj.AddComponent<Camera>(); followCamera.orthographic = true;
            followCamera.orthographicSize = 6.8f;
            followCamera.clearFlags = CameraClearFlags.SolidColor;
            followCamera.backgroundColor = new Color(0.06f, 0.17f, 0.2f);
            followCamera.transform.position = new Vector3(0, 4.8f, -10);
        }

        private void Update()
        {
            if (player == null) return;
            player.InputBlocked = paused || finished || flow.IsBusy;
            if (paused || finished || flow.IsBusy) return;
            if (body.position.y < -4 || Mathf.Abs(body.position.x) > 14) Respawn();
            if (living != null) living.Tick(Time.deltaTime);
            float feet = playerBox.bounds.min.y;
            for (int i = checkpoint + 1; i < RuinsLayout.CheckpointFeet.Length; i++)
            {
                Vector2 point = RuinsLayout.CheckpointFeet[i];
                if (player.IsGrounded && Mathf.Abs(feet - point.y) < 0.3f && Mathf.Abs(body.position.x - point.x) < 1)
                    { checkpoint = i; AdventureSession.Current.Checkpoint = i; }
            }
            if (living != null && living.AllShards && player.IsGrounded && feet > 21.7f && Mathf.Abs(body.position.x - 2) < 1.2f)
            { finished = true; player.InputBlocked = true; body.linearVelocity = Vector2.zero; }
        }

        private void LateUpdate()
        {
            if (body == null || followCamera == null) return;
            float look = player.IsLookingUp ? 2 : 0;
            float target = Mathf.Clamp(body.position.y + 2 + look, 4.8f, 23.5f);
            float y = Mathf.SmoothDamp(followCamera.transform.position.y, target, ref cameraVelocity, 0.18f);
            // Smooth horizontal framing keeps the outside ledges visible even in narrower windows.
            float halfWidth = followCamera.orthographicSize * followCamera.aspect;
            float x = Mathf.Clamp(body.position.x, Mathf.Min(0, -11 + halfWidth), Mathf.Max(0, 11 - halfWidth));
            followCamera.transform.position = new Vector3(x, y, -10);
        }

        private void Respawn()
        {
            paused = finished = false; body.simulated = true;
            player.Respawn(RuinsLayout.CheckpointFeet[checkpoint] + Vector2.up * RuinsLayout.StandingHeight / 2);
            player.InputBlocked = flow.IsBusy; cameraVelocity = 0;
            if (living != null) living.OnRetry();
            followCamera.transform.position = new Vector3(0, Mathf.Clamp(body.position.y + 2, 4.8f, 23.5f), -10);
        }
        public void RetryCheckpoint() { Respawn(); }
        private void Navigate(string scene) { flow.Go(scene, out error, true); }

        private void OnGUI()
        {
            GUI.depth = -100;
            if (player != null && !flow.IsBusy && Event.current.type == EventType.KeyDown)
            {
                if (Event.current.keyCode == KeyCode.Escape && !finished)
                { paused = !paused; body.simulated = !paused; player.InputBlocked = paused; Event.current.Use(); }
                else if (Event.current.keyCode == KeyCode.R) { Respawn(); Event.current.Use(); }
                else if (!paused && !finished && living != null) living.HandleInput(Event.current);
            }
            Matrix4x4 saved = GUI.matrix;
            float scale = Mathf.Min(Screen.width / 960f, Screen.height / 540f);
            GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 960 * scale) / 2, (Screen.height - 540 * scale) / 2, 0), Quaternion.identity, Vector3.one * scale);
            try
            {
                if (living != null) living.DrawHud();
                RetroPixels.Fill(new Rect(12, 478, 936, 50), RetroPixels.Ink);
                string tip = "A/D: MOVE  SHIFT: RUN  SPACE: JUMP  DOWN: CROUCH  E: ROLL  R: RETRY";
                if (player != null && player.IsCrouching) tip = player.IsHighJumpReady ? "CHARGED! HOLD DOWN + PRESS SPACE TO HIGH JUMP" : "HOLD CROUCH 0.8 SECONDS TO CHARGE A HIGH JUMP";
                RetroPixels.Text(new Rect(26, 489, 910, 16), tip, 1, RetroPixels.Gold, true);
                RetroPixels.Text(new Rect(26, 509, 910, 12), "F: UNEARTH SHARD   UP: LOOK AHEAD   ESC: PAUSE   R: CHECKPOINT", 1, RetroPixels.Sky, true);
                if (player == null || paused || finished) DrawPanel();
            }
            finally { GUI.matrix = saved; }
        }

        private void DrawPanel()
        {
            RetroPixels.Fill(new Rect(0, 0, 960, 540), new Color(0, 0, 0, 0.75f));
            RetroPixels.Panel(new Rect(180, 85, 600, 365));
            RetroPixels.Text(new Rect(200, 113, 560, 30), finished ? "SUMMIT RECLAIMED" : player == null ? "LEVEL SETUP" : "TAKE A BREATHER", 3, RetroPixels.Gold, true);
            string text = string.IsNullOrEmpty(error) ? finished ? "ALL SIX SHARDS RECLAIMED! THE KINGDOM AWAKENS." : "RESUME THE CLIMB OR RETURN TO THE TITLE." : error;
            RetroPixels.Text(new Rect(210, 168, 540, 55), text, 1, RetroPixels.Cream, true);
            bool enabled = flow != null && !flow.IsBusy;
            if (player != null && RetroPixels.Button(new Rect(280, 230, 400, 42), finished ? "CLIMB AGAIN" : "CONTINUE", enabled))
            {
                if (finished) { AdventureSession.StartNew(AdventureSession.Current.Hero); Navigate(SceneManager.GetActiveScene().name); }
                else { paused = false; body.simulated = true; player.InputBlocked = false; }
            }
            if (RetroPixels.Button(new Rect(280, 288, 400, 42), "PUZZLE ARCADE", enabled)) Navigate(puzzleScene);
            if (RetroPixels.Button(new Rect(280, 346, 400, 42), "TITLE SCREEN", enabled)) Navigate(titleScene);
            RetroPixels.Text(new Rect(220, 412, 520, 16), "R: RETURN TO THE LAST CHECKPOINT", 1, RetroPixels.Sky, true);
        }
        private void OnDestroy() { if (sprites != null) sprites.Dispose(); if (grip != null) Destroy(grip); }
    }
}
