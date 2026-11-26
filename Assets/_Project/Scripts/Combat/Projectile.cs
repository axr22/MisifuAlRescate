using UnityEngine;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.Combat
{
    /// <summary>
    /// Proyectil genérico: rayo de la Ray Gun (recto) o piedra de los Cholos (con gravedad/parábola).
    /// Viaja de forma continua hasta impactar o salir de la pantalla, sin desaparecer a mitad de trayectoria.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private int damage = 1;
        [SerializeField] private float maxSafetyLifetime = 12f;
        [SerializeField] private float offscreenMargin = 0.35f;
        [SerializeField] private string targetTag = "Enemy";
        [SerializeField] private float knockback = 4f;
        [SerializeField] private GameObject impactParticlesPrefab;

        private Rigidbody2D _rb;
        private GameObject _owner;
        private bool _consumed;
        private float _spawnTime;
        private bool _hasEnteredScreen;

        // Unity 6 renombró velocity → linearVelocity; esto mantiene compatibilidad con 2022.3 LTS
        private Vector2 Velocity
        {
#if UNITY_6000_0_OR_NEWER
            get => _rb.linearVelocity;
            set => _rb.linearVelocity = value;
#else
            get => _rb.velocity;
            set => _rb.velocity = value;
#endif
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _spawnTime = Time.time;
        }

        /// <summary>Lanza el proyectil. gravityScale = 0 para rayo recto, &gt; 0 para piedra parabólica.</summary>
        public void Launch(Vector2 velocity, string hitTag, int dmg, float gravityScale = 0f, GameObject owner = null)
        {
            targetTag = hitTag;
            damage = dmg;
            _owner = owner;
            _spawnTime = Time.time;
            _rb.gravityScale = gravityScale;
            Velocity = velocity;

            if (velocity.x < 0f)
            {
                Vector3 s = transform.localScale;
                s.x = -Mathf.Abs(s.x);
                transform.localScale = s;
            }
        }

        private void Update()
        {
            if (_consumed) return;

            // Las piedras giran en el aire para que su trayectoria se lea mejor
            if (_rb.gravityScale > 0f)
                transform.Rotate(0f, 0f, -540f * Time.deltaTime);

            // Límite de seguridad muy holgado para evitar fugas si no hay cámara
            if (Time.time - _spawnTime >= maxSafetyLifetime)
            {
                Destroy(gameObject);
                return;
            }

            // Destruir solo cuando sale fuera de la pantalla (después de haber sido lanzado)
            Camera cam = Camera.main;
            if (cam != null && Time.time - _spawnTime > 0.25f)
            {
                Vector3 vp = cam.WorldToViewportPoint(transform.position);
                bool inside = vp.x >= -offscreenMargin && vp.x <= 1f + offscreenMargin
                              && vp.y >= -offscreenMargin && vp.y <= 1f + offscreenMargin;
                if (inside)
                    _hasEnteredScreen = true;
                else if (_hasEnteredScreen || Time.time - _spawnTime > 1.2f)
                    Destroy(gameObject);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_consumed || other == null) return;

            // Nunca colisionar con quien lanzó el proyectil ni con otros proyectiles
            if (_owner != null && (other.gameObject == _owner || other.transform.IsChildOf(_owner.transform)))
                return;
            if (other.GetComponent<Projectile>() != null)
                return;

            if (other.CompareTag(targetTag))
            {
                IDamageable target = other.GetComponentInParent<IDamageable>();
                if (target != null && target.IsAlive)
                {
                    float dirX = Mathf.Sign(Velocity.x);
                    target.TakeDamage(damage, new Vector2(dirX * knockback, knockback * 0.4f), gameObject);
                }
                Impact();
            }
            else if (!other.isTrigger && other.GetComponentInParent<IDamageable>() == null)
            {
                // Ignora roces instantáneos durante los primeros 0.08s tras salir de la mano del lanzador
                if (Time.time - _spawnTime < 0.08f) return;
                Impact();
            }
        }

        public string TargetTag => targetTag;

        /// <summary>
        /// Devuelve el proyectil (p. ej. una piedra de Cholo desviada con el sable láser).
        /// </summary>
        public void Deflect(string newTargetTag = "Enemy")
        {
            targetTag = newTargetTag;
            _owner = null;
            Vector2 v = Velocity;
            Velocity = new Vector2(-v.x * 1.2f, Mathf.Abs(v.y) + 2f);
            Vector3 s = transform.localScale;
            s.x = -s.x;
            transform.localScale = s;
            RuntimeVfxFactory.Burst(transform.position, new Color(0.6f, 0.95f, 1f), 10, 4f, 0.25f, 0.25f);
        }

        private void Impact()
        {
            _consumed = true;
            if (impactParticlesPrefab != null)
                Instantiate(impactParticlesPrefab, transform.position, Quaternion.identity);
            else
                RuntimeVfxFactory.Burst(transform.position, new Color(1f, 0.9f, 0.6f), 8, 3f, 0.25f, 0.25f);
            Destroy(gameObject);
        }
    }
}
