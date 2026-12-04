using System;
using UnityEngine;

namespace BuriedShardsPlatformer
{
    // Slice at runtime so the code and sprite grid stay together without editor wiring.
    public sealed class RuinsSprites : IDisposable
    {
        public Sprite[] Player { get; private set; }
        public Sprite[] World { get; private set; }
        public void Load()
        {
            bool riley = BuriedShardsAdventure.AdventureSession.Current != null && BuriedShardsAdventure.AdventureSession.Current.Hero == BuriedShardsAdventure.Hero.Riley;
            var player = Resources.Load<Texture2D>(riley ? "LivingRuins/Riley" : "VerticalRuins/Adventurer");
            var world = Resources.Load<Texture2D>("VerticalRuins/ForestTiles");
            if (player == null || world == null) throw new InvalidOperationException("Vertical Ruins textures are missing.");
            if (!player.isReadable || !world.isReadable) throw new InvalidOperationException("Enable Read/Write on Vertical Ruins textures, or reimport them with RuinsTextureImport enabled.");
            player.filterMode = world.filterMode = FilterMode.Point;
            Player = Slice(player, 4, 4, true);
            World = Slice(world, 4, 2, false);
        }
        public static Sprite[] Slice(Texture2D texture, int columns, int rows, bool character)
        {
            Color32[] pixels = texture.GetPixels32();
            var rects = new Rect[columns * rows];
            // Integer edge calculations handle generated dimensions not divisible by four.
            for (int row = 0; row < rows; row++) for (int col = 0; col < columns; col++)
            {
                int left = col * texture.width / columns, right = (col + 1) * texture.width / columns;
                int bottom = (rows - row - 1) * texture.height / rows, top = (rows - row) * texture.height / rows;
                int minX = right, minY = top, maxX = left, maxY = bottom;
                for (int y = bottom; y < top; y++) for (int x = left; x < right; x++)
                {
                    if (pixels[y * texture.width + x].a < 48) continue;
                    minX = Mathf.Min(minX, x); minY = Mathf.Min(minY, y);
                    maxX = Mathf.Max(maxX, x); maxY = Mathf.Max(maxY, y);
                }
                if (minX > maxX || minY > maxY) throw new InvalidOperationException("Empty sprite cell " + row + "," + col);
                rects[row * columns + col] = new Rect(minX, minY, maxX - minX + 1, maxY - minY + 1);
            }
            float ppu = character ? rects[0].height / RuinsLayout.StandingHeight : 100f;
            var sprites = new Sprite[rects.Length];
            for (int i = 0; i < sprites.Length; i++)
            {
                sprites[i] = Sprite.Create(texture, rects[i], new Vector2(0.5f, 0), ppu, 0, SpriteMeshType.FullRect);
                sprites[i].name = (character ? "Adventurer_" : "Forest_") + i;
            }
            return sprites;
        }
        public void Dispose()
        {
            if (Player != null) foreach (var sprite in Player) UnityEngine.Object.Destroy(sprite);
            if (World != null) foreach (var sprite in World) UnityEngine.Object.Destroy(sprite);
        }
    }
}
