using System.Collections;
using UnityEngine;
using MisifuAlRescate.Core;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.Enemies
{
    /// <summary>
    /// Perro con Manoplas (Enemigo pesado de alto daño — Capítulo 3: Tierra y Libertad).
    /// Mayor vida, alta resistencia al knockback y golpes cuerpo a cuerpo fuertemente
    /// telegrafiados que quitan 2 corazones. Se equilibra con los corazones extra del nivel.
    /// </summary>
    public class ManoplaDogEnemy : EnemyBase
    {
        [Header("Golpe Pesado con Manoplas")]
        [SerializeField] private float heavyChaseSpeed = 2.6f;
        [SerializeField] private float smashRange = 1.85f;
        [SerializeField] private float smashCooldown = 2.1f;
        [SerializeField] private float telegraphDuration = 0.65f;
        [SerializeField] private int heavyDamage = 2;
        [SerializeField] private float heavyKnockback = 10.5f;

        private float _nextSmashTime;
        private bool _smashing;

        protected override void Awake()
        {
            maxHealth = 8;
            moveSpeed = 2.0f;
            detectionRange = 9f;
            knockbackResistance = 2.6f;
            scoreValue = 160;
            contactDamage = 1;
            base.Awake();
        }

        protected override Sprite CreateFallbackSprite()
        {
            return ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreatePerroManoplaTexture());
        }

        protected override void UpdateAI(float dt)
        {
            if (_smashing) return;

            float dist = DistanceToPlayer();
            if (dist <= smashRange && Time.time >= _nextSmashTime)
            {
                StartCoroutine(HeavyManoplaSmashRoutine());
            }
            else if (dist <= detectionRange)
            {
                FaceTarget();
                SetHorizontalVelocity(Facing * heavyChaseSpeed);
            }
            else
            {
                Patrol();
            }
        }

        private IEnumerator HeavyManoplaSmashRoutine()
        {
            _smashing = true;
            _nextSmashTime = Time.time + smashCooldown;
            FaceTarget();
            SetHorizontalVelocity(0f);

            // Telegrafía bien marcada (aviso visual dorado/rojo para que Misifu esquive con dash)
            RuntimeVfxFactory.Burst(transform.position + Vector3.up * 0.9f, ProceduralAssetBuilder.MadridGold, 10, 2.5f, 0.35f, 0.45f);
            float t = 0f;
            while (t < telegraphDuration)
            {
                if (Dead) yield break;
                t += Time.deltaTime;
                TelegraphFactor = Mathf.Clamp01(t / telegraphDuration);
                yield return null;
            }
            TelegraphFactor = 0f;

            // Impacto devastador con manoplas
            ActionPoseTimer = 0.35f;
            SetHorizontalVelocity(Facing * 6.5f);
            AudioManager.Instance?.PlaySfx(SfxType.Manopla);

            Vector3 smashCenter = transform.position + new Vector3(Facing * 1.15f, -0.1f, 0f);
            RuntimeVfxFactory.Burst(smashCenter, ProceduralAssetBuilder.MadridGold, 22, 6.5f, 0.45f, 0.35f);
            RuntimeVfxFactory.Burst(smashCenter, ProceduralAssetBuilder.SaberRedGlow, 12, 4.5f, 0.35f, 0.3f);

            if (TargetPlayer != null && TargetPlayer.IsAlive && Vector2.Distance(smashCenter, TargetPlayer.transform.position) <= 1.7f)
            {
                TargetPlayer.TakeDamage(heavyDamage, new Vector2(Facing * heavyKnockback, 6.5f), gameObject);
            }

            yield return new WaitForSeconds(0.45f);
            SetHorizontalVelocity(0f);
            _smashing = false;
        }
    }
}
