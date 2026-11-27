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

        [Header("Sprites Reales (Walk, Attack, Hurt, Death)")]
        [SerializeField] private Sprite[] walkSprites;
        [SerializeField] private Sprite[] attackSprites;
        [SerializeField] private Sprite[] hurtSprites;
        [SerializeField] private Sprite[] deathSprites;

        private float _nextSmashTime;
        private bool _smashing;
        private float _walkAnimTimer;
        private int _walkFrameIndex;
        private float _hurtSpriteUntil;

        protected override void Awake()
        {
            maxHealth = 8;
            moveSpeed = 2.0f;
            detectionRange = 9f;
            knockbackResistance = 2.6f;
            scoreValue = 160;
            contactDamage = 1;
            base.Awake();

            if (walkSprites != null && walkSprites.Length > 0 && bodyRenderer != null)
                bodyRenderer.sprite = walkSprites[0];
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
                MoveSafely(Facing * heavyChaseSpeed, allowSafeDrop: true);
            }
            else
            {
                Patrol();
            }

            // Animación real de caminata / daño
            if (bodyRenderer != null)
            {
                if (Time.time < _hurtSpriteUntil && hurtSprites != null && hurtSprites.Length > 0)
                {
                    bodyRenderer.sprite = hurtSprites[0];
                }
                else if (walkSprites != null && walkSprites.Length > 0)
                {
                    float speedX = Mathf.Abs(Rb.GetVelocity().x);
                    if (speedX > 0.15f)
                    {
                        float fps = Mathf.Lerp(7.5f, 11.5f, Mathf.Clamp01(speedX / Mathf.Max(0.1f, heavyChaseSpeed)));
                        _walkAnimTimer += dt * fps;
                        if (_walkAnimTimer >= 1f)
                        {
                            _walkAnimTimer -= 1f;
                            _walkFrameIndex = (_walkFrameIndex + 1) % walkSprites.Length;
                        }
                        bodyRenderer.sprite = walkSprites[_walkFrameIndex];
                    }
                    else
                    {
                        bodyRenderer.sprite = walkSprites[0];
                    }
                }
            }
        }

        public override void TakeDamage(int amount, Vector2 knockback, GameObject source)
        {
            _hurtSpriteUntil = Time.time + 0.18f;
            base.TakeDamage(amount, knockback, source);
        }

        private IEnumerator HeavyManoplaSmashRoutine()
        {
            _smashing = true;
            _nextSmashTime = Time.time + smashCooldown;
            FaceTarget();
            SetHorizontalVelocity(0f);

            // Telegrafía bien marcada (pose de guardia cargando el puño)
            if (bodyRenderer != null && attackSprites != null && attackSprites.Length > 0)
                bodyRenderer.sprite = attackSprites[0];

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

            // Impacto devastador con guantes de boxeo (frames 1 y 2 con onda expansiva)
            ActionPoseTimer = 0.35f;
            if (bodyRenderer != null && attackSprites != null && attackSprites.Length > 1)
                bodyRenderer.sprite = attackSprites[1];

            MoveSafely(Facing * 6.5f, allowSafeDrop: true);
            AudioManager.Instance?.PlaySfx(SfxType.Manopla);

            Vector3 smashCenter = transform.position + new Vector3(Facing * 1.15f, -0.1f, 0f);
            RuntimeVfxFactory.Burst(smashCenter, ProceduralAssetBuilder.MadridGold, 22, 6.5f, 0.45f, 0.35f);
            RuntimeVfxFactory.Burst(smashCenter, ProceduralAssetBuilder.SaberRedGlow, 12, 4.5f, 0.35f, 0.3f);

            if (TargetPlayer != null && TargetPlayer.IsAlive && Vector2.Distance(smashCenter, TargetPlayer.transform.position) <= 1.7f)
            {
                TargetPlayer.TakeDamage(heavyDamage, new Vector2(Facing * heavyKnockback, 6.5f), gameObject);
            }

            yield return new WaitForSeconds(0.14f);
            if (Dead) yield break;
            if (bodyRenderer != null && attackSprites != null && attackSprites.Length > 2)
                bodyRenderer.sprite = attackSprites[2];

            yield return new WaitForSeconds(0.31f);
            SetHorizontalVelocity(0f);
            _smashing = false;
        }

        protected override void Die()
        {
            if (Dead) return;
            if (deathSprites == null || deathSprites.Length == 0)
            {
                base.Die();
                return;
            }

            Dead = true;
            contactDamageEnabled = false;
            StopAllCoroutines();
            SetHorizontalVelocity(0f);

            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
            Rb.bodyType = RigidbodyType2D.Kinematic;
            Rb.SetVelocity(Vector2.zero);

            GameManager.Instance?.AddScore(scoreValue);
            RuntimeVfxFactory.Burst(transform.position, ProceduralAssetBuilder.MadridGold, 18, 5f, 0.45f, 0.55f, 0.3f);
            StartCoroutine(PlayDeathSpritesRoutine());
        }

        private IEnumerator PlayDeathSpritesRoutine()
        {
            for (int i = 0; i < deathSprites.Length; i++)
            {
                if (bodyRenderer != null && deathSprites[i] != null)
                {
                    bodyRenderer.sprite = deathSprites[i];
                    bodyRenderer.color = Color.white;
                }
                yield return new WaitForSeconds(i == deathSprites.Length - 1 ? 0.40f : 0.12f);
            }

            float fade = 0.28f;
            float t = 0f;
            while (t < fade)
            {
                t += Time.deltaTime;
                if (bodyRenderer != null)
                {
                    Color c = bodyRenderer.color;
                    c.a = Mathf.Clamp01(1f - t / fade);
                    bodyRenderer.color = c;
                }
                yield return null;
            }

            Destroy(gameObject);
        }
    }
}
