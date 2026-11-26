using UnityEngine;
using UnityEngine.UI;

namespace RewindHeist
{
    /// <summary>
    /// Shows how many clones are used and how much time is left in the current loop.
    /// </summary>
    public class HudDisplay : MonoBehaviour
    {
        private const float LowTimeSeconds = 5f;

        [SerializeField] private TimeLoopManager _loopManager;
        [SerializeField] private Text _clonesText;
        [SerializeField] private Text _timeText;
        [SerializeField] private Color _normalColor = Color.white;
        [SerializeField] private Color _lowTimeColor = new Color(1f, 0.35f, 0.35f);

        private void Update()
        {
            _clonesText.text = $"CLONES {_loopManager.CloneCount}/{_loopManager.MaxClones}";

            float timeLeft = _loopManager.LoopTimeLeft;
            _timeText.text = $"TIME {timeLeft:0.0}";
            _timeText.color = timeLeft < LowTimeSeconds ? _lowTimeColor : _normalColor;
        }
    }
}
