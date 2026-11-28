using System.Collections.Generic;
using UnityEngine;
using MisifuAlRescate.Combat;
using MisifuAlRescate.Core;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.Player
{
    public enum MisifuPose { None, Slash, HeavySlash, Shoot, Dash, Hurt, Land }

    /// <summary>
    /// Protagonista Misifu: movimiento 2D fluido estilo Rayman (aceleración, coyote time,
    /// jump buffer, salto variable), daño con invulnerabilidad, cambio a camisa del Real Madrid,
    /// reloj Daytona rose gold visible y animación procedural en tiempo real (squash & stretch).
    /// Las armas (MeleeWeapon, RangedWeapon) y el DashAbility se acoplan como componentes.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(Collider2D))]
    public class PlayerMisifu : MonoBehaviour, IDamageable
    {
        [Header("Movimiento estilo Rayman")]
        [SerializeField] private float maxRunSpeed = 8f;
        [SerializeField] private float groundAcceleration = 70f;
        [SerializeField] private float groundDeceleration = 80f;
        [SerializeField] private float airAcceleration = 45f;
        [SerializeField] private float airDeceleration = 25f;
        [SerializeField] private float turnBoost = 1.6f;

        [Header("Salto y Doble Salto")]
        [SerializeField] private float jumpVelocity = 15f;
        [SerializeField] private float doubleJumpVelocity = 14f;
        [SerializeField] private int maxAirJumps = 1;
        [SerializeField] private float jumpCutMultiplier = 0.5f;
        [SerializeField] private float coyoteTime = 0.12f;
        [SerializeField] private float jumpBufferTime = 0.12f;
        [SerializeField] private float baseGravity = 3.5f;
        [SerializeField] private float fallGravityMultiplier = 1.7f;
        [SerializeField] private float apexHangThreshold = 1.5f;
        [SerializeField] private float maxFallSpeed = 20f;

        [Header("Suelo")]
        [SerializeField] private Transform groundCheck;
        [SerializeField] private Vector2 groundCheckSize = new Vector2(0.6f, 0.12f);
        [SerializeField] private LayerMask groundLayer;

        [Header("Daño y Bloqueo")]
        [SerializeField] private float invulnerabilityTime = 1.2f;
        [SerializeField] private float hurtStunTime = 0.25f;
        [SerializeField] private float killY = -20f;
        [SerializeField] private int maxConsecutiveBlocks = 2;
        [SerializeField] private float blockBreakCooldown = 2.4f;
        [SerializeField] private float blockRechargeDelay = 1.8f;

        [Header("Visual y Animator")]
        [SerializeField] private Transform visualRoot;
        [SerializeField] private SpriteRenderer bodyRenderer;
        [SerializeField] private Animator animator;
        [SerializeField] private Sprite baseSprite;
        [SerializeField] private Sprite madridSprite;
        [SerializeField] private SpriteRenderer daytonaRenderer;

        private static readonly int AnimIsRunning = Animator.StringToHash("isRunning");
        private static readonly int AnimIsGrounded = Animator.StringToHash("isGrounded");
        private static readonly int AnimVelocityY = Animator.StringToHash("velocityY");
        private static readonly int AnimAttackStep = Animator.StringToHash("attackStep");
        private static readonly int AnimHeavyAttack = Animator.StringToHash("heavyAttack");
        private static readonly int AnimDoubleJump = Animator.StringToHash("doubleJump");
        private static readonly int AnimShoot = Animator.StringToHash("shoot");
        private static readonly int AnimDash = Animator.StringToHash("dash");
        private static readonly int AnimHurt = Animator.StringToHash("hurt");
        private static readonly int AnimDie = Animator.StringToHash("die");
        private static readonly int AnimIsBlocking = Animator.StringToHash("isBlocking");
        private static readonly int AnimBlocksRemaining = Animator.StringToHash("blocksRemaining");
        private static readonly int AnimShieldHit1 = Animator.StringToHash("shieldHit1");
        private static readonly int AnimShieldBreak = Animator.StringToHash("shieldBreak");

        public bool HasSpriteAnimator => animator != null && animator.runtimeAnimatorController != null;

        private Rigidbody2D _rb;
        private readonly List<Collider2D> _ownColliders = new List<Collider2D>();
        private readonly List<Collider2D> _groundHits = new List<Collider2D>();
        private ContactFilter2D _groundFilter;

        private int _facing = 1;
        private float _moveInput;
        private float _lastGroundedTime = -10f;
        private float _lastJumpPressedTime = -10f;
        private bool _isJumping;
        private int _airJumpsRemaining;
        private bool _wasGrounded;
        private float _lastAirVelocityY;
        private float _invulnerableUntil;
        private float _stunnedUntil;
        private bool _movementLocked;
        private Vector3 _spawnPoint;

        // Bloqueo defensivo (máximo 2 ataques seguidos)
        private int _blocksRemaining = 2;
        private float _guardBrokenUntil;
        private float _lastBlockHitTime = -10f;
        private bool _isBlocking;
        private SpriteRenderer _blockShieldRenderer;

        // Animación procedural
        private Vector3 _visualBaseScale = Vector3.one;
        private Vector3 _visualBaseLocalPos;
        private Vector3 _daytonaBaseScale = Vector3.one;
        private float _visualHalfHeight = 1f;
        private Color _bodyBaseColor = Color.white;
        private MisifuPose _pose;
        private float _poseStartTime;
        private float _poseDuration = 0.2f;
        private float _landSquash;
        private float _runCycle;
        private float _currentLean;

        public int FacingDirection => _facing;
        public bool IsGrounded { get; private set; }
        public bool IsMovementLocked => _movementLocked;
        public bool IsInvulnerable => Time.time < _invulnerableUntil;
        public bool IsBlocking => _isBlocking;
        public int BlocksRemaining => _blocksRemaining;
        public bool IsAlive => GameManager.Instance == null || GameManager.Instance.CurrentHealth > 0;
        public bool CanAct => IsAlive && !IsGameplayFrozen && Time.time >= _stunnedUntil;
        public float MaxRunSpeed => maxRunSpeed;
        public LayerMask GroundLayer => groundLayer;
        public Rigidbody2D Body => _rb;
        public Transform VisualRoot => visualRoot;
        public int BodySortingOrder => bodyRenderer != null ? bodyRenderer.sortingOrder : 10;

        public static bool IsGameplayFrozen
        {
            get
            {
                GameManager gm = GameManager.Instance;
                return gm != null && (gm.IsPaused || gm.IsCutsceneActive || gm.IsGameOver || gm.IsLevelComplete || gm.IsVictory);
            }
        }

        #region Ciclo de vida

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.freezeRotation = true;
            _rb.interpolation = RigidbodyInterpolation2D.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            _rb.gravityScale = baseGravity;

            GetComponentsInChildren(true, _ownColliders);

            if (groundLayer.value == 0)
                groundLayer = Physics2D.AllLayers & ~(1 << gameObject.layer)
                              & ~LayerMask.GetMask("Enemy", "Projectile", "Ignore Raycast");

            _groundFilter = new ContactFilter2D { useTriggers = false };
            _groundFilter.SetLayerMask(groundLayer);

            AutoWire();

            _visualBaseScale = new Vector3(Mathf.Abs(visualRoot.localScale.x), visualRoot.localScale.y, 1f);
            _visualBaseLocalPos = visualRoot.localPosition;
            _bodyBaseColor = bodyRenderer.color;
            if (daytonaRenderer != null) _daytonaBaseScale = daytonaRenderer.transform.localScale;
            if (bodyRenderer.sprite != null)
                _visualHalfHeight = bodyRenderer.sprite.bounds.extents.y * _visualBaseScale.y;

            _spawnPoint = transform.position;
            _blocksRemaining = maxConsecutiveBlocks;
            CreateBlockShieldVisual();
        }

        private void OnEnable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnRealMadridChanged += ApplyOutfit;
                GameManager.Instance.OnCheckpointRespawn += Respawn;
            }
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnRealMadridChanged -= ApplyOutfit;
                GameManager.Instance.OnCheckpointRespawn -= Respawn;
            }
        }

        private void Start()
        {
            ApplyOutfit(GameManager.Instance != null && GameManager.Instance.HasRealMadridShirt);
        }

        private void Update()
        {
            if (MisifuInput.PausePressed && GameManager.Instance != null)
                GameManager.Instance.TogglePause();

            if (IsGameplayFrozen) return;

            UpdateGrounded();

            if (!IsAlive)
            {
                _moveInput = 0f;
                _isBlocking = false;
                UpdateBlockShieldVisual();
                return;
            }

            // Recarga de bloqueos cuando no está rota la guardia y pasó un momento desde el último golpe bloqueado
            if (Time.time >= _guardBrokenUntil)
            {
                if (_blocksRemaining <= 0)
                    _blocksRemaining = maxConsecutiveBlocks;
                else if (!_isBlocking && _blocksRemaining < maxConsecutiveBlocks && Time.time - _lastBlockHitTime >= blockRechargeDelay)
                    _blocksRemaining = maxConsecutiveBlocks;
            }

            _isBlocking = CanAct && !_movementLocked && Time.time >= _guardBrokenUntil && _blocksRemaining > 0 && MisifuInput.BlockHeld;
            UpdateBlockShieldVisual();

            _moveInput = (CanAct && !_movementLocked && !_isBlocking) ? MisifuInput.Horizontal : 0f;
            if (Mathf.Abs(_moveInput) > 0.1f && !_movementLocked)
                _facing = _moveInput > 0f ? 1 : -1;

            if (MisifuInput.JumpPressed)
                _lastJumpPressedTime = Time.time;

            TryJump();

            // Salto variable: soltar el botón corta la subida
            Vector2 v = _rb.GetVelocity();
            if (_isJumping && !MisifuInput.JumpHeld && v.y > 0f)
            {
                v.y *= jumpCutMultiplier;
                _rb.SetVelocity(v);
                _isJumping = false;
            }

            if (transform.position.y < killY)
                HandleFallOutOfLevel();
        }

        private void FixedUpdate()
        {
            if (IsGameplayFrozen || _movementLocked) return;

            Vector2 v = _rb.GetVelocity();
            float target = _moveInput * maxRunSpeed;

            if (Time.time >= _stunnedUntil)
            {
                bool hasInput = Mathf.Abs(target) > 0.01f;
                float accel = hasInput
                    ? (IsGrounded ? groundAcceleration : airAcceleration)
                    : (IsGrounded ? groundDeceleration : airDeceleration);

                if (hasInput && Mathf.Abs(v.x) > 0.1f && Mathf.Sign(target) != Mathf.Sign(v.x))
                    accel *= turnBoost;

                v.x = Mathf.MoveTowards(v.x, target, accel * Time.fixedDeltaTime);
            }

            float gravity = v.y < 0f ? baseGravity * fallGravityMultiplier : baseGravity;
            if (_isJumping && Mathf.Abs(v.y) < apexHangThreshold)
                gravity *= 0.6f; // Flotación breve en el punto más alto (sensación Rayman)
            _rb.gravityScale = gravity;

            v.y = Mathf.Max(v.y, -maxFallSpeed);
            _rb.SetVelocity(v);

            if (!IsGrounded) _lastAirVelocityY = v.y;
        }

        private void LateUpdate()
        {
            AnimateVisual();
        }

        #endregion

        #region Movimiento

        private void UpdateGrounded()
        {
            bool grounded = false;
            if (_rb.GetVelocity().y <= 0.05f && groundCheck != null)
            {
                Physics2D.OverlapBox(groundCheck.position, groundCheckSize, 0f, _groundFilter, _groundHits);
                for (int i = 0; i < _groundHits.Count; i++)
                {
                    if (!_ownColliders.Contains(_groundHits[i]))
                    {
                        grounded = true;
                        break;
                    }
                }
            }

            IsGrounded = grounded;
            if (grounded)
            {
                _lastGroundedTime = Time.time;
                _isJumping = false;
                _airJumpsRemaining = maxAirJumps;

                if (!_wasGrounded && _lastAirVelocityY < -6f)
                {
                    _landSquash = Mathf.Clamp01(-_lastAirVelocityY / maxFallSpeed) + 0.3f;
                    RuntimeVfxFactory.Burst(groundCheck.position, new Color(0.85f, 0.78f, 0.66f, 0.8f), 10, 2.5f, 0.35f, 0.35f, 0.2f);
                }
                _lastAirVelocityY = 0f;
            }

            _wasGrounded = grounded;
        }

        private void TryJump()
        {
            bool buffered = Time.time - _lastJumpPressedTime <= jumpBufferTime;
            if (!buffered || !CanAct || _movementLocked) return;

            bool coyote = Time.time - _lastGroundedTime <= coyoteTime;
            if (coyote)
            {
                Vector2 v = _rb.GetVelocity();
                v.y = jumpVelocity;
                _rb.SetVelocity(v);

                _lastJumpPressedTime = -10f;
                _lastGroundedTime = -10f;
                _isJumping = true;
                IsGrounded = false;

                if (groundCheck != null)
                    RuntimeVfxFactory.Burst(groundCheck.position, new Color(0.9f, 0.85f, 0.75f, 0.7f), 6, 2f, 0.3f, 0.3f);
            }
            else if (_airJumpsRemaining > 0)
            {
                // Doble salto en el aire con destello y estiramiento elástico
                _airJumpsRemaining--;
                Vector2 v = _rb.GetVelocity();
                v.y = doubleJumpVelocity;
                _rb.SetVelocity(v);

                _lastJumpPressedTime = -10f;
                _isJumping = true;
                PlayPose(MisifuPose.Slash, 0.16f);
                if (HasSpriteAnimator) animator.SetTrigger(AnimDoubleJump);

                Vector3 fxPos = groundCheck != null ? groundCheck.position : transform.position + Vector3.down * 0.5f;
                RuntimeVfxFactory.Burst(fxPos, ProceduralAssetBuilder.SaberCyanCore, 12, 3.5f, 0.32f, 0.32f);
                AudioManager.Instance?.PlaySfx(SfxType.DashTronco, 0.25f);
            }
        }

        public void SetMovementLock(bool locked) => _movementLocked = locked;

        public void FaceDirection(int direction)
        {
            if (direction != 0) _facing = direction > 0 ? 1 : -1;
        }

        public void GrantInvulnerability(float duration)
        {
            _invulnerableUntil = Mathf.Max(_invulnerableUntil, Time.time + duration);
        }

        public void PlayPose(MisifuPose pose, float duration)
        {
            _pose = pose;
            _poseStartTime = Time.time;
            _poseDuration = Mathf.Max(0.05f, duration);
        }

        public void SetAnimatorAttackStep(int step)
        {
            if (HasSpriteAnimator) animator.SetInteger(AnimAttackStep, step);
        }

        public void TriggerAnimatorHeavyAttack()
        {
            if (HasSpriteAnimator) animator.SetTrigger(AnimHeavyAttack);
        }

        public void TriggerAnimatorShoot()
        {
            if (HasSpriteAnimator) animator.SetTrigger(AnimShoot);
        }

        public void TriggerAnimatorDash()
        {
            if (HasSpriteAnimator) animator.SetTrigger(AnimDash);
        }

        private void UpdateAnimatorParameters()
        {
            if (!HasSpriteAnimator || !IsAlive) return;
            Vector2 v = _rb.GetVelocity();
            animator.SetBool(AnimIsRunning, IsGrounded && Mathf.Abs(v.x) > 0.25f && !_isBlocking);
            animator.SetBool(AnimIsGrounded, IsGrounded);
            animator.SetFloat(AnimVelocityY, v.y);
            animator.SetBool(AnimIsBlocking, _isBlocking);
            animator.SetInteger(AnimBlocksRemaining, _blocksRemaining);
        }

        #endregion

        #region Daño y reaparición

        public void TakeDamage(int amount, Vector2 knockback, GameObject source)
        {
            if (!IsAlive || IsInvulnerable) return;

            // Bloqueo activo: detiene hasta 2 ataques seguidos sin perder corazones
            if (_isBlocking && _blocksRemaining > 0 && Time.time >= _guardBrokenUntil)
            {
                _blocksRemaining--;
                _lastBlockHitTime = Time.time;
                _invulnerableUntil = Time.time + 0.35f;
                _rb.SetVelocity(new Vector2(knockback.x * 0.45f, 1.5f));

                AudioManager.Instance?.PlaySfx(SfxType.SableSlash, 0.05f);
                Vector3 shieldPos = transform.position + Vector3.right * (_facing * 0.7f);
                RuntimeVfxFactory.Burst(shieldPos, ProceduralAssetBuilder.SaberCyanCore, 16, 5f, 0.35f, 0.3f);

                if (_blocksRemaining <= 0)
                {
                    // Se agotaron los 2 bloqueos seguidos: guardia rota temporal (2do golpe y quiebre)
                    _isBlocking = false;
                    _guardBrokenUntil = Time.time + blockBreakCooldown;
                    RuntimeVfxFactory.Burst(shieldPos, ProceduralAssetBuilder.AtrAmber, 18, 5.5f, 0.4f, 0.45f);
                    if (HasSpriteAnimator) animator.SetTrigger(AnimShieldBreak);
                    UpdateBlockShieldVisual();
                }
                else
                {
                    // Primer golpe bloqueado: transición fluida del escudo azul al escudo rojo crítico
                    if (HasSpriteAnimator) animator.SetTrigger(AnimShieldHit1);
                }
                return;
            }

            ApplyDamage(amount, knockback);
        }

        private void CreateBlockShieldVisual()
        {
            if (visualRoot == null) return;
            GameObject shield = new GameObject("BlockShield");
            shield.transform.SetParent(visualRoot, false);
            shield.transform.localPosition = new Vector3(0.65f, 0f, 0f);
            shield.transform.localScale = new Vector3(0.45f, 1.35f, 1f);
            _blockShieldRenderer = shield.AddComponent<SpriteRenderer>();
            _blockShieldRenderer.sprite = ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateLightHaloTexture());
            _blockShieldRenderer.sortingOrder = BodySortingOrder + 5;
            _blockShieldRenderer.enabled = false;
        }

        private void UpdateBlockShieldVisual()
        {
            if (_blockShieldRenderer == null) return;
            // Cuando Misifú usa sus sprites reales de escudo en el Animator, ocultamos el óvalo procedural
            if (HasSpriteAnimator)
            {
                _blockShieldRenderer.enabled = false;
                return;
            }
            _blockShieldRenderer.enabled = _isBlocking;
            if (_isBlocking)
            {
                // Cian brillante con 2 bloqueos disponibles, dorado/ámbar cuando solo queda 1 bloqueo
                Color c = _blocksRemaining >= 2 ? ProceduralAssetBuilder.SaberCyanGlow : ProceduralAssetBuilder.MadridGold;
                c.a = 0.78f + Mathf.Sin(Time.time * 18f) * 0.14f;
                _blockShieldRenderer.color = c;
            }
        }

        private void ApplyDamage(int amount, Vector2 knockback)
        {
            GameManager.Instance?.ModifyHealth(-amount);
            AudioManager.Instance?.PlaySfx(SfxType.Damage);
            LevelManager.Instance?.TriggerCameraShake(0.22f, 0.18f);
            RuntimeVfxFactory.Burst(transform.position, new Color(1f, 0.25f, 0.3f), 14, 4f, 0.35f, 0.4f);

            _rb.SetVelocity(knockback);
            _stunnedUntil = Time.time + hurtStunTime;
            _invulnerableUntil = Time.time + invulnerabilityTime;
            PlayPose(MisifuPose.Hurt, 0.3f);

            if (HasSpriteAnimator)
            {
                if (IsAlive)
                {
                    animator.SetTrigger(AnimHurt);
                }
                else
                {
                    // Garantiza que SIEMPRE se reproduzca completa la animación de muerte sin que otro estado la corte
                    _isBlocking = false;
                    UpdateBlockShieldVisual();
                    animator.ResetTrigger(AnimHurt);
                    animator.ResetTrigger(AnimDash);
                    animator.ResetTrigger(AnimHeavyAttack);
                    animator.ResetTrigger(AnimShoot);
                    animator.ResetTrigger(AnimDoubleJump);
                    animator.ResetTrigger(AnimShieldHit1);
                    animator.ResetTrigger(AnimShieldBreak);
                    animator.SetInteger(AnimAttackStep, 0);
                    animator.SetBool(AnimIsRunning, false);
                    animator.SetBool(AnimIsBlocking, false);
                    animator.SetTrigger(AnimDie);
                    animator.Play("Death", 0, 0f);
                }
            }
        }

        private void HandleFallOutOfLevel()
        {
            ApplyDamage(1, Vector2.zero);
            if (IsAlive) Respawn();
        }

        public void Respawn()
        {
            GameManager gm = GameManager.Instance;
            transform.position = (gm != null && gm.HasActiveCheckpoint) ? gm.ActiveCheckpointPosition : _spawnPoint;
            _rb.SetVelocity(Vector2.zero);
            _stunnedUntil = 0f;
            _pose = MisifuPose.None;
            _invulnerableUntil = Time.time + invulnerabilityTime * 1.4f;

            // Reinicia el Animator inmediatamente al estado base Idle para no revivir tumbado en Death
            if (HasSpriteAnimator)
            {
                animator.ResetTrigger(AnimDie);
                animator.ResetTrigger(AnimHurt);
                animator.ResetTrigger(AnimDash);
                animator.ResetTrigger(AnimHeavyAttack);
                animator.ResetTrigger(AnimShoot);
                animator.ResetTrigger(AnimDoubleJump);
                animator.ResetTrigger(AnimShieldHit1);
                animator.ResetTrigger(AnimShieldBreak);
                animator.SetInteger(AnimAttackStep, 0);
                animator.SetBool(AnimIsRunning, false);
                animator.SetBool(AnimIsGrounded, true);
                animator.SetBool(AnimIsBlocking, false);
                animator.SetInteger(AnimBlocksRemaining, maxConsecutiveBlocks);
                animator.Rebind();
                animator.Play("Idle", 0, 0f);
                animator.Update(0f);
            }

            RuntimeVfxFactory.Burst(transform.position, ProceduralAssetBuilder.SaberCyanGlow, 22, 4.5f, 0.4f, 0.55f);
            AudioManager.Instance?.PlaySfx(SfxType.Pickup);
        }

        #endregion

        #region Visual: camisa, Daytona y animación procedural

        private void ApplyOutfit(bool wearingRealMadrid)
        {
            // Si Misifú usa sprites reales con Animator (que ya incluyen la camisa), no sobrescribir el sprite
            if (HasSpriteAnimator || bodyRenderer == null) return;
            Sprite target = wearingRealMadrid && madridSprite != null ? madridSprite : baseSprite;
            if (target != null) bodyRenderer.sprite = target;
            if (wearingRealMadrid)
                RuntimeVfxFactory.Burst(transform.position, ProceduralAssetBuilder.MadridGold, 20, 3.5f, 0.35f, 0.6f);
        }

        private void AnimateVisual()
        {
            if (visualRoot == null) return;

            UpdateAnimatorParameters();

            // Si tiene Animator con sprites reales: volteo limpio en X manteniendo los pies fijos en el suelo
            if (HasSpriteAnimator)
            {
                visualRoot.localScale = new Vector3(_visualBaseScale.x * _facing, _visualBaseScale.y, 1f);
                visualRoot.localPosition = _visualBaseLocalPos;
                visualRoot.localRotation = Quaternion.identity;

                Color realCol = _bodyBaseColor;
                if (_pose == MisifuPose.Hurt && Time.time - _poseStartTime < _poseDuration)
                    realCol = Color.Lerp(_bodyBaseColor, new Color(1f, 0.35f, 0.35f), 0.7f);
                if (IsInvulnerable && _pose != MisifuPose.Dash)
                    realCol.a = (Mathf.FloorToInt(Time.time * 20f) % 2 == 0) ? 0.35f : 1f;
                bodyRenderer.color = realCol;
                return;
            }

            float dt = Time.deltaTime;
            Vector2 v = _rb.GetVelocity();
            float sx = 1f, sy = 1f, posY = 0f, lean = 0f;

            if (IsGrounded)
            {
                float speed01 = Mathf.Clamp01(Mathf.Abs(v.x) / maxRunSpeed);
                if (speed01 > 0.1f)
                {
                    // Ciclo de carrera con rebote y estiramiento
                    _runCycle += dt * Mathf.Lerp(8f, 18f, speed01);
                    float s = Mathf.Sin(_runCycle);
                    posY += Mathf.Abs(s) * 0.12f * speed01;
                    sx += s * 0.05f * speed01;
                    sy -= s * 0.05f * speed01;
                    lean = -6f * speed01;
                }
                else
                {
                    // Respiración en idle
                    float breath = Mathf.Sin(Time.time * 3f);
                    sy += breath * 0.025f;
                    sx -= breath * 0.015f;
                }
            }
            else
            {
                // Estiramiento al subir, compresión al caer
                float stretch = Mathf.Clamp(v.y / jumpVelocity, -1f, 1f);
                sy += stretch * 0.15f;
                sx -= stretch * 0.10f;
                lean = Mathf.Clamp(-Mathf.Abs(v.x) * 0.8f, -10f, 0f);
            }

            // Aplastamiento al aterrizar
            if (_landSquash > 0f)
            {
                sx += _landSquash * 0.3f;
                sy -= _landSquash * 0.3f;
                _landSquash = Mathf.MoveTowards(_landSquash, 0f, dt * 5f);
            }

            // Poses de acción (sable, disparo, dash, daño)
            float poseT = (Time.time - _poseStartTime) / _poseDuration;
            if (_pose != MisifuPose.None && poseT < 1f)
            {
                float w = Mathf.Sin(poseT * Mathf.PI);
                switch (_pose)
                {
                    case MisifuPose.Slash: sx += 0.15f * w; sy -= 0.08f * w; lean -= 12f * w; break;
                    case MisifuPose.HeavySlash: sx += 0.28f * w; sy -= 0.16f * w; lean -= 20f * w; break;
                    case MisifuPose.Shoot: sx -= 0.08f * w; lean += 6f * w; break;
                    case MisifuPose.Dash: sx += 0.45f * w; sy -= 0.30f * w; break;
                    case MisifuPose.Hurt: sx -= 0.15f * w; sy += 0.15f * w; lean += 15f * w; break;
                }
            }
            else
            {
                _pose = MisifuPose.None;
            }

            _currentLean = Mathf.Lerp(_currentLean, lean * _facing, dt * 18f);

            visualRoot.localScale = new Vector3(_visualBaseScale.x * sx * _facing, _visualBaseScale.y * sy, 1f);
            visualRoot.localPosition = _visualBaseLocalPos + new Vector3(0f, posY + (sy - 1f) * _visualHalfHeight, 0f);
            visualRoot.localRotation = Quaternion.Euler(0f, 0f, _currentLean);

            // Parpadeo de invulnerabilidad + destello rojo al recibir daño
            Color c = _bodyBaseColor;
            if (_pose == MisifuPose.Hurt) c = Color.Lerp(_bodyBaseColor, new Color(1f, 0.35f, 0.35f), 0.7f);
            if (IsInvulnerable && _pose != MisifuPose.Dash)
                c.a = (Mathf.FloorToInt(Time.time * 20f) % 2 == 0) ? 0.35f : 1f;
            bodyRenderer.color = c;

            // Destello periódico del Daytona rose gold
            if (daytonaRenderer != null)
            {
                float glint = Mathf.Repeat(Time.time, 3f) < 0.15f ? 1.25f : 1f;
                daytonaRenderer.transform.localScale = _daytonaBaseScale * glint;
            }
        }

        #endregion

        #region Auto-configuración

        private void AutoWire()
        {
            if (visualRoot == null) visualRoot = transform.FindDeep("Visual");
            if (visualRoot == null)
            {
                GameObject visual = new GameObject("Visual");
                visual.transform.SetParent(transform, false);
                visualRoot = visual.transform;

                SpriteRenderer rootRenderer = GetComponent<SpriteRenderer>();
                SpriteRenderer sr = visual.AddComponent<SpriteRenderer>();
                if (rootRenderer != null)
                {
                    sr.sprite = rootRenderer.sprite;
                    sr.sortingLayerID = rootRenderer.sortingLayerID;
                    sr.sortingOrder = rootRenderer.sortingOrder;
                    rootRenderer.enabled = false;
                }
                else
                {
                    sr.sortingOrder = 10;
                }
            }

            if (bodyRenderer == null) bodyRenderer = visualRoot.GetComponent<SpriteRenderer>();
            if (bodyRenderer == null)
            {
                bodyRenderer = visualRoot.gameObject.AddComponent<SpriteRenderer>();
                bodyRenderer.sortingOrder = 10;
            }

            if (animator == null) animator = visualRoot.GetComponent<Animator>();
            if (animator == null) animator = GetComponentInChildren<Animator>();

            if (HasSpriteAnimator && daytonaRenderer != null)
                daytonaRenderer.enabled = false;

            if (baseSprite == null)
                baseSprite = bodyRenderer.sprite != null
                    ? bodyRenderer.sprite
                    : ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateMisifuTexture(false));
            if (madridSprite == null)
                madridSprite = ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateMisifuTexture(true));
            if (bodyRenderer.sprite == null)
                bodyRenderer.sprite = baseSprite;

            if (daytonaRenderer == null)
            {
                Transform t = transform.FindDeep("Daytona");
                if (t != null) daytonaRenderer = t.GetComponent<SpriteRenderer>();
            }
            if (daytonaRenderer == null)
            {
                GameObject watch = new GameObject("Daytona");
                watch.transform.SetParent(visualRoot, false);
                watch.transform.localPosition = new Vector3(0.5f, -0.28f, 0f);
                watch.transform.localScale = Vector3.one * 0.3f;
                daytonaRenderer = watch.AddComponent<SpriteRenderer>();
                daytonaRenderer.sprite = ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateDaytonaWatchTexture());
                daytonaRenderer.sortingOrder = bodyRenderer.sortingOrder + 2;
            }

            if (groundCheck == null) groundCheck = transform.FindDeep("GroundCheck");
            if (groundCheck == null)
            {
                GameObject check = new GameObject("GroundCheck");
                check.transform.SetParent(transform, false);
                Collider2D col = GetComponent<Collider2D>();
                float bottom = col.bounds.min.y - transform.position.y;
                check.transform.localPosition = new Vector3(0f, bottom, 0f);
                groundCheck = check.transform;
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (groundCheck == null) return;
            Gizmos.color = IsGrounded ? Color.green : Color.yellow;
            Gizmos.DrawWireCube(groundCheck.position, groundCheckSize);
        }

        #endregion
    }
}
