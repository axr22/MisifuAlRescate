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
        protected Collider2D OwnCollider;
        protected PlayerMisifu TargetPlayer;
        protected Vector3 SpawnOrigin;
        protected int CurrentHealth;
        protected int Facing = -1;
        protected float HurtStunUntil;
        protected float FlashUntil;
        protected bool Dead;

        private int _groundMask;
        private float _nextTurnTime;
        private static PhysicsMaterial2D _noFrictionMat;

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

            OwnCollider = GetComponent<Collider2D>();
            if (_noFrictionMat == null)
                _noFrictionMat = new PhysicsMaterial2D("PHM_EnemyNoStick") { friction = 0f, bounciness = 0f };
            if (OwnCollider != null)
                OwnCollider.sharedMaterial = _noFrictionMat;

            _groundMask = Physics2D.AllLayers & ~LayerMask.GetMask("Player", "Enemy", "Projectile", "Ignore Raycast");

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

        protected virtual void FixedUpdate()
        {
            if (Dead || PlayerMisifu.IsGameplayFrozen) return;
            if (OwnCollider == null || Rb == null || Rb.bodyType != RigidbodyType2D.Dynamic) return;
            if (Time.time < HurtStunUntil || !IsEnemyGrounded()) return;

            // Corrección anti-flotación: si el enemigo está quieto o frenando con un pie colgando en un borde,
            // lo reacomoda suavemente hacia el suelo firme para que NUNCA quede medio flotando.
            Bounds b = OwnCollider.bounds;
            bool leftFoot = Physics2D.Raycast(new Vector2(b.min.x + 0.08f, b.min.y + 0.1f), Vector2.down, 0.35f, _groundMask).collider != null;
            bool rightFoot = Physics2D.Raycast(new Vector2(b.max.x - 0.08f, b.min.y + 0.1f), Vector2.down, 0.35f, _groundMask).collider != null;

            if (leftFoot != rightFoot && Mathf.Abs(Rb.GetVelocity().x) < 0.35f)
            {
                int solidDir = leftFoot ? -1 : 1;
                Rb.MovePosition(Rb.position + Vector2.right * (solidDir * 4.5f * Time.fixedDeltaTime));
            }
        }

        /// <summary>Comportamiento específico de cada subclase de enemigo.</summary>
        protected abstract void UpdateAI(float dt);

        /// <summary>Sprite de respaldo si el prefab no tiene uno asignado.</summary>
        protected abstract Sprite CreateFallbackSprite();

        protected bool IsEnemyGrounded()
        {
            if (OwnCollider == null) return true;
            Bounds b = OwnCollider.bounds;
            Vector2 center = new Vector2(b.center.x, b.min.y + 0.08f);
            return Physics2D.Raycast(center, Vector2.down, 0.28f, _groundMask).collider != null
                || Physics2D.Raycast(new Vector2(b.min.x + 0.1f, b.min.y + 0.08f), Vector2.down, 0.28f, _groundMask).collider != null
                || Physics2D.Raycast(new Vector2(b.max.x - 0.1f, b.min.y + 0.08f), Vector2.down, 0.28f, _groundMask).collider != null;
        }

        /// <summary>Comprueba si hay suelo firme adelante antes de llegar al borde de la plataforma.</summary>
        protected bool HasGroundAhead(int dir, float probeDistance = 0.25f)
        {
            if (OwnCollider == null || dir == 0) return true;
            Bounds b = OwnCollider.bounds;
            Vector2 origin = new Vector2(b.center.x + dir * (b.extents.x + probeDistance), b.min.y + 0.18f);
            return Physics2D.Raycast(origin, Vector2.down, 1.15f, _groundMask).collider != null;
        }

        /// <summary>Comprueba si hay suelo seguro más abajo para poder bajarse tras Misifú sin caer al abismo.</summary>
        protected bool HasSafeDropAhead(int dir)
        {
            if (OwnCollider == null || dir == 0) return false;
            Bounds b = OwnCollider.bounds;
            Vector2 origin = new Vector2(b.center.x + dir * (b.extents.x + 0.55f), b.min.y + 0.15f);
            return Physics2D.Raycast(origin, Vector2.down, 6.5f, _groundMask).collider != null;
        }

        /// <summary>Comprueba si hay una pared u obstáculo sólido directamente adelante.</summary>
        protected bool HasWallAhead(int dir)
        {
            if (OwnCollider == null || dir == 0) return false;
            Bounds b = OwnCollider.bounds;
            Vector2 origin = new Vector2(b.center.x, b.center.y);
            return Physics2D.Raycast(origin, Vector2.right * dir, b.extents.x + 0.25f, _groundMask).collider != null;
        }

        /// <summary>
        /// Mueve al enemigo respetando bordes y paredes para que NUNCA quede medio flotando ni atascado.
        /// Si allowSafeDrop es true y Misifú está más abajo con suelo seguro debajo, se lanza tras él.
        /// </summary>
        protected void MoveSafely(float desiredVx, bool allowSafeDrop = false)
        {
            if (Mathf.Abs(desiredVx) < 0.05f)
            {
                SetHorizontalVelocity(0f);
                return;
            }

            int dir = desiredVx > 0f ? 1 : -1;
            if (IsEnemyGrounded())
            {
                if (HasWallAhead(dir))
                {
                    SetHorizontalVelocity(0f);
                    return;
                }

                if (!HasGroundAhead(dir, 0.22f))
                {
                    bool playerIsBelow = TargetPlayer != null && TargetPlayer.transform.position.y < transform.position.y - 0.8f;
                    if (allowSafeDrop && playerIsBelow && HasSafeDropAhead(dir))
                    {
                        // Se lanza directo a perseguir a Misifú porque hay piso seguro abajo
                        SetHorizontalVelocity(desiredVx);
                    }
                    else
                    {
                        // Se detiene limpio con ambos pies dentro de la plataforma (cero flotación)
                        SetHorizontalVelocity(0f);
                    }
                    return;
                }
            }

            SetHorizontalVelocity(desiredVx);
        }

        protected void Patrol()
        {
            float leftLimit = SpawnOrigin.x - patrolDistance;
            float rightLimit = SpawnOrigin.x + patrolDistance;

            bool atBoundary = (Facing < 0 && transform.position.x <= leftLimit)
                           || (Facing > 0 && transform.position.x >= rightLimit);
            bool blocked = IsEnemyGrounded() && (!HasGroundAhead(Facing, 0.28f) || HasWallAhead(Facing));

            if ((atBoundary || blocked) && Time.time >= _nextTurnTime)
            {
                Facing = -Facing;
                _nextTurnTime = Time.time + 0.22f;
                // Si la plataforma es demasiado angosta y ambos lados tienen borde, quedarse firme sin vibrar
                if (IsEnemyGrounded() && !HasGroundAhead(Facing, 0.28f))
                {
                    SetHorizontalVelocity(0f);
                    return;
                }
            }

            MoveSafely(Facing * moveSpeed * 0.75f, allowSafeDrop: false);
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
