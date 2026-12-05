using System;

namespace RewindHeist
{
    /// <summary>
    /// Small event hub. Gameplay scripts raise events, audio and camera effects listen.
    /// </summary>
    public static class GameEvents
    {
        public static event Action Jumped;
        public static event Action GemCollected;
        public static event Action<bool> PlateChanged;
        public static event Action Rewound;
        public static event Action PlayerFailed;
        public static event Action LevelWon;

        public static void RaiseJumped() { Jumped?.Invoke(); }
        public static void RaiseGemCollected() { GemCollected?.Invoke(); }
        public static void RaisePlateChanged(bool active) { PlateChanged?.Invoke(active); }
        public static void RaiseRewound() { Rewound?.Invoke(); }
        public static void RaisePlayerFailed() { PlayerFailed?.Invoke(); }
        public static void RaiseLevelWon() { LevelWon?.Invoke(); }
    }
}
