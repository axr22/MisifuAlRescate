using System;
using UnityEngine;
using MisifuAlRescate.Combat;
using MisifuAlRescate.Core;
using MisifuAlRescate.Player;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.Enemies
{
    /// <summary>
    /// Clase base abstracta POO para todos los enemigos de "Misifu al rescate".
    /// Gestiona vida, detección de Misifu, patrullaje, animación procedural (caminar, telegrafiar,
    /// atacar, recibir daño), knockback, partículas y puntaje al ser derrotado.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public abstract class EnemyBase : MonoBehaviour, IDamageable
    {
        [Header("Estadísticas Base")]
        [SerializeField] protected int maxHealth = 3;
        [SerializeField] protected float moveSpeed = 2.6f;
        [SerializeField] protected float detectionRange = 8f;
        [SerializeField] protected float patrolDistance = 3.5f;
        [SerializeField] protected int scoreValue = 50;
        [SerializeField] protected float knockbackResistance = 1f;
        [SerializeField] protected bool contactDamageEnabled = true;
        [SerializeField] protected int contactDamage = 1;

        [Header("Visual")]
        [SerializeField] protected Transform visualRoot;
        [SerializeField] protected SpriteRenderer bodyRenderer;

        protected Rigidbody2D Rb;
        protected PlayerMisifu TargetPlayer;
        protected Vector3 SpawnOrigin;
        protected int CurrentHealth;
        protected int Facing = -1;
        protected float HurtStunUntil;
        protected float FlashUntil;
        protected bool Dead;

        // Animación procedural
        private Vector3 _baseScale = Vector3.one;
        private float _visualBaseY;
        private Color _baseColor = Color.white;
        private float _animCycle;
        protected float ActionPoseTimer;
        protected float TelegraphFactor; // 0..1 para vibración y tinte de advertencia antes de golpear

        public bool IsAlive => !Dead && CurrentHealth > 0;
        public int MaxHealth => maxHealth;
        public int Health => CurrentHealth;

        public event Action<int, int> OnHealthChanged;
        public event Action<EnemyBase> OnDefeated;

        protected virtual void Awake()
        {
            Rb = GetComponent<Rigidbody2D>();
            Rb.freezeRotation = true;
            Rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            CurrentHealth = maxHealth;
            SpawnOrigin = transform.position;

            AutoWireVisual();
            _baseScale = new Vector3(Mathf.Abs(visualRoot.localScale.x), visualRoot.localScale.y, 1f);
            _visualBaseY = visualRoot.localPosition.y;
            _baseColor = bodyRenderer.color;
        }

        protected virtual void Start()
        {
            FindPlayer();
        }

        protected virtual void Update()
        {
            if (Dead || PlayerMisifu.IsGameplayFrozen) return;

            if (TargetPlayer == null) FindPlayer();

            if (ActionPoseTimer > 0f)
                ActionPoseTimer -= Time.deltaTime;

            if (Time.time >= HurtStunUntil)
                UpdateAI(Time.deltaTime);

            AnimateVisual();
        }

        /// <summary>Comportamiento específico de cada subclase de enemigo.</summary>
        protected abstract void UpdateAI(float dt);

        /// <summary>Sprite de respaldo si el prefab no tiene uno asignado.</summary>
        protected abstract Sprite CreateFallbackSprite();

        protected void Patrol()
        {
            float leftLimit = SpawnOrigin.x - patrolDistance;
            float rightLimit = SpawnOrigin.x + patrolDistance;

            if (transform.position.x <= leftLimit) Facing = 1;
            else if (transform.position.x >= rightLimit) Facing = -1;

            SetHorizontalVelocity(Facing * moveSpeed * 0.7f);
        }

        protected void FaceTarget()
        {
            if (TargetPlayer == null) return;
            float dx = TargetPlayer.transform.position.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.15f)
                Facing = dx > 0f ? 1 : -1;
        }

        protected float DistanceToPlayer()
        {
            if (TargetPlayer == null || !TargetPlayer.IsAlive) return float.MaxValue;
            return Vector2.Distance(transform.position, TargetPlayer.transform.position);
        }

        protected void SetHorizontalVelocity(float vx)
        {
            Vector2 v = Rb.GetVelocity();
            v.x = vx;
            Rb.SetVelocity(v);
        }

        public virtual void TakeDamage(int amount, Vector2 knockback, GameObject source)
        {
            if (Dead || amount <= 0) return;

            CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
            OnHealthChanged?.Invoke(CurrentHealth, maxHealth);

            FlashUntil = Time.time + 0.14f;
            HurtStunUntil = Time.time + Mathf.Clamp(0.22f / Mathf.Max(0.5f, knockbackResistance), 0.05f, 0.28f);

            Vector2 scaledKnockback = knockback / Mathf.Max(0.5f, knockbackResistance);
            Rb.SetVelocity(scaledKnockback);

            AudioManager.Instance?.PlaySfx(SfxType.Damage, 0.15f);
            RuntimeVfxFactory.Burst(transform.position, new Color(1f, 0.85f, 0.3f), 10, 4f, 0.3f, 0.3f);

            if (CurrentHealth <= 0)
                Die();
        }

        protected virtual void Die()
        {
            if (Dead) return;
            Dead = true;

            GameManager.Instance?.AddScore(scoreValue);
            RuntimeVfxFactory.Burst(transform.position, new Color(1f, 0.65f, 0.2f), 20, 5.5f, 0.45f, 0.55f, 0.4f);
            OnDefeated?.Invoke(this);

            Destroy(gameObject, 0.08f);
        }

        protected virtual void OnCollisionStay2D(Collision2D collision)
        {
            if (Dead || !contactDamageEnabled) return;
            if (!collision.collider.CompareTag("Player")) return;

            IDamageable player = collision.collider.GetComponentInParent<IDamageable>();
            if (player == null || !player.IsAlive) return;

            float dirX = Mathf.Sign(collision.transform.position.x - transform.position.x);
            player.TakeDamage(contactDamage, new Vector2(dirX * 6.5f, 4.5f), gameObject);
        }

        protected virtual void AnimateVisual()
        {
            if (visualRoot == null || bodyRenderer == null) return;

            float speed = Mathf.Abs(Rb.GetVelocity().x);
            float sx = 1f, sy = 1f, posY = 0f, rotZ = 0f;

            if (speed > 0.25f)
            {
                _animCycle += Time.deltaTime * (6f + speed * 2f);
                float s = Mathf.Sin(_animCycle);
                posY = Mathf.Abs(s) * 0.08f;
                sx += s * 0.06f;
                sy -= s * 0.06f;
            }
            else
            {
                float breath = Mathf.Sin(Time.time * 3.2f);
                sy += breath * 0.03f;
                sx -= breath * 0.02f;
            }

            // Telegrafía clara antes de atacar (vibración + compresión)
            if (TelegraphFactor > 0.01f)
            {
                sx += TelegraphFactor * 0.16f;
                sy -= TelegraphFactor * 0.16f;
                rotZ = Mathf.Sin(Time.time * 55f) * 8f * TelegraphFactor;
            }

            if (ActionPoseTimer > 0f)
            {
                sx += 0.22f;
                sy -= 0.12f;
                rotZ -= 14f * Facing;
            }

            visualRoot.localScale = new Vector3(_baseScale.x * sx * Facing, _baseScale.y * sy, 1f);
            visualRoot.localPosition = new Vector3(0f, _visualBaseY + posY, 0f);
            visualRoot.localRotation = Quaternion.Euler(0f, 0f, rotZ);

            // Color: flash blanco al golpear o rojo/amarillo al telegrafiar
            if (Time.time < FlashUntil)
                bodyRenderer.color = Color.white * 1.4f;
            else if (TelegraphFactor > 0.01f)
                bodyRenderer.color = Color.Lerp(_baseColor, new Color(1f, 0.35f, 0.25f), TelegraphFactor * 0.75f);
            else
                bodyRenderer.color = _baseColor;
        }

        protected void FindPlayer()
        {
#if UNITY_2023_1_OR_NEWER
            TargetPlayer = FindFirstObjectByType<PlayerMisifu>();
#else
            TargetPlayer = FindObjectOfType<PlayerMisifu>();
#endif
        }

        private void AutoWireVisual()
        {
            if (visualRoot == null) visualRoot = transform.FindDeep("Visual");
            if (visualRoot == null)
            {
                GameObject v = new GameObject("Visual");
                v.transform.SetParent(transform, false);
                visualRoot = v.transform;

                SpriteRenderer rootSr = GetComponent<SpriteRenderer>();
                SpriteRenderer sr = v.AddComponent<SpriteRenderer>();
                if (rootSr != null)
                {
                    sr.sprite = rootSr.sprite;
                    sr.sortingOrder = rootSr.sortingOrder;
                    rootSr.enabled = false;
                }
                else
                {
                    sr.sortingOrder = 8;
                }
            }

            if (bodyRenderer == null) bodyRenderer = visualRoot.GetComponent<SpriteRenderer>();
            if (bodyRenderer == null)
            {
                bodyRenderer = visualRoot.gameObject.AddComponent<SpriteRenderer>();
                bodyRenderer.sortingOrder = 8;
            }

            if (bodyRenderer.sprite == null)
                bodyRenderer.sprite = CreateFallbackSprite();
        }
    }
}
