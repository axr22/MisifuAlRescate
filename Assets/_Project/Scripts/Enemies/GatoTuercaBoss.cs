using System;
using System.Collections;
using UnityEngine;
using MisifuAlRescate.Combat;
using MisifuAlRescate.Core;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.Enemies
{
    /// <summary>
    /// Gato Tuerca (Jefe Final y Traidor — Final del Capítulo 3: Tierra y Libertad).
    /// Viste la camisa del Barcelona y empuña un sable láser rojo.
    /// Barra de vida muy alta y 3 patrones exigentes (embiste con sable rojo, salto con onda
    /// expansiva y ráfaga de cortes de plasma en Fase 2) que obligan a alternar dash con tronco,
    /// sable láser (recarga) y Ray Gun.
    /// </summary>
    public class GatoTuercaBoss : EnemyBase
    {
        [Header("Jefe Final — Gato Tuerca")]
        [SerializeField] private Transform redSaberPivot;
        [SerializeField] private SpriteRenderer redSaberRenderer;
        [SerializeField] private float bossActivationDistance = 12f;
        [SerializeField] private float dashSlashSpeed = 12f;
        [SerializeField] private float jumpForce = 12.5f;
        [SerializeField] private int saberDamage = 1;
        [SerializeField] private int heavyJumpDamage = 2;

        private bool _fightActive;
        private bool _performingPattern;
        private int _patternIndex;
        private static Sprite _redWaveSprite;

        public bool IsFightActive => _fightActive;
        public bool IsPhaseTwo => CurrentHealth <= maxHealth * 0.5f;

        public event Action<GatoTuercaBoss> OnBossFightStarted;
        public event Action<GatoTuercaBoss> OnBossDefeated;

        protected override void Awake()
        {
            maxHealth = 32;
            moveSpeed = 3.8f;
            detectionRange = 16f;
            knockbackResistance = 4.0f;
            scoreValue = 1000;
            contactDamage = 1;
            base.Awake();

            AutoWireRedSaber();
        }

        protected override Sprite CreateFallbackSprite()
        {
            return ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateGatoTuercaBossTexture());
        }

        public void ActivateBossFight()
        {
            if (_fightActive || Dead) return;
            _fightActive = true;
            AudioManager.Instance?.PlayBossMusic();
            RuntimeVfxFactory.Burst(transform.position, ProceduralAssetBuilder.SaberRedGlow, 30, 6f, 0.5f, 0.6f);
            OnBossFightStarted?.Invoke(this);
        }

        protected override void UpdateAI(float dt)
        {
            if (!_fightActive)
            {
                if (DistanceToPlayer() <= bossActivationDistance)
                    ActivateBossFight();
                else
                    SetHorizontalVelocity(0f);
                return;
            }

            if (redSaberPivot != null && !_performingPattern)
                redSaberPivot.localRotation = Quaternion.Euler(0f, 0f, 30f + Mathf.Sin(Time.time * 6f) * 6f);

            if (!_performingPattern)
                StartCoroutine(ExecuteNextPatternRoutine());
        }

        private IEnumerator ExecuteNextPatternRoutine()
        {
            _performingPattern = true;
            FaceTarget();

            float recovery = IsPhaseTwo ? 0.55f : 0.90f;
            int pattern = _patternIndex % (IsPhaseTwo ? 3 : 2);
            _patternIndex++;

            if (pattern == 0)
                yield return DashRedSaberSlash();
            else if (pattern == 1)
                yield return JumpSlamAndWave();
            else
                yield return PlasmaWaveBarrage();

            // Pausa de recuperación donde Misifu puede acercarse con sable láser a recargar balas
            SetHorizontalVelocity(0f);
            yield return new WaitForSeconds(recovery);
            _performingPattern = false;
        }

        /// <summary>Patrón 1: Telegrafía con sable rojo y embiste rápido cortando el área.</summary>
        private IEnumerator DashRedSaberSlash()
        {
            FaceTarget();
            SetHorizontalVelocity(0f);
            yield return Telegraph(IsPhaseTwo ? 0.35f : 0.50f);

            ActionPoseTimer = 0.35f;
            if (redSaberPivot != null) redSaberPivot.localRotation = Quaternion.Euler(0f, 0f, -65f);
            AudioManager.Instance?.PlaySfx(SfxType.SableSlash, 0.05f);

            float dashTime = 0.28f;
            float t = 0f;
            bool hitDone = false;
            while (t < dashTime && !Dead)
            {
                t += Time.deltaTime;
                SetHorizontalVelocity(Facing * (IsPhaseTwo ? dashSlashSpeed * 1.2f : dashSlashSpeed));
                RuntimeVfxFactory.Burst(transform.position, ProceduralAssetBuilder.SaberRedGlow, 3, 2f, 0.3f, 0.18f);

                if (!hitDone && TargetPlayer != null && TargetPlayer.IsAlive && DistanceToPlayer() <= 1.85f)
                {
                    hitDone = true;
                    TargetPlayer.TakeDamage(saberDamage, new Vector2(Facing * 9f, 5.5f), gameObject);
                }
                yield return null;
            }
            SetHorizontalVelocity(0f);
        }

        /// <summary>Patrón 2: Salto agresivo hacia Misifu con golpe descendente y ondas rojas.</summary>
        private IEnumerator JumpSlamAndWave()
        {
            FaceTarget();
            yield return Telegraph(0.38f);

            AudioManager.Instance?.PlaySfx(SfxType.DashTronco, 0.1f);
            Rb.SetVelocity(new Vector2(Facing * 6.5f, jumpForce));
            yield return new WaitForSeconds(0.55f);

            // Caída rápida
            Rb.SetVelocity(new Vector2(0f, -15f));
            yield return new WaitForSeconds(0.28f);

            ActionPoseTimer = 0.35f;
            AudioManager.Instance?.PlaySfx(SfxType.Manopla);
            RuntimeVfxFactory.Burst(transform.position + Vector3.down * 0.6f, ProceduralAssetBuilder.SaberRedGlow, 28, 7f, 0.45f, 0.4f);

            if (TargetPlayer != null && TargetPlayer.IsAlive && DistanceToPlayer() <= 2.3f)
                TargetPlayer.TakeDamage(heavyJumpDamage, new Vector2(Facing * 10f, 6f), gameObject);

            // Lanza dos ondas de energía roja a izquierda y derecha
            SpawnRedWave(-1);
            SpawnRedWave(1);
        }

        /// <summary>Patrón 3 (Fase 2): Ráfaga de 3 cortes de plasma rojo a distancia.</summary>
        private IEnumerator PlasmaWaveBarrage()
        {
            SetHorizontalVelocity(0f);
            for (int i = 0; i < 3; i++)
            {
                if (Dead) yield break;
                FaceTarget();
                yield return Telegraph(0.22f);

                ActionPoseTimer = 0.2f;
                if (redSaberPivot != null) redSaberPivot.localRotation = Quaternion.Euler(0f, 0f, -70f);
                AudioManager.Instance?.PlaySfx(SfxType.SableSlash, 0.12f);
                SpawnRedWave(Facing);
                yield return new WaitForSeconds(0.22f);
            }
        }

        private IEnumerator Telegraph(float duration)
        {
            float t = 0f;
            while (t < duration)
            {
                if (Dead) yield break;
                t += Time.deltaTime;
                TelegraphFactor = Mathf.Clamp01(t / duration);
                if (redSaberPivot != null)
                    redSaberPivot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(30f, 125f, TelegraphFactor));
                yield return null;
            }
            TelegraphFactor = 0f;
        }

        private void SpawnRedWave(int dir)
        {
            if (_redWaveSprite == null)
                _redWaveSprite = ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateLightsaberTexture(true));

            GameObject go = new GameObject("GatoTuerca_RedWave");
            go.transform.position = transform.position + new Vector3(dir * 0.9f, -0.1f, 0f);
            go.transform.localScale = new Vector3(0.75f, 0.85f, 1f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = _redWaveSprite;
            sr.sortingOrder = 19;

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.35f;

            Projectile proj = go.AddComponent<Projectile>();
            proj.Launch(new Vector2(dir * 11.5f, 0f), "Player", saberDamage, 0f);
        }

        protected override void Die()
        {
            if (Dead) return;
            RuntimeVfxFactory.Burst(transform.position, ProceduralAssetBuilder.SaberRedGlow, 45, 8f, 0.6f, 0.8f);
            RuntimeVfxFactory.Burst(transform.position, ProceduralAssetBuilder.MadridGold, 30, 7f, 0.45f, 0.8f);
            OnBossDefeated?.Invoke(this);
            base.Die();
        }

        private void AutoWireRedSaber()
        {
            Transform visual = visualRoot != null ? visualRoot : transform;
            if (redSaberPivot == null) redSaberPivot = transform.FindDeep("RedSaberPivot");
            if (redSaberPivot == null)
            {
                GameObject pivot = new GameObject("RedSaberPivot");
                pivot.transform.SetParent(visual, false);
                pivot.transform.localPosition = new Vector3(0.55f, -0.15f, 0f);
                redSaberPivot = pivot.transform;

                GameObject saber = new GameObject("RedSaber");
                saber.transform.SetParent(redSaberPivot, false);
                saber.transform.localPosition = new Vector3(0.85f, 0f, 0f);
                redSaberRenderer = saber.AddComponent<SpriteRenderer>();
                redSaberRenderer.sprite = ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateLightsaberTexture(true));
                redSaberRenderer.sortingOrder = (bodyRenderer != null ? bodyRenderer.sortingOrder : 8) + 1;
            }
        }
    }
}
