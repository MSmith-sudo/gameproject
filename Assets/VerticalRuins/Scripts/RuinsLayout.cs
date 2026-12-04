using UnityEngine;

namespace BuriedShardsPlatformer
{
    // Platform X is its centre; Y is the collision surface, not the object centre.
    public static class RuinsLayout
    {
        public struct Ledge
        {
            public string name;
            public float x, y, width;
            public bool charged;
            public Ledge(string name, float x, float y, float width, bool charged = false)
            { this.name = name; this.x = x; this.y = y; this.width = width; this.charged = charged; }
        }
        public static readonly Ledge[] Ledges = {
            new Ledge("Trailhead", 0, 0, 22),
            new Ledge("First steps", -5, 1.8f, 4),
            new Ledge("Canopy turn", -1, 3.6f, 4),
            new Ledge("Low arch / checkpoint 1", 4.5f, 5.4f, 8),
            new Ledge("Charged leap 1", 7, 9.1f, 4, true),
            new Ledge("East ruins", 2.5f, 10.9f, 4),
            new Ledge("Crossing", -2, 12.7f, 4),
            new Ledge("Roll passage / checkpoint 2", -6.5f, 14.5f, 7),
            new Ledge("Charged leap 2", -8, 18.3f, 4, true),
            new Ledge("Last steps", -4, 20.1f, 4),
            new Ledge("Summit gate", 2, 21.9f, 5)
        };
        public static readonly Vector2[] CheckpointFeet = {
            new Vector2(-8, 0.04f), new Vector2(7.4f, 5.44f), new Vector2(-4, 14.54f)
        };
        public static readonly Vector2[] CrystalFeet = {
            new Vector2(-5,1.9f), new Vector2(7,9.2f), new Vector2(-2,12.8f), new Vector2(-8,18.4f), new Vector2(2,22)
        };
        public const float WalkSpeed = 5, RunSpeed = 8, JumpSpeed = 12, HighJumpSpeed = 17;
        public const float GravityScale = 3, StandingHeight = 1.8f, PlayerWidth = 0.8f;
        public const float CrouchRatio = 0.55f, PassageClearance = 1.15f;
    }
}
