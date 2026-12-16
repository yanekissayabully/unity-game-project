using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// One end of a portal pair. Whoever walks in (player or clone) comes out of the partner
    /// with the same speed. A short cooldown stops the character from bouncing back at once.
    /// </summary>
    [RequireComponent(typeof(BoxCollider2D))]
    public class Portal : MonoBehaviour
    {
        private const float Cooldown = 0.4f;

        [SerializeField] private Portal _partner;
        [SerializeField] private Color _color = new Color(0.3f, 0.9f, 1f, 1f);

        private SpriteRenderer _visual;

        public Color PortalColor => _color;

        private void Awake()
        {
            BoxCollider2D box = GetComponent<BoxCollider2D>();
            box.isTrigger = true;
            box.size = new Vector2(0.7f, 1.5f);

            GameObject visual = new GameObject("PortalVisual");
            visual.transform.SetParent(transform, false);
            visual.transform.localScale = new Vector3(0.55f, 1.5f, 1f);
            _visual = visual.AddComponent<SpriteRenderer>();
            _visual.sprite = PixelSprites.White;
            _visual.color = _color;
            _visual.sortingOrder = 5;
        }

        private void Update()
        {
            float pulse = 0.6f + 0.4f * Mathf.Sin(Time.time * 6f + transform.position.x);
            _visual.color = new Color(_color.r, _color.g, _color.b, pulse);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            PlayerMotor motor = other.GetComponent<PlayerMotor>();
            if (motor == null || _partner == null || Time.fixedTime < motor.PortalReadyTime)
            {
                return;
            }

            motor.PortalReadyTime = Time.fixedTime + Cooldown;
            Fx.Burst(transform.position, _color, 14, 5f, 0.4f, 0.12f);
            motor.Teleport(_partner.transform.position);
            Fx.Burst(_partner.transform.position, _partner._color, 14, 5f, 0.4f, 0.12f);
        }
    }
}
