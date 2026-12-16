using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// A jump pad. Anyone who stands on it (player or clone) is thrown high into the air.
    /// Stand still on it to fly straight up, hold a direction to fly sideways.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class JumpPad : MonoBehaviour
    {
        [SerializeField] private float _launchSpeed = 20f;
        [SerializeField] private Color _color = new Color(1f, 0.6f, 0.15f, 1f);

        private void Awake()
        {
            BoxCollider2D box = GetComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(0.9f, 0.5f);

            GameObject visual = new GameObject("PadVisual");
            visual.transform.SetParent(transform, false);
            visual.transform.localPosition = new Vector3(0f, -0.38f, 0f);
            visual.transform.localScale = new Vector3(0.9f, 0.24f, 1f);
            SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
            renderer.sprite = PixelSprites.White;
            renderer.color = _color;
            renderer.sortingOrder = 6;
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            PlayerMotor motor = other.GetComponent<PlayerMotor>();
            if (motor != null && motor.Velocity.y <= 1f)
            {
                motor.Launch(_launchSpeed);
                Fx.Burst(transform.position, _color, 14, 5f, 0.45f, 0.14f);
            }
        }
    }
}
