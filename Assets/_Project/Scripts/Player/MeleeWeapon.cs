using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MisifuAlRescate.Combat;
using MisifuAlRescate.Core;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.Player
{
    /// <summary>
    /// Sable láser de Alexander:
    /// - Combo fluido de 3 golpes consecutivos (Golpe 1 -> Golpe 2 -> Remate 3) con C / Clic izquierdo.
    /// - Ataque fuerte / pesado con V (mayor daño, alcance y empuje).
    /// - Desvía piedras de los Cholos y recarga munición de la Ray Gun al golpear enemigos.
    /// </summary>
    [RequireComponent(typeof(PlayerMisifu))]
    public class MeleeWeapon : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private Transform saberPivot;
        [SerializeField] private SpriteRenderer saberRenderer;
        [SerializeField] private Transform attackPoint;

        [Header("Combo de 3 Golpes (C)")]
        [SerializeField] private int comboHit1Damage = 1;
        [SerializeField] private int comboHit2Damage = 1;
        [SerializeField] private int comboHit3Damage = 2;
        [SerializeField] private float attackRadius = 1.15f;
        [SerializeField] private float comboResetWindow = 0.85f;
        [SerializeField] private float comboStepCooldown = 0.06f;
        [SerializeField] private float comboEndCooldown = 0.28f;
        [SerializeField] private float knockbackForce = 6f;
        [SerializeField] private int ammoPerHit = 2;
        [SerializeField] private int pointsPerHit = 10;

        [Header("Ataque Fuerte / Pesado (V)")]
        [SerializeField] private int heavyDamage = 3;
        [SerializeField] private float heavyRadius = 1.5f;
        [SerializeField] private float heavyWindupTime = 0.14f;
        [SerializeField] private float heavySwingDuration = 0.22f;
        [SerializeField] private float heavyCooldown = 0.60f;
        [SerializeField] private float heavyKnockbackForce = 10.5f;
        [SerializeField] private int heavyAmmoPerHit = 3;

        [Header("Animación del tajo")]
        [SerializeField] private float restAngle = 35f;

        private PlayerMisifu _player;
        private float _nextAttackTime;
        private float _comboExpireTime;
        private int _comboStep; // 0 = listo para golpe 1, 1 = listo para golpe 2, 2 = listo para golpe 3
        private bool _swinging;
        private bool _queuedComboHit;
        private bool _queuedHeavyHit;

        private ContactFilter2D _filter;
        private readonly List<Collider2D> _hits = new List<Collider2D>();
        private readonly HashSet<IDamageable> _alreadyHit = new HashSet<IDamageable>();

        public bool IsSwinging => _swinging;
        public int CurrentComboStep => _comboStep;
        public event Action<int> OnEnemyHit;

        private void Awake()
        {
            _player = GetComponent<PlayerMisifu>();
            _filter = new ContactFilter2D { useTriggers = true };
        }

        private void Start()
        {
            AutoWire();
            if (_player.HasSpriteAnimator && saberRenderer != null)
                saberRenderer.enabled = false;
        }

        private void Update()
        {
            if (saberPivot == null) return;

            // Reinicia el combo si pasó la ventana de encadenamiento
            if (!_swinging && _comboStep > 0 && Time.time > _comboExpireTime)
                _comboStep = 0;

            if (!_swinging)
            {
                saberPivot.localRotation = Quaternion.Euler(0f, 0f, restAngle + Mathf.Sin(Time.time * 4f) * 3f);
                if (saberRenderer != null)
                {
                    float pulse = 0.85f + Mathf.Sin(Time.time * 12f) * 0.15f;
                    saberRenderer.color = new Color(pulse, pulse, 1f, 1f);
                }
            }

            if (PlayerMisifu.IsGameplayFrozen || !_player.CanAct || _player.IsMovementLocked) return;

            bool slash = MisifuInput.SlashPressed;
            bool heavy = MisifuInput.HeavyAttackPressed;

            // Buffer de entrada para encadenar los 3 golpes sin perder fluidez
            if (_swinging)
            {
                if (heavy) _queuedHeavyHit = true;
                else if (slash) _queuedComboHit = true;
                return;
            }

            if (Time.time < _nextAttackTime) return;

            if (heavy)
                StartCoroutine(HeavySwingRoutine());
            else if (slash)
                StartCoroutine(ComboSwingRoutine());
        }

        private IEnumerator ComboSwingRoutine()
        {
            _swinging = true;
            _queuedComboHit = false;
            _queuedHeavyHit = false;
            _alreadyHit.Clear();

            int step = _comboStep + 1; // 1 (Tajo Lateral), 2 (Corte de Abajo) o 3 (Remate Final)
            int dmg = step == 1 ? comboHit1Damage : (step == 2 ? comboHit2Damage : comboHit3Damage);
            float duration = step == 3 ? 0.24f : 0.18f;
            float radius = step == 3 ? attackRadius * 1.25f : attackRadius;
            float kb = step == 3 ? knockbackForce * 1.45f : knockbackForce;
            float startAngle = step == 1 ? 120f : (step == 2 ? -75f : 145f);
            float endAngle = step == 1 ? -70f : (step == 2 ? 120f : -105f);
            float hitStop = step == 3 ? 0.055f : 0.03f;

            _player.PlayPose(step == 3 ? MisifuPose.HeavySlash : MisifuPose.Slash, duration + 0.05f);
            _player.SetAnimatorAttackStep(step);
            AudioManager.Instance?.PlaySfx(SfxType.SableSlash, step == 3 ? 0.02f : 0.12f);

            // Pequeño paso adelante en golpes 2 y 3 para sensación de combo ágil
            if (step >= 2 && _player.IsGrounded)
            {
                Vector2 v = _player.Body.GetVelocity();
                v.x = _player.FacingDirection * (step == 3 ? 5.2f : 3.4f);
                _player.Body.SetVelocity(v);
            }

            if (saberRenderer != null)
                saberRenderer.color = step == 3 ? ProceduralAssetBuilder.SaberCyanCore : Color.white;

            Color burstCol = step == 3 ? ProceduralAssetBuilder.MadridGold : ProceduralAssetBuilder.SaberCyanGlow;
            RuntimeVfxFactory.Burst(attackPoint.position, burstCol, step == 3 ? 14 : 8, step == 3 ? 4.5f : 3f, 0.32f, 0.22f);

            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / duration);
                float eased = 1f - (1f - p) * (1f - p) * (1f - p);
                saberPivot.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpUnclamped(startAngle, endAngle, eased));

                if (p >= 0.18f && p <= 0.88f)
                    DetectHits(dmg, radius, kb, ammoPerHit, hitStop, burstCol);

                yield return null;
            }

            if (step < 3)
            {
                _comboStep = step;
                _comboExpireTime = Time.time + comboResetWindow;
                _nextAttackTime = Time.time + comboStepCooldown;
            }
            else
            {
                _comboStep = 0;
                _nextAttackTime = Time.time + comboEndCooldown;
            }

            yield return RecoverSaberRoutine(0.06f);
            _player.SetAnimatorAttackStep(0);
            _swinging = false;

            // Encadena inmediatamente si el jugador pulsó el siguiente golpe durante el swing
            if (_queuedHeavyHit && _player.CanAct && !_player.IsMovementLocked)
            {
                _queuedHeavyHit = false;
                StartCoroutine(HeavySwingRoutine());
            }
            else if (_queuedComboHit && step < 3 && _player.CanAct && !_player.IsMovementLocked)
            {
                _queuedComboHit = false;
                StartCoroutine(ComboSwingRoutine());
            }
        }

        private IEnumerator HeavySwingRoutine()
        {
            _swinging = true;
            _comboStep = 0;
            _queuedComboHit = false;
            _queuedHeavyHit = false;
            _alreadyHit.Clear();
            _nextAttackTime = Time.time + heavyCooldown;

            // Telegrafía breve cargando energía dorada/cian en el sable
            if (saberRenderer != null) saberRenderer.color = ProceduralAssetBuilder.MadridGold;
            RuntimeVfxFactory.Burst(saberPivot.position, ProceduralAssetBuilder.MadridGold, 12, 3f, 0.35f, 0.25f);

            float w = 0f;
            while (w < heavyWindupTime)
            {
                w += Time.deltaTime;
                float p = Mathf.Clamp01(w / heavyWindupTime);
                saberPivot.localRotation = Quaternion.Euler(0f, 0f, Mathf.Lerp(restAngle, 150f, p));
                yield return null;
            }

            // Impacto pesado
            _player.PlayPose(MisifuPose.HeavySlash, heavySwingDuration + 0.08f);
            _player.TriggerAnimatorHeavyAttack();
            LevelManager.Instance?.TriggerCameraShake(0.18f, 0.14f);
            AudioManager.Instance?.PlaySfx(SfxType.Manopla, 0.06f);
            AudioManager.Instance?.PlaySfx(SfxType.SableSlash, 0.02f);

            if (_player.IsGrounded)
            {
                Vector2 v = _player.Body.GetVelocity();
                v.x = _player.FacingDirection * 6.5f;
                _player.Body.SetVelocity(v);
            }

            RuntimeVfxFactory.Burst(attackPoint.position, ProceduralAssetBuilder.MadridGold, 18, 5.5f, 0.42f, 0.3f);
            RuntimeVfxFactory.Burst(attackPoint.position, ProceduralAssetBuilder.SaberCyanCore, 12, 5f, 0.35f, 0.25f);

            float t = 0f;
            while (t < heavySwingDuration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / heavySwingDuration);
                float eased = 1f - (1f - p) * (1f - p) * (1f - p);
                saberPivot.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpUnclamped(150f, -110f, eased));

                if (p >= 0.15f && p <= 0.90f)
                    DetectHits(heavyDamage, heavyRadius, heavyKnockbackForce, heavyAmmoPerHit, 0.07f, ProceduralAssetBuilder.MadridGold);

                yield return null;
            }

            yield return RecoverSaberRoutine(0.10f);
            _swinging = false;
        }

        private IEnumerator RecoverSaberRoutine(float duration)
        {
            float r = 0f;
            Quaternion from = saberPivot.localRotation;
            Quaternion to = Quaternion.Euler(0f, 0f, restAngle);
            while (r < duration)
            {
                r += Time.deltaTime;
                saberPivot.localRotation = Quaternion.Slerp(from, to, r / duration);
                yield return null;
            }
        }

        private void DetectHits(int dmg, float radius, float kb, int ammoGain, float hitStop, Color fxColor)
        {
            _hits.Clear();
            Physics2D.OverlapCircle(attackPoint.position, radius, _filter, _hits);
            GameManager gm = GameManager.Instance;

            foreach (Collider2D col in _hits)
            {
                if (col == null || col.transform.IsChildOf(transform)) continue;

                // Desviar piedras de los Cholos con el sable
                Projectile projectile = col.GetComponent<Projectile>();
                if (projectile != null)
                {
                    if (projectile.TargetTag == "Player")
                    {
                        projectile.Deflect();
                        gm?.AddScore(5);
                    }
                    continue;
                }

                IDamageable target = col.GetComponentInParent<IDamageable>();
                if (target == null || target is PlayerMisifu || !target.IsAlive || _alreadyHit.Contains(target)) continue;

                _alreadyHit.Add(target);
                target.TakeDamage(dmg, new Vector2(_player.FacingDirection * kb, kb * 0.35f), gameObject);

                gm?.RechargeRayGunFromMelee(ammoGain);
                gm?.AddScore(pointsPerHit * dmg);
                OnEnemyHit?.Invoke(ammoGain);

                Vector2 hitPoint = col.ClosestPoint(attackPoint.position);
                RuntimeVfxFactory.Burst(hitPoint, fxColor, 16, 6.5f, 0.35f, 0.28f);
                if (gm != null && gm.HasRayGun)
                    RuntimeVfxFactory.Burst(hitPoint, ProceduralAssetBuilder.RayGunGreen, 6, 2f, 0.25f, 0.45f, -0.5f);

                StartCoroutine(HitStopRoutine(hitStop));
            }
        }

        private IEnumerator HitStopRoutine(float duration)
        {
            if (duration <= 0f || !Mathf.Approximately(Time.timeScale, 1f)) yield break;
            Time.timeScale = 0.05f;
            yield return new WaitForSecondsRealtime(duration);
            GameManager gm = GameManager.Instance;
            if (gm == null || (!gm.IsPaused && !gm.IsGameOver))
                Time.timeScale = 1f;
        }

        private void AutoWire()
        {
            Transform visual = _player.VisualRoot != null ? _player.VisualRoot : transform;

            if (saberPivot == null) saberPivot = transform.FindDeep("SaberPivot");
            if (saberPivot == null)
            {
                GameObject pivot = new GameObject("SaberPivot");
                pivot.transform.SetParent(visual, false);
                pivot.transform.localPosition = new Vector3(0.45f, -0.25f, 0f);
                saberPivot = pivot.transform;

                GameObject saber = new GameObject("Saber");
                saber.transform.SetParent(saberPivot, false);
                saber.transform.localPosition = new Vector3(0.75f, 0f, 0f);
                saberRenderer = saber.AddComponent<SpriteRenderer>();
                saberRenderer.sprite = ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateLightsaberTexture(false));
                saberRenderer.sortingOrder = _player.BodySortingOrder + 1;
            }

            if (saberRenderer == null) saberRenderer = saberPivot.GetComponentInChildren<SpriteRenderer>();

            if (attackPoint == null) attackPoint = transform.FindDeep("AttackPoint");
            if (attackPoint == null)
            {
                GameObject ap = new GameObject("AttackPoint");
                ap.transform.SetParent(visual, false);
                ap.transform.localPosition = new Vector3(1.1f, 0f, 0f);
                attackPoint = ap.transform;
            }
        }

        private void OnDrawGizmosSelected()
        {
            Transform ap = attackPoint != null ? attackPoint : transform.FindDeep("AttackPoint");
            if (ap == null) return;
            Gizmos.color = new Color(0.1f, 0.8f, 1f, 0.6f);
            Gizmos.DrawWireSphere(ap.position, attackRadius);
            Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.45f);
            Gizmos.DrawWireSphere(ap.position, heavyRadius);
        }
    }
}
