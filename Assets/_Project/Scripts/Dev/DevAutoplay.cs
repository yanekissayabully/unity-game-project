#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace RewindHeist
{
    /// <summary>
    /// Editor-only test bot. It plays the intended solution of every level by feeding inputs
    /// to the player, so a level that cannot be finished shows up in build_log.txt.
    /// Start it from the menu: Rewind Heist / Run Autoplay Test. It does not exist in the built game.
    /// </summary>
    [DefaultExecutionOrder(-100)]
    public class DevAutoplay : MonoBehaviour
    {
        public const string PrefKey = "rh_autoplay";

        private const float LevelTimeout = 120f;

        private enum Kind
        {
            MoveTo,
            Jump,
            Wait,
            WaitY,
            Rewind,
            GuardJump
        }

        private struct Step
        {
            public Kind Kind;
            public float Value;
            public float[] JumpXs;
        }

        private List<Step> _steps;
        private int _stepIndex;
        private int _waitFrames;
        private int _jumpsDone;
        private int _holdFrames;
        private float _levelTime;
        private float _lastGuardX;
        private int _level;
        private bool _levelDone;
        private LivePlayer _player;
        private TimeLoopManager _loop;
        private Guard _guard;
        private Laser[] _blinkLasers;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Boot()
        {
            if (!EditorPrefs.GetBool(PrefKey, false))
            {
                return;
            }

            GameObject host = new GameObject("DevAutoplay");
            DontDestroyOnLoad(host);
            host.AddComponent<DevAutoplay>();
        }

        private void OnEnable()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
            ExitGate.LevelCompleted += OnLevelCompleted;
            InitLevel(SceneManager.GetActiveScene());
        }

        private void OnDisable()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            ExitGate.LevelCompleted -= OnLevelCompleted;
            PlayerInputReader.TestOverride = null;
        }

        private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            InitLevel(scene);
        }

        private void InitLevel(Scene scene)
        {
            _steps = null;
            PlayerInputReader.TestOverride = null;
            if (!scene.name.StartsWith("Level_"))
            {
                return;
            }

            _level = int.Parse(scene.name.Substring(6)) - 1;
            _steps = Solution(_level);
            _stepIndex = 0;
            _waitFrames = 0;
            _jumpsDone = 0;
            _holdFrames = 0;
            _levelTime = 0f;
            _levelDone = false;
            _player = FindAnyObjectByType<LivePlayer>();
            _loop = FindAnyObjectByType<TimeLoopManager>();
            _guard = FindAnyObjectByType<Guard>();
            List<Laser> blinking = new List<Laser>();
            foreach (Laser laser in FindObjectsByType<Laser>())
            {
                if (laser.IsBlinking)
                {
                    blinking.Add(laser);
                }
            }

            _blinkLasers = blinking.ToArray();
            Time.timeScale = 1f;
        }

        private void OnLevelCompleted()
        {
            if (_levelDone)
            {
                return;
            }

            _levelDone = true;
            Report("Level_" + (_level + 1).ToString("00") + " PASSED in " + _levelTime.ToString("0.0") + "s");
            Next();
        }

        private void Next()
        {
            PlayerInputReader.TestOverride = null;
            Time.timeScale = 1f;
            if (_level + 1 < LevelCatalog.Count)
            {
                SceneManager.LoadScene(LevelCatalog.SceneName(_level + 1));
            }
            else
            {
                Finish();
            }
        }

        private void Finish()
        {
            Report("AUTOPLAY FINISHED");
            EditorPrefs.SetBool(PrefKey, false);
            SaveSystem.ResetProgress();
            EditorApplication.isPlaying = false;
        }

        private static void Report(string message)
        {
            Debug.Log("[Autoplay] " + message);
            File.AppendAllText("build_log.txt", System.DateTime.Now.ToString("HH:mm:ss") + "  AUTOPLAY " + message + "\n");
        }

        private void FixedUpdate()
        {
            if (_steps == null || _levelDone || _player == null)
            {
                return;
            }

            _levelTime += Time.fixedDeltaTime;
            if (_levelTime > LevelTimeout)
            {
                _levelDone = true;
                Report("Level_" + (_level + 1).ToString("00") + " FAILED (timeout at step " + _stepIndex + ")");
                Next();
                return;
            }

            if (_stepIndex >= _steps.Count)
            {
                PlayerInputReader.TestOverride = new InputFrame(0f, false, false);
                return;
            }

            Vector2 position = _player.transform.position;
            float move = 0f;
            bool press = false;
            Step step = _steps[_stepIndex];
            bool done = false;

            switch (step.Kind)
            {
                case Kind.MoveTo:
                    float delta = step.Value - position.x;
                    if (Mathf.Abs(delta) <= 0.12f)
                    {
                        done = true;
                    }
                    else
                    {
                        move = Mathf.Sign(delta);
                    }

                    // stop in front of a blinking laser until it stays off long enough to cross
                    foreach (Laser laser in _blinkLasers)
                    {
                        float ahead = (laser.transform.position.x - position.x) * Mathf.Sign(delta);
                        if (ahead > 0.95f && ahead < 1.7f && !laser.SafeFor(0.8f))
                        {
                            move = 0f;
                        }
                    }

                    if (step.JumpXs != null && _jumpsDone < step.JumpXs.Length && position.x >= step.JumpXs[_jumpsDone])
                    {
                        press = true;
                        _jumpsDone++;
                    }

                    break;
                case Kind.Jump:
                    press = true;
                    done = true;
                    break;
                case Kind.Wait:
                    _waitFrames++;
                    done = _waitFrames >= (int)step.Value;
                    break;
                case Kind.WaitY:
                    done = position.y >= step.Value;
                    break;
                case Kind.Rewind:
                    _loop.RewindToNextLoop();
                    done = true;
                    break;
                case Kind.GuardJump:
                    if (_guard != null)
                    {
                        float guardX = _guard.transform.position.x;
                        bool movingLeft = guardX < _lastGuardX;
                        _lastGuardX = guardX;
                        if (movingLeft && guardX > _guard.MinX + 0.1f && guardX < _guard.MinX + 0.7f)
                        {
                            press = true;
                            move = 1f;
                            done = true;
                        }
                    }

                    break;
            }

            if (press)
            {
                _holdFrames = 40;
            }

            bool held = _holdFrames > 0;
            if (_holdFrames > 0)
            {
                _holdFrames--;
            }

            PlayerInputReader.TestOverride = new InputFrame(move, press, held);

            if (done)
            {
                _stepIndex++;
                _waitFrames = 0;
                _jumpsDone = 0;
            }
        }

        // ------------------------------------------------------------ solutions

        private static Step MoveTo(float x, params float[] jumpXs)
        {
            return new Step { Kind = Kind.MoveTo, Value = x, JumpXs = jumpXs.Length > 0 ? jumpXs : null };
        }

        private static Step Jump() { return new Step { Kind = Kind.Jump }; }
        private static Step Wait(int frames) { return new Step { Kind = Kind.Wait, Value = frames }; }
        private static Step WaitY(float y) { return new Step { Kind = Kind.WaitY, Value = y }; }
        private static Step Rewind() { return new Step { Kind = Kind.Rewind }; }
        private static Step GuardJump() { return new Step { Kind = Kind.GuardJump }; }

        private static List<Step> Solution(int level)
        {
            switch (level)
            {
                case 0:
                    return new List<Step> { MoveTo(5.5f), Wait(10), Rewind(), Wait(3), MoveTo(19.5f) };
                case 1:
                    return new List<Step>
                    {
                        MoveTo(5.5f), Wait(10), Rewind(), Wait(3),
                        MoveTo(9.5f, 6.2f), Wait(10), Rewind(), Wait(3),
                        MoveTo(21.5f)
                    };
                case 2:
                    return new List<Step>
                    {
                        MoveTo(6.5f, 3.0f), Wait(10), Rewind(), Wait(3),
                        MoveTo(16.5f, 12.2f), MoveTo(21.5f)
                    };
                case 3:
                    return new List<Step>
                    {
                        MoveTo(5.5f), Wait(10), Rewind(), Wait(3),
                        MoveTo(13.5f), Wait(10), Rewind(), Wait(3),
                        MoveTo(21.5f)
                    };
                case 4:
                    return new List<Step>
                    {
                        MoveTo(3.5f), Wait(10), Rewind(), Wait(3),
                        MoveTo(12.5f), Wait(20), Rewind(), Wait(3),
                        MoveTo(21.5f, 4.0f, 6.9f)
                    };
                case 6:
                    return new List<Step>
                    {
                        MoveTo(16.5f), Wait(10), Rewind(), Wait(3),
                        MoveTo(22.5f)
                    };
                case 7:
                    return new List<Step>
                    {
                        MoveTo(3.9f), WaitY(8.5f), MoveTo(8.5f), Wait(10), Rewind(), Wait(3),
                        MoveTo(15.4f), WaitY(8.5f), MoveTo(19.5f), Wait(10), Rewind(), Wait(3),
                        MoveTo(15.4f), WaitY(8.5f), MoveTo(17.5f), MoveTo(22.5f)
                    };
                case 8:
                    return new List<Step>
                    {
                        MoveTo(10.5f, 3.6f, 7.0f), Wait(10), Rewind(), Wait(3),
                        MoveTo(7.5f, 3.6f), Wait(10), Rewind(), Wait(3),
                        MoveTo(4.5f), Wait(10), Rewind(), Wait(3),
                        MoveTo(16.5f), GuardJump(), MoveTo(22.5f)
                    };
                case 9:
                    return new List<Step>
                    {
                        MoveTo(18.5f), Wait(10), Rewind(), Wait(3),
                        MoveTo(6.4f), WaitY(8.5f), MoveTo(10.5f), Wait(10), Rewind(), Wait(3),
                        MoveTo(3.5f), Wait(10), Rewind(), Wait(3),
                        MoveTo(22.5f)
                    };
                default:
                    return new List<Step>
                    {
                        MoveTo(5.0f), Jump(), Wait(14), Jump(), WaitY(6.8f), MoveTo(8.5f), Wait(10), Rewind(), Wait(3),
                        MoveTo(4.5f), Wait(10), Rewind(), Wait(3),
                        MoveTo(16.5f), GuardJump(), MoveTo(22.5f)
                    };
            }
        }
    }
}
#endif
