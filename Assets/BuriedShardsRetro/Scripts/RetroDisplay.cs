using UnityEngine;
namespace BuriedShardsRetro
{
    public static class RetroDisplay
    {
        public static void EnsureCamera()
        {
            if(Camera.allCamerasCount > 0) return;
            var camera = new GameObject("Retro Display Camera").AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = RetroPixels.Ink;
            camera.cullingMask = 0;
            camera.transform.position = new Vector3(0, 0, -10);
        }
    }
}
