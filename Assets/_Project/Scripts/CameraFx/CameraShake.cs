using UnityEngine;

namespace RewindHeist
{
    /// <summary>Shakes the camera for a moment when the player is caught. Can be turned off in settings.</summary>
    public class CameraShake : MonoBehaviour
    {
        [SerializeField] private float _duration = 0.3f;
        [SerializeField] private float _strength = 0.25f;

        private Vector3 _basePosition;
        private float _timer;

        private void Awake()
        {
            _basePosition = transform.position;
        }

        private void OnEnable()
        {
            GameEvents.PlayerFailed += StartShake;
        }

        private void OnDisable()
        {
            GameEvents.PlayerFailed -= StartShake;
        }

        private void StartShake()
        {
            if (GameSettings.ScreenShake)
            {
                _timer = _duration;
            }
        }

        private void LateUpdate()
        {
            if (_timer > 0f)
            {
                _timer -= Time.unscaledDeltaTime;
                float power = _strength * Mathf.Clamp01(_timer / _duration);
                Vector2 offset = Random.insideUnitCircle * power;
                transform.position = _basePosition + new Vector3(offset.x, offset.y, 0f);
            }
            else
            {
                transform.position = _basePosition;
            }
        }
    }
}
