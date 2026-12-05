using System;
using UnityEngine;

namespace RewindHeist
{
    public enum Sfx
    {
        Click,
        Jump,
        Plate,
        Gem,
        Rewind,
        Fail,
        Win
    }

    /// <summary>
    /// Plays all sound. Every sound effect and the music loop are generated from code at start,
    /// so the project needs no audio files. It lives through scene changes.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        private const int SampleRate = 22050;

        private static AudioManager _instance;

        private AudioSource _musicSource;
        private AudioSource _sfxSource;
        private AudioClip[] _clips;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Boot()
        {
            if (_instance != null)
            {
                return;
            }

            GameObject host = new GameObject("AudioManager");
            DontDestroyOnLoad(host);
            _instance = host.AddComponent<AudioManager>();
        }

        public static void Play(Sfx sfx)
        {
            if (_instance != null)
            {
                _instance.PlayClip(sfx);
            }
        }

        /// <summary>Call after the music or sfx volume setting changed.</summary>
        public static void RefreshVolumes()
        {
            if (_instance != null)
            {
                _instance._musicSource.volume = 0.35f * GameSettings.MusicVolume;
            }
        }

        private void Awake()
        {
            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.playOnAwake = false;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;

            BuildClips();
            GameSettings.Apply();
            RefreshVolumes();

            _musicSource.clip = BuildMusic();
            _musicSource.Play();
        }

        private void OnEnable()
        {
            GameEvents.Jumped += OnJumped;
            GameEvents.GemCollected += OnGem;
            GameEvents.PlateChanged += OnPlate;
            GameEvents.Rewound += OnRewound;
            GameEvents.PlayerFailed += OnFailed;
            GameEvents.LevelWon += OnWon;
        }

        private void OnDisable()
        {
            GameEvents.Jumped -= OnJumped;
            GameEvents.GemCollected -= OnGem;
            GameEvents.PlateChanged -= OnPlate;
            GameEvents.Rewound -= OnRewound;
            GameEvents.PlayerFailed -= OnFailed;
            GameEvents.LevelWon -= OnWon;
        }

        private void OnJumped() { PlayClip(Sfx.Jump); }
        private void OnGem() { PlayClip(Sfx.Gem); }
        private void OnPlate(bool active) { PlayClip(Sfx.Plate); }
        private void OnRewound() { PlayClip(Sfx.Rewind); }
        private void OnFailed() { PlayClip(Sfx.Fail); }
        private void OnWon() { PlayClip(Sfx.Win); }

        private void PlayClip(Sfx sfx)
        {
            if (_clips == null)
            {
                return;
            }

            _sfxSource.PlayOneShot(_clips[(int)sfx], GameSettings.SfxVolume);
        }

        private void BuildClips()
        {
            _clips = new AudioClip[Enum.GetValues(typeof(Sfx)).Length];
            _clips[(int)Sfx.Click] = MakeClip("click", Sweep(0.05f, 900f, 900f, Wave.Square, 0.25f));
            _clips[(int)Sfx.Jump] = MakeClip("jump", Sweep(0.16f, 260f, 640f, Wave.Square, 0.22f));
            _clips[(int)Sfx.Plate] = MakeClip("plate", Sweep(0.09f, 330f, 250f, Wave.Square, 0.25f));
            _clips[(int)Sfx.Gem] = MakeClip("gem", Join(Sweep(0.07f, 880f, 880f, Wave.Square, 0.22f), Sweep(0.12f, 1320f, 1320f, Wave.Square, 0.22f)));
            _clips[(int)Sfx.Rewind] = MakeClip("rewind", Sweep(0.4f, 900f, 120f, Wave.Saw, 0.25f));
            _clips[(int)Sfx.Fail] = MakeClip("fail", Join(Sweep(0.12f, 200f, 120f, Wave.Noise, 0.3f), Sweep(0.3f, 180f, 50f, Wave.Saw, 0.3f)));
            _clips[(int)Sfx.Win] = MakeClip("win", Join(
                Sweep(0.1f, 523f, 523f, Wave.Square, 0.22f),
                Sweep(0.1f, 659f, 659f, Wave.Square, 0.22f),
                Sweep(0.1f, 784f, 784f, Wave.Square, 0.22f),
                Sweep(0.3f, 1047f, 1047f, Wave.Square, 0.22f)));
        }

        private enum Wave
        {
            Square,
            Saw,
            Noise
        }

        private static AudioClip MakeClip(string clipName, float[] samples)
        {
            AudioClip clip = AudioClip.Create(clipName, samples.Length, 1, SampleRate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        private static float[] Join(params float[][] parts)
        {
            int length = 0;
            foreach (float[] part in parts)
            {
                length += part.Length;
            }

            float[] result = new float[length];
            int offset = 0;
            foreach (float[] part in parts)
            {
                Array.Copy(part, 0, result, offset, part.Length);
                offset += part.Length;
            }

            return result;
        }

        /// <summary>One tone that slides from startFreq to endFreq and fades out.</summary>
        private static float[] Sweep(float duration, float startFreq, float endFreq, Wave wave, float volume)
        {
            int count = Mathf.Max(1, (int)(duration * SampleRate));
            float[] data = new float[count];
            float phase = 0f;
            System.Random random = new System.Random(7);

            for (int i = 0; i < count; i++)
            {
                float t = i / (float)count;
                float freq = Mathf.Lerp(startFreq, endFreq, t);
                phase += freq / SampleRate;
                phase -= Mathf.Floor(phase);

                float value;
                switch (wave)
                {
                    case Wave.Saw:
                        value = phase * 2f - 1f;
                        break;
                    case Wave.Noise:
                        value = (float)(random.NextDouble() * 2.0 - 1.0);
                        break;
                    default:
                        value = phase < 0.5f ? 1f : -1f;
                        break;
                }

                float envelope = 1f - t;
                data[i] = value * envelope * volume;
            }

            return data;
        }

        /// <summary>A short looping chiptune: a bass line and a minor arpeggio.</summary>
        private static AudioClip BuildMusic()
        {
            const float beat = 0.25f;
            const int beats = 32;
            float[] buffer = new float[(int)(beat * beats * SampleRate)];

            float[] bass = { 55f, 55f, 65.4f, 49f };
            float[] lead = { 220f, 261.6f, 329.6f, 261.6f, 220f, 261.6f, 392f, 329.6f };

            for (int i = 0; i < beats; i++)
            {
                if (i % 2 == 0)
                {
                    float bassFreq = bass[(i / 8) % bass.Length];
                    AddNote(buffer, i * beat, beat * 1.6f, bassFreq, 0.22f);
                }

                float leadFreq = lead[i % lead.Length] * (((i / 8) % 4 == 2) ? 1.2f : 1f);
                AddNote(buffer, i * beat, beat * 0.8f, leadFreq, 0.12f);
            }

            return MakeClip("music", buffer);
        }

        private static void AddNote(float[] buffer, float start, float duration, float freq, float volume)
        {
            int startIndex = (int)(start * SampleRate);
            int count = (int)(duration * SampleRate);
            float phase = 0f;

            for (int i = 0; i < count && startIndex + i < buffer.Length; i++)
            {
                phase += freq / SampleRate;
                phase -= Mathf.Floor(phase);
                float value = phase < 0.5f ? 1f : -1f;
                float envelope = 1f - i / (float)count;
                buffer[startIndex + i] += value * envelope * volume;
            }
        }
    }
}
