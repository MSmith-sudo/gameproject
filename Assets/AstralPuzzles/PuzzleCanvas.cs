using UnityEngine;
namespace AstralPuzzles
{
    public static class PuzzleCanvas
    {
        // Shared by the arcade and return button, including whole-pixel rounding.
        public static Matrix4x4 Matrix(int width, int height)
        {
            float raw = Mathf.Min(width / 960f, height / 720f);
            float scale = raw < 1f ? raw : Mathf.Floor(raw);
            float x = Mathf.Round((width - 960 * scale) / 2);
            float y = Mathf.Round((height - 720 * scale) / 2);
            return Matrix4x4.TRS(new Vector3(x, y, 0), Quaternion.identity, new Vector3(scale, scale, 1));
        }
    }
}
