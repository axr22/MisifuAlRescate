using UnityEngine;

namespace MisifuAlRescate.Combat
{
    /// <summary>
    /// Contrato POO para toda entidad que recibe daño (Misifu, enemigos y jefe).
    /// </summary>
    public interface IDamageable
    {
        bool IsAlive { get; }
        void TakeDamage(int amount, Vector2 knockback, GameObject source);
    }

    /// <summary>
    /// Aplica daño por contacto o trigger (obstáculos, golpes de enemigos, piedras).
    /// </summary>
    public class DamageDealer : MonoBehaviour
    {
        [SerializeField] private int damage = 1;
        [SerializeField] private float knockbackForce = 6f;
        [SerializeField] private string targetTag = "Player";
        [SerializeField] private bool destroyOnHit;

        public int Damage => damage;

        public void Configure(int newDamage, float newKnockback, string newTargetTag, bool destroyAfterHit = false)
        {
            damage = newDamage;
            knockbackForce = newKnockback;
            targetTag = newTargetTag;
            destroyOnHit = destroyAfterHit;
        }

        private void OnTriggerEnter2D(Collider2D other) => TryApplyDamage(other);
        private void OnCollisionEnter2D(Collision2D collision) => TryApplyDamage(collision.collider);

        private void TryApplyDamage(Collider2D other)
        {
            if (other == null) return;
            if (!string.IsNullOrEmpty(targetTag) && !other.CompareTag(targetTag)) return;

            IDamageable target = other.GetComponentInParent<IDamageable>();
            if (target == null || !target.IsAlive) return;

            float dirX = Mathf.Sign(other.transform.position.x - transform.position.x);
            target.TakeDamage(damage, new Vector2(dirX * knockbackForce, knockbackForce * 0.45f), gameObject);

            if (destroyOnHit) Destroy(gameObject);
        }
    }
}
