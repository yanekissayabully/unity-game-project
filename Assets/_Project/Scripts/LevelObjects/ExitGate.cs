using System;
using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// The exit. It works only for the live player and only when all required gems are taken.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class ExitGate : MonoBehaviour
    {
        public static event Action LevelCompleted;

        [SerializeField] private Gem[] _requiredGems;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponent<LivePlayer>() == null)
            {
                return;
            }

            foreach (Gem gem in _requiredGems)
            {
                if (!gem.IsCollected)
                {
                    return;
                }
            }

            LevelCompleted?.Invoke();
        }
    }
}
