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

        [Header("Sprites Reales (Walk, Slash, Throw, Death, Sable Giratorio)")]
        [SerializeField] private Sprite[] walkSprites;
        [SerializeField] private Sprite[] slashSprites;
        [SerializeField] private Sprite[] throwSprites;
        [SerializeField] private Sprite[] deathSprites;
        [SerializeField] private Sprite spinningSaberSprite;

        private bool _fightActive;
        private bool _performingPattern;
        private int _patternIndex;
        private float _walkAnimTimer;
        private int _walkFrameIndex;
        private static Sprite _redWaveSprite;

        public bool IsFightActive => _fightActive;
        public bool IsPhaseTwo => CurrentHealth <= maxHealth * 0.5f;
        private bool HasRealSprites => walkSprites != null && walkSprites.Length > 0;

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
            if (HasRealSprites)
            {
                if (redSaberRenderer != null) redSaberRenderer.enabled = false;
                if (bodyRenderer != null) bodyRenderer.sprite = (slashSprites != null && slashSprites.Length >= 4) ? slashSprites[3] : walkSprites[0];
            }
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

            if (redSaberPivot != null && !_performingPattern && !HasRealSprites)
                redSaberPivot.localRotation = Quaternion.Euler(0f, 0f, 30f + Mathf.Sin(Time.time * 6f) * 6f);

            if (!_performingPattern)
                StartCoroutine(ExecuteNextPatternRoutine());
        }

        private void StepWalkSprite(float dt, float fps)
        {
            if (!HasRealSprites || bodyRenderer == null) return;
            _walkAnimTimer += dt * fps;
            if (_walkAnimTimer >= 1f)
            {
                _walkAnimTimer -= 1f;
                _walkFrameIndex = (_walkFrameIndex + 1) % walkSprites.Length;
            }
            bodyRenderer.sprite = walkSprites[_walkFrameIndex];
        }

        private void SetSpriteSafe(Sprite[] arr, int idx)
        {
            if (bodyRenderer != null && arr != null && idx >= 0 && idx < arr.Length && arr[idx] != null)
                bodyRenderer.sprite = arr[idx];
        }

        private IEnumerator ExecuteNextPatternRoutine()
        {
            _performingPattern = true;
            FaceTarget();

            float recovery = IsPhaseTwo ? 0.55f : 0.85f;
            int pattern = _patternIndex % 3;
            _patternIndex++;

            if (pattern == 0)
                yield return DashRedSaberSlash();
            else if (pattern == 1)
                yield return JumpSlamAndWave();
            else
                yield return PlasmaWaveBarrage();

            // Avanza caminando hacia Misifú con los 6 frames reales durante la ventana de recuperación
            float r = 0f;
            while (r < recovery && !Dead)
            {
                r += Time.deltaTime;
                FaceTarget();
                if (DistanceToPlayer() > 3.2f)
                {
                    MoveSafely(Facing * (IsPhaseTwo ? moveSpeed * 1.25f : moveSpeed), allowSafeDrop: false);
                    StepWalkSprite(Time.deltaTime, IsPhaseTwo ? 15f : 12f);
                }
                else
                {
                    SetHorizontalVelocity(0f);
                    SetSpriteSafe(slashSprites, 3);
                }
                yield return null;
            }
            SetHorizontalVelocity(0f);
            _performingPattern = false;
        }

        /// <summary>Patrón 1: Embiste rápido con secuencia real de arcos de sable rojo.</summary>
        private IEnumerator DashRedSaberSlash()
        {
            FaceTarget();
            SetHorizontalVelocity(0f);
            SetSpriteSafe(slashSprites, 3);
            yield return Telegraph(IsPhaseTwo ? 0.32f : 0.45f);

            ActionPoseTimer = 0.35f;
            if (redSaberPivot != null && !HasRealSprites) redSaberPivot.localRotation = Quaternion.Euler(0f, 0f, -65f);
            AudioManager.Instance?.PlaySfx(SfxType.SableSlash, 0.05f);

            float dashTime = 0.32f;
            float t = 0f;
            bool hitDone = false;
            while (t < dashTime && !Dead)
            {
                t += Time.deltaTime;
                float p = t / dashTime;
                SetSpriteSafe(slashSprites, p < 0.45f ? 0 : (p < 0.80f ? 1 : 2));

                MoveSafely(Facing * (IsPhaseTwo ? dashSlashSpeed * 1.15f : dashSlashSpeed), allowSafeDrop: false);
                RuntimeVfxFactory.Burst(transform.position, ProceduralAssetBuilder.SaberRedGlow, 3, 2f, 0.3f, 0.18f);

                if (!hitDone && TargetPlayer != null && TargetPlayer.IsAlive && DistanceToPlayer() <= 2.0f)
                {
                    hitDone = true;
                    TargetPlayer.TakeDamage(saberDamage, new Vector2(Facing * 9f, 5.5f), gameObject);
                }
                yield return null;
            }
            SetHorizontalVelocity(0f);
            SetSpriteSafe(slashSprites, 3);
        }

        /// <summary>Patrón 2: Salto agresivo hacia Misifú con golpe descendente y sables giratorios.</summary>
        private IEnumerator JumpSlamAndWave()
        {
            FaceTarget();
            SetSpriteSafe(slashSprites, 0);
            yield return Telegraph(0.35f);

            AudioManager.Instance?.PlaySfx(SfxType.DashTronco, 0.1f);
            Rb.SetVelocity(new Vector2(Facing * 6.5f, jumpForce));
            yield return new WaitForSeconds(0.50f);

            SetSpriteSafe(slashSprites, 1);
            Rb.SetVelocity(new Vector2(0f, -15f));
            yield return new WaitForSeconds(0.28f);

            ActionPoseTimer = 0.35f;
            SetSpriteSafe(slashSprites, 2);
            AudioManager.Instance?.PlaySfx(SfxType.Manopla);
            RuntimeVfxFactory.Burst(transform.position + Vector3.down * 0.6f, ProceduralAssetBuilder.SaberRedGlow, 28, 7f, 0.45f, 0.4f);

            if (TargetPlayer != null && TargetPlayer.IsAlive && DistanceToPlayer() <= 2.3f)
                TargetPlayer.TakeDamage(heavyJumpDamage, new Vector2(Facing * 10f, 6f), gameObject);

            SpawnRedWave(-1);
            SpawnRedWave(1);
        }

        /// <summary>Patrón 3: Lanzamiento de sable rojo giratorio con su secuencia de 3 frames reales.</summary>
        private IEnumerator PlasmaWaveBarrage()
        {
            SetHorizontalVelocity(0f);
            int shots = IsPhaseTwo ? 3 : 2;
            for (int i = 0; i < shots; i++)
            {
                if (Dead) yield break;
                FaceTarget();
                SetSpriteSafe(throwSprites, 0);
                yield return new WaitForSeconds(0.14f);
                if (Dead) yield break;

                SetSpriteSafe(throwSprites, 1);
                yield return Telegraph(0.20f);

                ActionPoseTimer = 0.22f;
                SetSpriteSafe(throwSprites, 2);
                if (redSaberPivot != null && !HasRealSprites) redSaberPivot.localRotation = Quaternion.Euler(0f, 0f, -70f);
                AudioManager.Instance?.PlaySfx(SfxType.SableSlash, 0.12f);
                SpawnRedWave(Facing);
                yield return new WaitForSeconds(0.26f);
            }
            SetSpriteSafe(slashSprites, 3);
        }

        private IEnumerator Telegraph(float duration)
        {
            float t = 0f;
            while (t < duration)
            {
                if (Dead) yield break;
                t += Time.deltaTime;
                TelegraphFactor = Mathf.Clamp01(t / duration);
                if (redSaberPivot != null && !HasRealSprites)
                    redSaberPivot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(30f, 125f, TelegraphFactor));
                yield return null;
            }
            TelegraphFactor = 0f;
        }

        private void SpawnRedWave(int dir)
        {
            Sprite projSprite = spinningSaberSprite;
            if (projSprite == null)
            {
                if (_redWaveSprite == null)
                    _redWaveSprite = ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateLightsaberTexture(true));
                projSprite = _redWaveSprite;
            }

            GameObject go = new GameObject("GatoTuerca_SpinningSaber");
            go.transform.position = transform.position + new Vector3(dir * 0.95f, 0.05f, 0f);
            go.transform.localScale = spinningSaberSprite != null ? Vector3.one : new Vector3(0.75f, 0.85f, 1f);

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = projSprite;
            sr.sortingOrder = 19;

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.angularVelocity = -dir * 720f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.48f;

            Projectile proj = go.AddComponent<Projectile>();
            proj.Launch(new Vector2(dir * 11.5f, 0f), "Player", saberDamage, 0f, gameObject);
        }

        protected override void Die()
        {
            if (Dead) return;
            Dead = true;
            contactDamageEnabled = false;
            StopAllCoroutines();
            SetHorizontalVelocity(0f);

            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
            Rb.bodyType = RigidbodyType2D.Kinematic;
            Rb.SetVelocity(Vector2.zero);

            GameManager.Instance?.AddScore(scoreValue);
            RuntimeVfxFactory.Burst(transform.position, ProceduralAssetBuilder.SaberRedGlow, 45, 8f, 0.6f, 0.8f);
            RuntimeVfxFactory.Burst(transform.position, ProceduralAssetBuilder.MadridGold, 30, 7f, 0.45f, 0.8f);
            OnBossDefeated?.Invoke(this);

            if (deathSprites != null && deathSprites.Length > 0)
                StartCoroutine(PlayBossDeathRoutine());
            else
                Destroy(gameObject, 0.1f);
        }

        private IEnumerator PlayBossDeathRoutine()
        {
            for (int i = 0; i < deathSprites.Length; i++)
            {
                if (bodyRenderer != null && deathSprites[i] != null)
                {
                    bodyRenderer.sprite = deathSprites[i];
                    bodyRenderer.color = Color.white;
                }
                yield return new WaitForSeconds(i == deathSprites.Length - 1 ? 0.85f : 0.16f);
            }
            // Deja al Gato Tuerca tirado derrotado en la arena mientras Misifú rescata a Alexander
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
