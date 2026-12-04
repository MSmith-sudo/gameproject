using System;

namespace BuriedShardsAdventure
{
    public enum Hero { Oli, Riley }
    public enum CoinKind { One, Heart, Star }
    public enum EnemyKind { Lantern, Tree }
    public enum HitResult { HurtPlayer, DefeatEnemy }
    public sealed class ActivityStats
    {
        public int CoinPickups, Jumps, HighJumps, Rolls, EnemiesDefeated;
    }

    // Pure gameplay rules: no rendering, Unity scene references or network calls.
    public sealed class RunData
    {
        public const int MaxHealth = 5;
        public readonly ActivityStats Stats = new ActivityStats();
        public readonly bool[] Picked = new bool[64], EnemiesDead = new bool[6], ShardsSolved = new bool[6];
        public readonly int[] PuzzleAssignments = { -1, -1, -1, -1, -1, -1 };
        public readonly string[] AssignmentReasons = new string[6];
        public Hero Hero;
        public int Health = MaxHealth, OneCoins, StarCoins, Score, Checkpoint;
        public bool HasReturnPosition;
        public float ReturnX, ReturnY;
        public RunData(Hero hero) { Hero = hero; }
        // Every 1-coin helps. Diminishing returns keep a longer run from breaking the map.
        public float JumpMultiplier => 1f + 0.35f * OneCoins / (OneCoins + 20f);
        public float RollMultiplier => 1f + OneCoins / (OneCoins + 20f);
        public int CompassTier => Math.Min(5, StarCoins);
        public int ShardCount { get { int n = 0; foreach (bool value in ShardsSolved) if (value) n++; return n; } }

        public bool Collect(int index, CoinKind kind)
        {
            if (index < 0 || index >= Picked.Length) throw new ArgumentOutOfRangeException(nameof(index));
            if (!Enum.IsDefined(typeof(CoinKind), kind)) throw new ArgumentOutOfRangeException(nameof(kind));
            if (Picked[index] || (kind == CoinKind.Heart && Health == MaxHealth)) return false;
            Picked[index] = true; Stats.CoinPickups++;
            if (kind == CoinKind.One) OneCoins++;
            else if (kind == CoinKind.Heart) Health = Math.Min(MaxHealth, Health + 1);
            else StarCoins++;
            return true;
        }
        public bool Damage() { if (Health <= 0) return false; Health--; return true; }
        public bool Defeat(int index, EnemyKind kind)
        {
            if (index < 0 || index >= EnemiesDead.Length) throw new ArgumentOutOfRangeException(nameof(index));
            if (EnemiesDead[index]) return false;
            EnemiesDead[index] = true; Stats.EnemiesDefeated++; Score += kind == EnemyKind.Lantern ? 150 : 100;
            return true;
        }
        public bool SolveShard(int index)
        {
            if (index < 0 || index >= ShardsSolved.Length) throw new ArgumentOutOfRangeException(nameof(index));
            if (ShardsSolved[index]) return false;
            ShardsSolved[index] = true; Score += 500; return true;
        }
    }
    public static class AdventureSession
    {
        public static RunData Current;
        public static void StartNew(Hero hero) { Current = new RunData(hero); ShardChallenge.Clear(); }
    }
    public static class CombatRules
    {
        public static HitResult Resolve(EnemyKind kind, bool rolling, bool sliding, bool descendingOnTop)
        {
            if (kind == EnemyKind.Lantern) return rolling ? HitResult.DefeatEnemy : HitResult.HurtPlayer;
            return !rolling && !sliding && descendingOnTop ? HitResult.DefeatEnemy : HitResult.HurtPlayer;
        }
    }
    public enum LanternPhase { Idle, Windup, Charge, Recover }
    public sealed class LanternBrain
    {
        public LanternPhase Phase { get; private set; }
        public float Timer { get; private set; }
        public float Direction { get; private set; } = 1;
        public void Tick(float dt, bool seesPlayer, float targetDirection)
        {
            if (dt <= 0) return;
            if (Phase == LanternPhase.Idle)
            {
                if (seesPlayer) { Direction = targetDirection < 0 ? -1 : 1; Phase = LanternPhase.Windup; Timer = 1.6f; }
                return;
            }
            Timer = Math.Max(0, Timer - dt);
            if (Timer > 0.00001f) return;
            if (Phase == LanternPhase.Windup) { Phase = LanternPhase.Charge; Timer = 0.65f; }
            else if (Phase == LanternPhase.Charge) { Phase = LanternPhase.Recover; Timer = 1.2f; }
            else { Phase = LanternPhase.Idle; Timer = 0; }
        }
    }
    public static class EnemyMotion
    {
        public static void Patrol(ref float x, ref float direction, float left, float right, float speed, float dt)
        {
            if (dt <= 0) return;
            x += direction * speed * dt;
            if (x >= right) { x = right; direction = -1; }
            if (x <= left) { x = left; direction = 1; }
        }
    }
    public static class AdaptivePuzzleSelector
    {
        public static readonly string[] Names = {
            "Astral Dial", "Trial of Momentum", "Elemental Convergence", "Shattered Reflection",
            "Forgotten Steps", "The Oracle's Riddles", "Maze of the Ancients", "Jeopardy Challenge",
            "Catapult Siege", "Symbol Sudoku", "Tower Builder", "Cipher Decoder", "Constellation Connect"
        };
        public struct Choice { public int Index; public string Explanation; }
        public static Choice Choose(ActivityStats stats, int[] assigned, int shard)
        {
            double c = Math.Min(50, stats.CoinPickups), j = Math.Min(50, stats.Jumps);
            double h = Math.Min(50, stats.HighJumps), r = Math.Min(50, stats.Rolls), e = Math.Min(50, stats.EnemiesDefeated);
            double[] weights = { 4+c*.1, 3+j*.9+r*.2, 2+r*.8+c*.1, 2+h*.9+j*.2,
                2+r*.6, 2+c*.5, 2+r*.9, 2+e*.8, 2+e*1.5, 2+c*.65, 2+e*.7+j*.25, 2+c*.9, 2+j*.5+h*.8 };
            int best = -1; double score = double.NegativeInfinity;
            for (int i = 0; i < weights.Length; i++)
            {
                bool used = false; foreach (int value in assigned) if (value == i) used = true;
                if (used) continue;
                double candidate = weights[i] + ((i + shard * 3) % weights.Length) * 0.0001;
                if (candidate > score) { score = candidate; best = i; }
            }
            if (best < 0) best = shard % weights.Length;
            return new Choice { Index = best, Explanation = "Chosen from " + stats.Jumps + " jumps, " +
                stats.HighJumps + " charged jumps, " + stats.Rolls + " rolls, " + stats.CoinPickups +
                " pickups and " + stats.EnemiesDefeated + " defeats. Unused puzzles receive priority." };
        }
        public static double CompassAngle(double dx, double dy, int tier)
        {
            double angle = Math.Atan2(dy, dx);
            double step = tier <= 1 ? Math.PI / 2 : tier <= 3 ? Math.PI / 4 : tier == 4 ? Math.PI / 12 : 0;
            return step == 0 ? angle : Math.Round(angle / step) * step;
        }
        public static double CompassDistance(double distance, int tier)
        {
            double step = tier <= 1 ? 10 : tier == 2 ? 5 : tier == 3 ? 2 : tier == 4 ? 1 : 0.1;
            return Math.Max(step, Math.Round(distance / step) * step);
        }
    }
}
