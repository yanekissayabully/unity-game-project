using System.Collections.Generic;
using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// Replays a recorded list of InputFrame through its own PlayerMotor.
    /// When the recording ends the clone keeps standing still.
    /// </summary>
    [RequireComponent(typeof(PlayerMotor))]
    public class CloneReplayer : MonoBehaviour
    {
        private PlayerMotor _motor;
        private IReadOnlyList<InputFrame> _frames;
        private int _index;
        private bool _running;
        private SpriteRenderer _renderer;
        private float _trailTimer;

        private void Awake()
        {
            _motor = GetComponent<PlayerMotor>();
            _renderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (!_running || _renderer == null || _renderer.sprite == null)
            {
                return;
            }

            _trailTimer -= Time.deltaTime;
            if (_trailTimer <= 0f && _motor.Velocity.sqrMagnitude > 4f)
            {
                _trailTimer = 0.05f;
                Color trail = SaveSystem.TrailColor;
                trail.a = 0.35f;
                Fx.Ghost(_renderer.sprite, transform.position, transform.lossyScale, _renderer.flipX,
                    trail, 0.3f, _renderer.sortingOrder - 1);
            }
        }

        public void Init(IReadOnlyList<InputFrame> frames)
        {
            _frames = frames;
        }

        public void Restart(Vector2 spawnPosition)
        {
            _motor.ResetTo(spawnPosition);
            _index = 0;
            _running = true;
        }

        private void FixedUpdate()
        {
            if (!_running || _frames == null)
            {
                return;
            }

            InputFrame frame = default;
            if (_index < _frames.Count)
            {
                frame = _frames[_index];
                _index++;
            }

            _motor.Simulate(frame);
        }
    }
}
