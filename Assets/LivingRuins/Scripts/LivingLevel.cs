using System;
using BuriedShardsPlatformer;
using BuriedShardsRetro;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BuriedShardsAdventure
{
    public class LivingLevel : MonoBehaviour
    {
        private sealed class EnemyActor
        {
            public SpriteRenderer Art; public float X, Direction = 1, Clock, DeathClock;
            public bool Dead;
            public readonly LanternBrain Brain = new LanternBrain();
        }
        private VerticalRuinsStage stage;
        private PlayerMovement2D player;
        private Rigidbody2D body;
        private BoxCollider2D box;
        private RuinsCharacterAnimation characterAnimation;
        private LivingSprites sprites;
        private SpriteRenderer[] coins, shards;
        private EnemyActor[] enemies;
        private RunData run;
        private float clock, grace, previousFeet;
        private bool lanternWarning;
        private string notice = "F: investigate a buried shard. Lanterns: ROLL. Trees: STOMP.";
        private float noticeTimer = 5;
        public bool AllShards => run != null && run.ShardCount == run.ShardsSolved.Length;
        public void Initialize(VerticalRuinsStage owner, PlayerMovement2D controller)
        {
            stage = owner; player = controller; body = player.GetComponent<Rigidbody2D>(); box = player.GetComponent<BoxCollider2D>();
            run = AdventureSession.Current;
            characterAnimation = player.GetComponent<RuinsCharacterAnimation>();
            sprites = new LivingSprites(); sprites.Load();
            coins = new SpriteRenderer[LivingLayout.Coins.Length];
            for (int i = 0; i < coins.Length; i++)
            {
                var coin = LivingLayout.Coins[i];
                coins[i] = Make("Coin " + i, sprites.Loot[(int)coin.Kind * 4], coin.Feet + Vector2.up * 0.35f, 0.55f, 0.55f);
                coins[i].gameObject.SetActive(!run.Picked[i]);
            }
            shards = new SpriteRenderer[LivingLayout.Shards.Length];
            for (int i = 0; i < shards.Length; i++)
            {
                shards[i] = Make("Buried shard " + (i + 1), sprites.Loot[11], LivingLayout.Shards[i], 0.65f, 1);
                shards[i].gameObject.SetActive(!run.ShardsSolved[i]);
            }
            enemies = new EnemyActor[LivingLayout.Enemies.Length];
            for (int i = 0; i < enemies.Length; i++)
            {
                var spec = LivingLayout.Enemies[i];
                enemies[i] = new EnemyActor { X = (spec.Left + spec.Right) / 2, Dead = run.EnemiesDead[i] };
                enemies[i].Art = Make(spec.Kind.ToString() + " " + i, sprites.Enemies[spec.Kind == EnemyKind.Tree ? 4 : 0],
                    new Vector2(enemies[i].X, spec.Floor), 1, spec.Kind == EnemyKind.Tree ? 1.2f : 1);
                enemies[i].Art.gameObject.SetActive(!enemies[i].Dead);
            }
            player.Jumped += OnJump; player.RollStarted += OnRoll;
            ApplyPerks(); OnRetry();
        }
        private void OnJump(bool charged) { run.Stats.Jumps++; if (charged) run.Stats.HighJumps++; }
        private void OnRoll() { run.Stats.Rolls++; }
        private void ApplyPerks() { player.SetProgressMultipliers(run.JumpMultiplier, run.RollMultiplier); }
        public void OnRetry() { grace = 1.6f; previousFeet = body.position.y - RuinsLayout.StandingHeight / 2; }
        private SpriteRenderer Make(string name, Sprite sprite, Vector2 feet, float width, float height)
        {
            var obj = new GameObject(name); obj.transform.SetParent(transform, false); obj.transform.position = feet;
            var art = obj.AddComponent<SpriteRenderer>(); art.sortingOrder = 6;
            SetFrame(art, sprite, width, height); return art;
        }
        private static void SetFrame(SpriteRenderer art, Sprite sprite, float width, float height)
        {
            art.sprite = sprite; art.transform.localScale = new Vector3(width / sprite.bounds.size.x, height / sprite.bounds.size.y, 1);
        }
        public void Tick(float dt)
        {
            if (run == null) return;
            clock += dt; grace = Mathf.Max(0, grace - dt); noticeTimer = Mathf.Max(0, noticeTimer - dt); lanternWarning = false;
            if (characterAnimation != null) characterAnimation.DamageInvulnerable = grace > 0;
            for (int i = 0; i < coins.Length; i++)
            {
                if (run.Picked[i]) continue;
                var spec = LivingLayout.Coins[i]; int turn = Mathf.FloorToInt(clock * 6 + i) % (spec.Kind == CoinKind.Star ? 3 : 4);
                Sprite frame = sprites.Loot[(int)spec.Kind * 4 + turn];
                float width = 0.55f * frame.bounds.size.x / sprites.Loot[(int)spec.Kind * 4].bounds.size.x;
                SetFrame(coins[i], frame, width, 0.55f);
                coins[i].transform.position = spec.Feet + Vector2.up * (0.35f + Mathf.Sin(clock * 2 + i) * 0.05f);
                if (Vector2.Distance(body.position, (Vector2)coins[i].transform.position + Vector2.up * 0.28f) < 0.85f && run.Collect(i, spec.Kind))
                {
                    coins[i].gameObject.SetActive(false); ApplyPerks();
                    Notify(spec.Kind == CoinKind.One ? "1-COIN: jump and roll improved." : spec.Kind == CoinKind.Heart ? "HEART COIN: one health restored." : "STAR COIN: compass signal improved.");
                }
            }
            for (int i = 0; i < enemies.Length; i++) TickEnemy(i, dt);
            previousFeet = box.bounds.min.y;
        }
        private void TickEnemy(int index, float dt)
        {
            var actor = enemies[index]; var spec = LivingLayout.Enemies[index];
            if (actor.Dead)
            {
                if (!actor.Art.gameObject.activeSelf) return;
                actor.DeathClock += dt;
                if (spec.Kind == EnemyKind.Tree) SetFrame(actor.Art, sprites.Enemies[7], 1, 0.45f);
                actor.Art.color = new Color(1, 1, 1, Mathf.Clamp01(1 - actor.DeathClock / 0.4f));
                if (actor.DeathClock >= 0.4f) actor.Art.gameObject.SetActive(false);
                return;
            }
            actor.Clock += dt;
            int frame;
            if (spec.Kind == EnemyKind.Tree)
            {
                EnemyMotion.Patrol(ref actor.X, ref actor.Direction, spec.Left, spec.Right, 0.85f, dt);
                frame = 4 + Mathf.FloorToInt(actor.Clock * 5) % 3;
            }
            else
            {
                actor.Brain.Tick(dt, Mathf.Abs(body.position.x - actor.X) < 6 && Mathf.Abs(box.bounds.min.y - spec.Floor) < 2, body.position.x >= actor.X ? 1 : -1);
                actor.Direction = actor.Brain.Direction;
                if (actor.Brain.Phase == LanternPhase.Charge)
                {
                    actor.X = Mathf.Clamp(actor.X + actor.Direction * 6 * dt, spec.Left, spec.Right);
                }
                frame = actor.Brain.Phase == LanternPhase.Charge ? 3 : actor.Brain.Phase == LanternPhase.Windup ? (actor.Brain.Timer < 0.55f ? 2 : 1) : 0;
                if (actor.Brain.Phase == LanternPhase.Windup && Mathf.Abs(body.position.x - actor.X) < 6) lanternWarning = true;
            }
            actor.Art.flipX = actor.Direction < 0;
            float height = spec.Kind == EnemyKind.Tree ? 1.2f : 1;
            float feet = spec.Floor + (spec.Kind == EnemyKind.Lantern ? 0.1f : 0);
            actor.Art.transform.position = new Vector2(actor.X, feet);
            SetFrame(actor.Art, sprites.Enemies[frame], 1, height);
            Rect enemyRect = new Rect(actor.X - 0.5f, feet, 1, height);
            Bounds b = box.bounds;
            Rect playerRect = new Rect(b.min.x, b.min.y, b.size.x, b.size.y);
            bool stomp = body.linearVelocity.y < -0.1f && previousFeet >= enemyRect.yMax - 0.16f && b.min.y <= enemyRect.yMax + 0.12f;
            bool horizontal = playerRect.xMax > enemyRect.xMin && playerRect.xMin < enemyRect.xMax;
            if (!playerRect.Overlaps(enemyRect) && !(stomp && horizontal)) return;
            HitResult hit = CombatRules.Resolve(spec.Kind, player.IsRolling, player.IsSliding, stomp && horizontal);
            if (hit == HitResult.DefeatEnemy)
            {
                actor.Dead = true;
                if (run.Defeat(index, spec.Kind)) Notify(spec.Kind == EnemyKind.Tree ? "TREE SPIRIT STOMPED! +100" : "GHASTLY LANTERN ROLLED! +150");
                if (spec.Kind == EnemyKind.Tree) player.ApplyImpulse(new Vector2(body.linearVelocity.x, 8));
            }
            else if (grace <= 0 && run.Damage())
            {
                grace = 1.3f;
                Notify(spec.Kind == EnemyKind.Tree ? "TREE SPIRITS resist rolls/slides. Land on top!" : "LANTERNS resist jumps/slides. Roll into them!");
                if (run.Health == 0) { run.Health = RunData.MaxHealth; stage.RetryCheckpoint(); }
                else player.ApplyImpulse(new Vector2(body.position.x >= actor.X ? 5 : -5, 6));
            }
        }
        private void Notify(string text) { notice = text; noticeTimer = 4; }
        private int NearbyShard()
        {
            if (!player.IsGrounded) return -1;
            for (int i = 0; i < shards.Length; i++)
                if (!run.ShardsSolved[i] && Vector2.Distance(body.position, LivingLayout.Shards[i] + Vector2.up * 0.5f) < 1.6f) return i;
            return -1;
        }
        public void HandleInput(Event evt)
        {
            if (evt.type != EventType.KeyDown || evt.keyCode != KeyCode.F) return;
            int shard = NearbyShard(); if (shard < 0) return;
            // Return at the known standing-safe shard pad, not crouched inside nearby masonry.
            run.ReturnX = LivingLayout.Shards[shard].x;
            run.ReturnY = LivingLayout.Shards[shard].y + RuinsLayout.StandingHeight / 2 + 0.04f;
            run.HasReturnPosition = true;
            ShardChallenge.Begin(shard, SceneManager.GetActiveScene().name);
            Debug.Log("Shard " + (shard + 1) + ": " + AdaptivePuzzleSelector.Names[ShardChallenge.Puzzle] + ". " + run.AssignmentReasons[shard]);
            bool opened = RetroSceneFlow.Get().Go(stage.puzzleScene, out string reason);
            if (!opened) { ShardChallenge.Clear(); run.HasReturnPosition = false; Notify(reason); }
            else { player.InputBlocked = true; body.linearVelocity = Vector2.zero; body.simulated = false; }
            evt.Use();
        }
        public void DrawHud()
        {
            if (run == null) return;
            RetroPixels.Panel(new Rect(12, 12, 936, 86));
            RetroPixels.Text(new Rect(28, 26, 800, 16), run.Hero.ToString() + "   HP " + run.Health + "/5   SCORE " + run.Score + "   SHARDS " + run.ShardCount + "/6", 2, RetroPixels.Cream);
            RetroPixels.Text(new Rect(28, 54, 800, 14), "1-COINS " + run.OneCoins + "  JUMP +" + Mathf.RoundToInt((run.JumpMultiplier - 1) * 100) + "%  ROLL +" + Mathf.RoundToInt((run.RollMultiplier - 1) * 100) + "%  STARS " + run.StarCoins, 1, RetroPixels.Gold);
            DrawCompass(new Vector2(905, 53));
            int near = NearbyShard();
            string hint = near >= 0 ? "F: UNEARTH SHARD " + (near + 1) + (run.PuzzleAssignments[near] >= 0 ? " / " + AdaptivePuzzleSelector.Names[run.PuzzleAssignments[near]] : " / YOUR ACTIONS CHOOSE ITS PUZZLE")
                : lanternWarning ? "LANTERN WIND-UP! GET READY TO ROLL THROUGH IT." : noticeTimer > 0 ? notice : "LANTERNS: ROLL   TREES: STOMP   F: INVESTIGATE SHARDS";
            RetroPixels.Text(new Rect(28, 76, 800, 12), hint, 1, RetroPixels.Sky);
        }
        private void DrawCompass(Vector2 centre)
        {
            int nearest = -1; float distance = float.PositiveInfinity;
            for (int i = 0; i < LivingLayout.Shards.Length; i++)
            {
                if (run.ShardsSolved[i]) continue;
                float d = Vector2.Distance(body.position, LivingLayout.Shards[i]); if (d < distance) { distance = d; nearest = i; }
            }
            if (run.CompassTier == 0 || nearest < 0)
            {
                RetroPixels.Text(new Rect(832, 32, 102, 48), nearest < 0 ? "ALL CLAIMED" : "FIND STAR COINS", 1, RetroPixels.Cream, true); return;
            }
            Vector2 delta = LivingLayout.Shards[nearest] - body.position;
            double angle = AdaptivePuzzleSelector.CompassAngle(delta.x, delta.y, run.CompassTier);
            for (int i = 0; i < 24; i++)
            {
                float a = i * Mathf.PI / 12;
                RetroPixels.Fill(new Rect(centre.x + Mathf.Cos(a) * 19, centre.y + Mathf.Sin(a) * 19, 2, 2), RetroPixels.Sky);
            }
            for (int i = 0; i < 18; i++) RetroPixels.Fill(new Rect(centre.x + (float)Math.Cos(angle) * i, centre.y - (float)Math.Sin(angle) * i, 3, 3), RetroPixels.Gold);
            RetroPixels.Text(new Rect(840, 17, 94, 12), "SIGNAL " + run.CompassTier + "/5", 1, RetroPixels.Gold, true);
            string range = "~" + AdaptivePuzzleSelector.CompassDistance(distance, run.CompassTier).ToString("0.#") + "U";
            RetroPixels.Text(new Rect(840, 82, 94, 12), range, 1, RetroPixels.Cream, true);
        }
        private void OnDestroy()
        {
            if (player != null) { player.Jumped -= OnJump; player.RollStarted -= OnRoll; }
            if (sprites != null) sprites.Dispose();
        }
    }
}
