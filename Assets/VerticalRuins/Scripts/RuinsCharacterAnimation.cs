using UnityEngine;

namespace BuriedShardsPlatformer
{
    public class RuinsCharacterAnimation : MonoBehaviour
    {
        private PlayerMovement2D movement;
        private Rigidbody2D body;
        private SpriteRenderer art;
        private Sprite[] frames;
        private float clock;
        public bool DamageInvulnerable { get; set; }
        public void Initialize(PlayerMovement2D controller, SpriteRenderer renderer, Sprite[] sprites)
        { movement = controller; body = controller.GetComponent<Rigidbody2D>(); art = renderer; frames = sprites; }
        private void LateUpdate()
        {
            if (movement == null || frames == null) return;
            clock += Time.deltaTime;
            float x = body.linearVelocity.x;
            if (Mathf.Abs(x) > 0.15f) art.flipX = x < 0;
            int frame;
            if (movement.IsRolling) frame = 12 + (Mathf.FloorToInt(clock * 12) % 4);
            else if (movement.IsSliding) frame = 11;
            else if (movement.IsCrouching) frame = Mathf.Abs(x) > 0.1f ? 9 + (Mathf.FloorToInt(clock * 7) % 2) : 8;
            else if (!movement.IsGrounded) frame = body.linearVelocity.y > 0.5f ? 5 : 6;
            else if (movement.IsLookingUp) frame = 7;
            else if (Mathf.Abs(x) > 0.1f) frame = 1 + (Mathf.FloorToInt(clock * (movement.IsRunning ? 12 : 7)) % 3);
            else frame = 0;
            art.sprite = frames[frame];
            float limit = RuinsLayout.StandingHeight * RuinsLayout.CrouchRatio;
            bool lowPose = movement.IsCrouching || movement.IsRolling || movement.IsSliding;
            // Normalize the generated low silhouettes to the actual crouched clearance.
            float scaleY = lowPose ? Mathf.Min(1, limit / art.sprite.bounds.size.y) : 1;
            art.transform.localScale = new Vector3(1, scaleY, 1);
            art.color = DamageInvulnerable && Mathf.FloorToInt(clock * 12) % 2 == 0 ? new Color(1, 0.55f, 0.55f, 0.65f) : movement.IsHighJumpReady ? new Color(1, 0.9f, 0.62f) : Color.white;
        }
    }
}
