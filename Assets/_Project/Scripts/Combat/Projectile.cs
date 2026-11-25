using UnityEngine;

namespace MisifuAlRescate.Combat
{
    /// <summary>
    /// Proyectil genérico: rayo de la Ray Gun (recto) o piedra de los Cholos (con gravedad/parábola).
    /// Requiere Rigidbody2D + Collider2D en modo Trigger.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class Projectile : MonoBehaviour
    {
        [SerializeField] private int damage = 1;
        [SerializeField] private float lifetime = 3f;
        [SerializeField] private string targetTag = "Enemy";
        [SerializeField] private float knockback = 4f;
        [SerializeField] private GameObject impactParticlesPrefab;

        private Rigidbody2D _rb;
        private bool _consumed;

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
        }

        /// <summary>Lanza el proyectil. gravityScale = 0 para rayo recto, &gt; 0 para piedra parabólica.</summary>
        public void Launch(Vector2 velocity, string hitTag, int dmg, float gravityScale = 0f)
        {
            targetTag = hitTag;
            damage = dmg;
            _rb.gravityScale = gravityScale;
            Velocity = velocity;
            if (velocity.x < 0f)
            {
                Vector3 s = transform.localScale;
                s.x = -Mathf.Abs(s.x);
                transform.localScale = s;
            }
            Destroy(gameObject, lifetime);
        }

        private void Update()
        {
            // Las piedras giran en el aire para que su trayectoria se lea mejor
            if (_rb.gravityScale > 0f)
                transform.Rotate(0f, 0f, -540f * Time.deltaTime);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_consumed) return;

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
            else if (other.CompareTag("Ground") && !other.isTrigger)
            {
                Impact();
            }
        }

        private void Impact()
        {
            _consumed = true;
            if (impactParticlesPrefab != null)
                Instantiate(impactParticlesPrefab, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
