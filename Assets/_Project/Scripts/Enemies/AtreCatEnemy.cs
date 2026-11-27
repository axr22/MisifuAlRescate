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

        [Header("Sprites Reales (Walk, Attack, Death)")]
        [SerializeField] private Sprite[] walkSprites;
        [SerializeField] private Sprite[] attackSprites;
        [SerializeField] private Sprite[] deathSprites;

        private float _nextAttackTime;
        private bool _attacking;
        private float _walkAnimTimer;
        private int _walkFrameIndex;

        protected override void Awake()
        {
            // Balance: los Gatos de ATR mueren con 1 solo golpe
            maxHealth = 1;
            scoreValue = 60;
            base.Awake();

            if (walkSprites != null && walkSprites.Length > 0 && bodyRenderer != null)
                bodyRenderer.sprite = walkSprites[0];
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
                MoveSafely(Facing * chaseSpeed, allowSafeDrop: true);
            }
            else
            {
                Patrol();
            }

            // Ciclo fluido de los 5 sprites reales al patrullar o perseguir a Misifú
            if (bodyRenderer != null && walkSprites != null && walkSprites.Length > 0)
            {
                float speedX = Mathf.Abs(Rb.GetVelocity().x);
                if (speedX > 0.2f)
                {
                    float fps = Mathf.Lerp(9f, 15f, Mathf.Clamp01(speedX / Mathf.Max(0.1f, chaseSpeed)));
                    _walkAnimTimer += dt * fps;
                    if (_walkAnimTimer >= 1f)
                    {
                        _walkAnimTimer -= 1f;
                        _walkFrameIndex = (_walkFrameIndex + 1) % walkSprites.Length;
                    }
                    bodyRenderer.sprite = walkSprites[_walkFrameIndex];
                }
            }
        }

        private IEnumerator MeleeAttackRoutine()
        {
            _attacking = true;
            _nextAttackTime = Time.time + attackCooldown;
            FaceTarget();
            SetHorizontalVelocity(0f);

            // Telegrafía breve con pose de ataque 0 (alza garras)
            if (bodyRenderer != null && attackSprites != null && attackSprites.Length > 0)
                bodyRenderer.sprite = attackSprites[0];

            float t = 0f;
            while (t < telegraphTime)
            {
                if (Dead) yield break;
                t += Time.deltaTime;
                TelegraphFactor = Mathf.Clamp01(t / telegraphTime);
                yield return null;
            }
            TelegraphFactor = 0f;

            // Embiste hacia adelante con zarpazo doble (frames 1 y 2)
            ActionPoseTimer = 0.25f;
            if (bodyRenderer != null && attackSprites != null && attackSprites.Length > 1)
                bodyRenderer.sprite = attackSprites[1];

            MoveSafely(Facing * lungeForce, allowSafeDrop: true);
            AudioManager.Instance?.PlaySfx(SfxType.SableSlash, 0.2f);
            Vector3 hitCenter = transform.position + Vector3.right * (Facing * 0.9f);
            RuntimeVfxFactory.Burst(hitCenter, ProceduralAssetBuilder.AtrAmber, 8, 3.5f, 0.28f, 0.22f);

            if (TargetPlayer != null && TargetPlayer.IsAlive && Vector2.Distance(hitCenter, TargetPlayer.transform.position) <= 1.25f)
            {
                TargetPlayer.TakeDamage(slashDamage, new Vector2(Facing * 7f, 4.5f), gameObject);
            }

            yield return new WaitForSeconds(0.11f);
            if (Dead) yield break;
            if (bodyRenderer != null && attackSprites != null && attackSprites.Length > 2)
                bodyRenderer.sprite = attackSprites[2];

            yield return new WaitForSeconds(0.11f);
            if (Dead) yield break;
            if (bodyRenderer != null && attackSprites != null && attackSprites.Length > 3)
                bodyRenderer.sprite = attackSprites[3];

            SetHorizontalVelocity(0f);
            yield return new WaitForSeconds(0.08f);
            _attacking = false;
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
            RuntimeVfxFactory.Burst(transform.position, ProceduralAssetBuilder.AtrAmber, 14, 4.5f, 0.35f, 0.45f, 0.3f);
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
                yield return new WaitForSeconds(i == deathSprites.Length - 1 ? 0.30f : 0.10f);
            }

            float fade = 0.22f;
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
