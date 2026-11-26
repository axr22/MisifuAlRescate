using System.Collections;
using UnityEngine;
using MisifuAlRescate.Combat;
using MisifuAlRescate.Core;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.Enemies
{
    /// <summary>
    /// Gatos de ATR (Enemigo cuerpo a cuerpo base — Capítulos 1, 2 y 3).
    /// Patrullan, detectan a Misifu, avanzan con agilidad y lanzan un zarpazo cuerpo a cuerpo
    /// telegrafiado. Ideales para practicar el sable láser, el dash y recargar la Ray Gun.
    /// </summary>
    public class AtreCatEnemy : EnemyBase
    {
        [Header("Ataque Cuerpo a Cuerpo (ATR)")]
        [SerializeField] private float chaseSpeed = 4.2f;
        [SerializeField] private float attackRange = 1.45f;
        [SerializeField] private float attackCooldown = 1.15f;
        [SerializeField] private float telegraphTime = 0.28f;
        [SerializeField] private int slashDamage = 1;
        [SerializeField] private float lungeForce = 5.5f;

        private float _nextAttackTime;
        private bool _attacking;

        protected override void Awake()
        {
            // Balance: los Gatos de ATR mueren con 1 solo golpe
            maxHealth = 1;
            scoreValue = 60;
            base.Awake();
        }

        protected override Sprite CreateFallbackSprite()
        {
            return ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateGatoAtrTexture());
        }

        protected override void UpdateAI(float dt)
        {
            if (_attacking) return;

            float dist = DistanceToPlayer();
            if (dist <= attackRange && Time.time >= _nextAttackTime)
            {
                StartCoroutine(MeleeAttackRoutine());
            }
            else if (dist <= detectionRange)
            {
                FaceTarget();
                SetHorizontalVelocity(Facing * chaseSpeed);
            }
            else
            {
                Patrol();
            }
        }

        private IEnumerator MeleeAttackRoutine()
        {
            _attacking = true;
            _nextAttackTime = Time.time + attackCooldown;
            FaceTarget();
            SetHorizontalVelocity(0f);

            // Telegrafía breve antes del zarpazo
            float t = 0f;
            while (t < telegraphTime)
            {
                if (Dead) yield break;
                t += Time.deltaTime;
                TelegraphFactor = Mathf.Clamp01(t / telegraphTime);
                yield return null;
            }
            TelegraphFactor = 0f;

            // Embiste hacia adelante
            ActionPoseTimer = 0.25f;
            SetHorizontalVelocity(Facing * lungeForce);
            AudioManager.Instance?.PlaySfx(SfxType.SableSlash, 0.2f);
            Vector3 hitCenter = transform.position + Vector3.right * (Facing * 0.9f);
            RuntimeVfxFactory.Burst(hitCenter, ProceduralAssetBuilder.AtrAmber, 8, 3.5f, 0.28f, 0.22f);

            if (TargetPlayer != null && TargetPlayer.IsAlive && Vector2.Distance(hitCenter, TargetPlayer.transform.position) <= 1.25f)
            {
                TargetPlayer.TakeDamage(slashDamage, new Vector2(Facing * 7f, 4.5f), gameObject);
            }

            yield return new WaitForSeconds(0.22f);
            SetHorizontalVelocity(0f);
            _attacking = false;
        }
    }
}
