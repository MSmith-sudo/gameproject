using System;
using BuriedShardsPlatformer;
using UnityEngine;

namespace BuriedShardsAdventure
{
    public sealed class LivingSprites : IDisposable
    {
        public Sprite[] Enemies, Loot;
        public void Load()
        {
            var enemy = Resources.Load<Texture2D>("LivingRuins/Enemies");
            var loot = Resources.Load<Texture2D>("LivingRuins/Loot");
            if (enemy == null || loot == null || !enemy.isReadable || !loot.isReadable)
                throw new InvalidOperationException("Living Ruins sprites need a readable reimport.");
            Enemies = RuinsSprites.Slice(enemy, 4, 2, false);
            Loot = RuinsSprites.Slice(loot, 4, 3, false);
        }
        public void Dispose()
        {
            if (Enemies != null) foreach (var sprite in Enemies) UnityEngine.Object.Destroy(sprite);
            if (Loot != null) foreach (var sprite in Loot) UnityEngine.Object.Destroy(sprite);
        }
    }
}
