using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;

namespace RewindHeist
{
    /// <summary>
    /// Makes a level feel alive: a faint skyline and floating dust behind the walls,
    /// and soft glows on gems, plates, lasers, jump pads and the exit.
    /// It creates itself in every level scene, nothing has to be placed by hand.
    /// </summary>
    public class LevelAmbience : MonoBehaviour
    {
        private const int Motes = 48;

        private struct Glow
        {
            public Light2D Light;
            public System.Func<bool> Visible;
            public System.Func<Color> Color;
        }

        private readonly List<Glow> _glows = new List<Glow>();
        private Transform[] _mote;
        private float[] _speed;
        private float[] _phase;
        private SpriteRenderer[] _moteRenderer;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void Boot()
        {
            SceneManager.sceneLoaded += OnSceneLoaded;
        }

        private static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
        {
            if (scene.name.StartsWith("Level_") && FindAnyObjectByType<LevelAmbience>() == null)
            {
                new GameObject("LevelAmbience").AddComponent<LevelAmbience>();
            }
        }

        private void Start()
        {
            Camera camera = Camera.main;
            Color background = camera != null ? camera.backgroundColor : new Color(0.06f, 0.06f, 0.12f);

            BuildSkyline(background);
            BuildMotes();
            BuildGlows();
        }

        private void BuildSkyline(Color background)
        {
            Random.State old = Random.state;
            Random.InitState(SceneManager.GetActiveScene().buildIndex * 31 + 5);
            BuildLayer(background, 1.25f, -32, 7, 3.4f, 4.5f, 9f);
            BuildLayer(background, 1.7f, -30, 9, 1.4f, 2.6f, 7f);
            Random.state = old;
        }

        private void BuildLayer(Color background, float brightness, int order, int count, float minWidth, float maxWidth, float maxHeight)
        {
            Color tint = new Color(background.r * brightness + 0.02f, background.g * brightness + 0.02f,
                background.b * brightness + 0.04f, 1f);
            float step = 24f / count;
            for (int i = 0; i < count; i++)
            {
                float width = Random.Range(minWidth, maxWidth);
                float height = Random.Range(2.5f, maxHeight);
                float x = step * (i + 0.5f) + Random.Range(-0.5f, 0.5f);
                GameObject tower = new GameObject("Skyline");
                tower.transform.SetParent(transform, false);
                tower.transform.position = new Vector3(x, 2f + height / 2f, 0f);
                tower.transform.localScale = new Vector3(width, height, 1f);
                SpriteRenderer r = tower.AddComponent<SpriteRenderer>();
                r.sprite = PixelSprites.White;
                r.color = tint;
                r.sortingOrder = order;
            }
        }

        private void BuildMotes()
        {
            _mote = new Transform[Motes];
            _speed = new float[Motes];
            _phase = new float[Motes];
            _moteRenderer = new SpriteRenderer[Motes];
            for (int i = 0; i < Motes; i++)
            {
                GameObject go = new GameObject("Mote");
                go.transform.SetParent(transform, false);
                float size = Random.Range(0.05f, 0.12f);
                go.transform.localScale = new Vector3(size, size, 1f);
                go.transform.position = new Vector3(Random.Range(1f, 23f), Random.Range(2f, 12f), 0f);
                SpriteRenderer r = go.AddComponent<SpriteRenderer>();
                r.sprite = PixelSprites.White;
                r.sortingOrder = -20;
                _mote[i] = go.transform;
                _moteRenderer[i] = r;
                _speed[i] = Random.Range(0.15f, 0.6f);
                _phase[i] = Random.Range(0f, 6.28f);
            }
        }

        private void BuildGlows()
        {
            foreach (Gem gem in FindObjectsByType<Gem>())
            {
                Gem g = gem;
                AddGlow(g.transform, new Color(1f, 0.85f, 0.3f), 3f, 2f, () => !g.IsCollected, null);
            }

            foreach (ExitGate gate in FindObjectsByType<ExitGate>())
            {
                AddGlow(gate.transform, new Color(0.4f, 1f, 0.6f), 4f, 1.6f, null, null);
            }

            foreach (PressurePlate plate in FindObjectsByType<PressurePlate>())
            {
                PressurePlate p = plate;
                AddGlow(p.transform, new Color(1f, 0.3f, 0.3f), 2f, 1.3f, null,
                    () => p.IsActive ? new Color(0.4f, 1f, 0.5f) : new Color(1f, 0.3f, 0.3f));
            }

            foreach (Laser laser in FindObjectsByType<Laser>())
            {
                Laser l = laser;
                AddGlow(l.transform, l.IsBlinking ? new Color(1f, 0.3f, 0.9f) : new Color(1f, 0.25f, 0.3f), 3.5f, 2f, () => l.IsOn, null);
            }

            foreach (Shard shard in FindObjectsByType<Shard>())
            {
                Shard s = shard;
                AddGlow(s.transform, new Color(0.4f, 1f, 0.95f), 2.6f, 1.8f, () => !s.IsCollected, null);
            }

            foreach (Portal portal in FindObjectsByType<Portal>())
            {
                AddGlow(portal.transform, portal.PortalColor, 3f, 1.8f, null, null);
            }

            foreach (Spikes spikes in FindObjectsByType<Spikes>())
            {
                AddGlow(spikes.transform, new Color(1f, 0.3f, 0.35f), 1.5f, 0.9f, null, null);
            }

            foreach (JumpPad pad in FindObjectsByType<JumpPad>())
            {
                AddGlow(pad.transform, new Color(1f, 0.6f, 0.15f), 2.8f, 1.6f, null, null);
            }
        }

        private void AddGlow(Transform target, Color color, float radius, float intensity, System.Func<bool> visible,
            System.Func<Color> colorFunction)
        {
            GameObject go = new GameObject("Glow");
            go.transform.SetParent(target, false);
            go.transform.localPosition = Vector3.zero;
            Light2D light = go.AddComponent<Light2D>();
            light.lightType = Light2D.LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.pointLightOuterRadius = radius;
            light.pointLightInnerRadius = 0f;
            _glows.Add(new Glow { Light = light, Visible = visible, Color = colorFunction });
        }

        private void Update()
        {
            float time = Time.time;
            for (int i = 0; i < Motes; i++)
            {
                Vector3 position = _mote[i].position;
                position.y += _speed[i] * Time.deltaTime;
                position.x += Mathf.Sin(time * 0.6f + _phase[i]) * 0.2f * Time.deltaTime;
                if (position.y > 12.3f)
                {
                    position.y = 2f;
                }

                _mote[i].position = position;
                float alpha = 0.15f + 0.3f * (0.5f + 0.5f * Mathf.Sin(time * 1.5f + _phase[i]));
                _moteRenderer[i].color = new Color(0.8f, 0.9f, 1f, alpha);
            }

            for (int i = 0; i < _glows.Count; i++)
            {
                Glow glow = _glows[i];
                if (glow.Light == null)
                {
                    continue;
                }

                if (glow.Visible != null)
                {
                    glow.Light.enabled = glow.Visible();
                }

                if (glow.Color != null)
                {
                    glow.Light.color = glow.Color();
                }
            }
        }
    }
}
