using UnityEngine;
using MisifuAlRescate.Combat;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.Player
{
    /// <summary>
    /// Trozo de madera que queda en el lugar de Misifu tras el dash de sustitución (estilo Naruto):
    /// aparece con un "pop", da un pequeño salto girando, cae al suelo y se desvanece.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class TroncoDecoy : MonoBehaviour
    {
        [SerializeField] private float lifetime = 1.4f;
        [SerializeField] private float fadeTime = 0.45f;
        [SerializeField] private float popUpVelocity = 3.5f;
        [SerializeField] private float gravity = 22f;
        [SerializeField] private float maxDropDistance = 6f;

        private SpriteRenderer _sr;
        private Vector3 _baseScale;
        private Color _baseColor;
        private float _spawnTime;
        private float _velocityY;
        private float _floorY = float.NegativeInfinity;
        private float _spinSpeed = -90f;
        private bool _landed;
        private bool _initialized;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _baseScale = transform.localScale;
            _baseColor = _sr.color;
            _spawnTime = Time.time;
            _velocityY = popUpVelocity;
        }

        public void Initialize(LayerMask groundMask, int facing)
        {
            _initialized = true;
            _spinSpeed = -facing * 90f;

            ContactFilter2D filter = new ContactFilter2D { useTriggers = false };
            filter.SetLayerMask(groundMask);
            RaycastHit2D[] hits = new RaycastHit2D[6];
            int count = Physics2D.Raycast(transform.position, Vector2.down, filter, hits, maxDropDistance);

            float halfHeight = _sr.bounds.extents.y;
            float best = float.NegativeInfinity;
            for (int i = 0; i < count; i++)
            {
                if (hits[i].collider == null || hits[i].collider.GetComponentInParent<IDamageable>() != null) continue;
                best = Mathf.Max(best, hits[i].point.y + halfHeight);
            }
            _floorY = best > float.NegativeInfinity ? best : transform.position.y - maxDropDistance;
        }

        private void Update()
        {
            if (!_initialized) Initialize(Physics2D.DefaultRaycastLayers, 1);

            float age = Time.time - _spawnTime;
            float dt = Time.deltaTime;

            // Pop de aparición
            float pop = age < 0.12f
                ? Mathf.Lerp(0.5f, 1.15f, age / 0.12f)
                : Mathf.Lerp(1.15f, 1f, Mathf.Clamp01((age - 0.12f) / 0.1f));
            transform.localScale = _baseScale * pop;

            // Salto y caída con giro
            if (!_landed)
            {
                _velocityY -= gravity * dt;
                Vector3 pos = transform.position;
                pos.y += _velocityY * dt;
                transform.Rotate(0f, 0f, _spinSpeed * dt);

                if (pos.y <= _floorY)
                {
                    pos.y = _floorY;
                    _landed = true;
                    transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Round(transform.eulerAngles.z / 180f) * 180f);
                    RuntimeVfxFactory.Burst(pos + Vector3.down * 0.3f, new Color(0.8f, 0.72f, 0.6f, 0.7f), 6, 1.5f, 0.3f, 0.3f);
                }
                transform.position = pos;
            }

            // Desvanecer y destruir
            float fadeStart = lifetime - fadeTime;
            if (age > fadeStart)
            {
                Color c = _baseColor;
                c.a = Mathf.Clamp01(1f - (age - fadeStart) / fadeTime);
                _sr.color = c;
            }
            if (age >= lifetime) Destroy(gameObject);
        }
    }
}
