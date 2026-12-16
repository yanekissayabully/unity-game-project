using System.Collections.Generic;
using UnityEngine;

namespace RewindHeist
{
    /// <summary>
    /// Small particle system made of sprites. Other scripts call the static methods
    /// (Burst, Dust, Ghost, Confetti), this class moves and fades the particles.
    /// It uses unscaled time, so it also works while the result screen pauses the game.
    /// </summary>
    public class Fx : MonoBehaviour
    {
        private class Particle
        {
            public Transform Transform;
            public SpriteRenderer Renderer;
            public Vector2 Velocity;
            public float Gravity;
            public float Life;
            public float MaxLife;
            public float Size;
            public Color Color;
            public float Spin;
        }

        private const int SortingOrder = 15;

        private static Fx _instance;

        private readonly List<Particle> _live = new List<Particle>();
        private readonly Stack<Particle> _pool = new Stack<Particle>();

        private static Fx Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = new GameObject("Fx").AddComponent<Fx>();
                }

                return _instance;
            }
        }

        /// <summary>Particles fly out in all directions and fade away.</summary>
        public static void Burst(Vector3 position, Color color, int count, float speed, float life, float size = 0.14f,
            float gravity = 0f)
        {
            for (int i = 0; i < count; i++)
            {
                float angle = Random.Range(0f, Mathf.PI * 2f);
                float s = speed * Random.Range(0.4f, 1f);
                Vector2 velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * s;
                Instance.Spawn(position, velocity, color, life * Random.Range(0.7f, 1.2f), size * Random.Range(0.6f, 1.2f), gravity);
            }
        }

        /// <summary>A few grey puffs, used for jumping, landing and running.</summary>
        public static void Dust(Vector3 position, int count, float strength = 1f)
        {
            Color color = new Color(0.8f, 0.85f, 0.95f, 0.7f);
            for (int i = 0; i < count; i++)
            {
                Vector2 velocity = new Vector2(Random.Range(-1.6f, 1.6f) * strength, Random.Range(0.2f, 1.2f) * strength);
                Instance.Spawn(position + new Vector3(Random.Range(-0.2f, 0.2f), 0f, 0f), velocity, color,
                    Random.Range(0.25f, 0.45f), Random.Range(0.1f, 0.2f), 0f);
            }
        }

        /// <summary>Colourful pieces that fall down, used when a level is won.</summary>
        public static void Confetti(Vector3 position)
        {
            Color[] colors =
            {
                new Color(1f, 0.82f, 0.25f), new Color(0.4f, 0.9f, 1f), new Color(1f, 0.4f, 0.7f),
                new Color(0.6f, 1f, 0.5f), new Color(0.8f, 0.6f, 1f)
            };

            for (int i = 0; i < 70; i++)
            {
                float angle = Random.Range(0.3f, Mathf.PI - 0.3f);
                float speed = Random.Range(4f, 10f);
                Vector2 velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * speed;
                Instance.Spawn(position, velocity, colors[Random.Range(0, colors.Length)], Random.Range(1.2f, 2f),
                    Random.Range(0.12f, 0.22f), -14f);
            }
        }

        /// <summary>A fading copy of a sprite, used as a trail behind clones.</summary>
        public static void Ghost(Sprite sprite, Vector3 position, Vector3 scale, bool flipX, Color color, float life, int sortingOrder)
        {
            Instance.SpawnGhost(sprite, position, scale, flipX, color, life, sortingOrder);
        }

        private Particle Take()
        {
            Particle particle;
            if (_pool.Count > 0)
            {
                particle = _pool.Pop();
                particle.Transform.gameObject.SetActive(true);
            }
            else
            {
                GameObject go = new GameObject("P");
                go.transform.SetParent(transform, false);
                particle = new Particle
                {
                    Transform = go.transform,
                    Renderer = go.AddComponent<SpriteRenderer>()
                };
            }

            particle.Renderer.sprite = PixelSprites.White;
            particle.Renderer.sortingOrder = SortingOrder;
            particle.Spin = 0f;
            _live.Add(particle);
            return particle;
        }

        private void Spawn(Vector3 position, Vector2 velocity, Color color, float life, float size, float gravity)
        {
            Particle particle = Take();
            particle.Transform.position = position;
            particle.Transform.rotation = Quaternion.Euler(0f, 0f, Random.Range(0f, 90f));
            particle.Velocity = velocity;
            particle.Gravity = gravity;
            particle.Life = life;
            particle.MaxLife = life;
            particle.Size = size;
            particle.Color = color;
            particle.Spin = Random.Range(-360f, 360f);
            particle.Transform.localScale = new Vector3(size, size, 1f);
            particle.Renderer.color = color;
        }

        private void SpawnGhost(Sprite sprite, Vector3 position, Vector3 scale, bool flipX, Color color, float life, int sortingOrder)
        {
            Particle particle = Take();
            particle.Renderer.sprite = sprite;
            particle.Renderer.flipX = flipX;
            particle.Renderer.sortingOrder = sortingOrder;
            particle.Transform.position = position;
            particle.Transform.rotation = Quaternion.identity;
            particle.Transform.localScale = scale;
            particle.Velocity = Vector2.zero;
            particle.Gravity = 0f;
            particle.Life = life;
            particle.MaxLife = life;
            particle.Size = -1f;
            particle.Color = color;
            particle.Spin = 0f;
            particle.Renderer.color = color;
        }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            for (int i = _live.Count - 1; i >= 0; i--)
            {
                Particle p = _live[i];
                p.Life -= dt;
                if (p.Life <= 0f)
                {
                    p.Renderer.flipX = false;
                    p.Transform.gameObject.SetActive(false);
                    _pool.Push(p);
                    _live.RemoveAt(i);
                    continue;
                }

                float t = p.Life / p.MaxLife;
                p.Velocity.y += p.Gravity * dt;
                p.Transform.position += (Vector3)(p.Velocity * dt);
                Color c = p.Color;
                c.a *= t;
                p.Renderer.color = c;

                if (p.Size > 0f)
                {
                    float s = p.Size * (0.4f + 0.6f * t);
                    p.Transform.localScale = new Vector3(s, s, 1f);
                    p.Transform.Rotate(0f, 0f, p.Spin * dt);
                }
            }
        }
    }
}
