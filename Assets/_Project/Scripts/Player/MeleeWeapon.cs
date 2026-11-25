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
    /// Sable láser de Alexander: tajo rápido con arco animado, chispas, hit-stop,
    /// desvío de piedras y recarga de munición de la Ray Gun por cada enemigo golpeado.
    /// </summary>
    [RequireComponent(typeof(PlayerMisifu))]
    public class MeleeWeapon : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private Transform saberPivot;
        [SerializeField] private SpriteRenderer saberRenderer;
        [SerializeField] private Transform attackPoint;

        [Header("Combate")]
        [SerializeField] private int damage = 1;
        [SerializeField] private float attackRadius = 1.1f;
        [SerializeField] private float cooldown = 0.28f;
        [SerializeField] private float swingDuration = 0.18f;
        [SerializeField] private float knockbackForce = 6f;
        [SerializeField] private int ammoPerHit = 2;
        [SerializeField] private int pointsPerHit = 10;
        [SerializeField] private float hitStopDuration = 0.04f;

        [Header("Animación del tajo")]
        [SerializeField] private float restAngle = 35f;
        [SerializeField] private float windupAngle = 120f;
        [SerializeField] private float followThroughAngle = -75f;

        private PlayerMisifu _player;
        private float _nextAttackTime;
        private bool _swinging;
        private ContactFilter2D _filter;
        private readonly List<Collider2D> _hits = new List<Collider2D>();
        private readonly HashSet<IDamageable> _alreadyHit = new HashSet<IDamageable>();

        public bool IsSwinging => _swinging;
        public event Action<int> OnEnemyHit;

        private void Awake()
        {
            _player = GetComponent<PlayerMisifu>();
            _filter = new ContactFilter2D { useTriggers = true };
        }

        private void Start()
        {
            AutoWire();
        }

        private void Update()
        {
            if (saberPivot == null) return;

            if (!_swinging)
            {
                // Zumbido en reposo: leve oscilación y pulso de brillo
                saberPivot.localRotation = Quaternion.Euler(0f, 0f, restAngle + Mathf.Sin(Time.time * 4f) * 3f);
                if (saberRenderer != null)
                {
                    float pulse = 0.85f + Mathf.Sin(Time.time * 12f) * 0.15f;
                    saberRenderer.color = new Color(pulse, pulse, 1f, 1f);
                }
            }

            if (PlayerMisifu.IsGameplayFrozen || !_player.CanAct || _player.IsMovementLocked) return;

            if (MisifuInput.SlashPressed && Time.time >= _nextAttackTime)
                StartCoroutine(SwingRoutine());
        }

        private IEnumerator SwingRoutine()
        {
            _swinging = true;
            _nextAttackTime = Time.time + cooldown;
            _alreadyHit.Clear();

            _player.PlayPose(MisifuPose.Slash, swingDuration + 0.05f);
            AudioManager.Instance?.PlaySfx(SfxType.SableSlash);
            if (saberRenderer != null) saberRenderer.color = Color.white;
            RuntimeVfxFactory.Burst(attackPoint.position, ProceduralAssetBuilder.SaberCyanGlow, 8, 3f, 0.3f, 0.2f);

            float t = 0f;
            while (t < swingDuration)
            {
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / swingDuration);
                float eased = 1f - (1f - p) * (1f - p) * (1f - p);
                saberPivot.localRotation = Quaternion.Euler(0f, 0f, Mathf.LerpUnclamped(windupAngle, followThroughAngle, eased));

                if (p >= 0.2f && p <= 0.85f)
                    DetectHits();

                yield return null;
            }

            // Recuperación hacia la pose de reposo
            float r = 0f;
            Quaternion from = saberPivot.localRotation;
            Quaternion to = Quaternion.Euler(0f, 0f, restAngle);
            while (r < 0.08f)
            {
                r += Time.deltaTime;
                saberPivot.localRotation = Quaternion.Slerp(from, to, r / 0.08f);
                yield return null;
            }

            _swinging = false;
        }

        private void DetectHits()
        {
            _hits.Clear();
            Physics2D.OverlapCircle(attackPoint.position, attackRadius, _filter, _hits);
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
                target.TakeDamage(damage, new Vector2(_player.FacingDirection * knockbackForce, knockbackForce * 0.35f), gameObject);

                gm?.RechargeRayGunFromMelee(ammoPerHit);
                gm?.AddScore(pointsPerHit);
                OnEnemyHit?.Invoke(ammoPerHit);

                Vector2 hitPoint = col.ClosestPoint(attackPoint.position);
                RuntimeVfxFactory.Burst(hitPoint, ProceduralAssetBuilder.SaberCyanCore, 14, 6f, 0.3f, 0.25f);
                if (gm != null && gm.HasRayGun)
                    RuntimeVfxFactory.Burst(hitPoint, ProceduralAssetBuilder.RayGunGreen, 6, 2f, 0.25f, 0.45f, -0.5f);

                StartCoroutine(HitStopRoutine());
            }
        }

        private IEnumerator HitStopRoutine()
        {
            if (hitStopDuration <= 0f || !Mathf.Approximately(Time.timeScale, 1f)) yield break;
            Time.timeScale = 0.05f;
            yield return new WaitForSecondsRealtime(hitStopDuration);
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
        }
    }
}
