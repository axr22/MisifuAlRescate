using System;
using System.Collections;
using UnityEngine;
using MisifuAlRescate.Combat;
using MisifuAlRescate.Core;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.Player
{
    /// <summary>
    /// Dash de sustitución estilo Naruto: Misifu salta ~2 m en la dirección elegida, es invulnerable
    /// durante el movimiento, atraviesa enemigos y deja un tronco de madera con humo donde estaba.
    /// </summary>
    [RequireComponent(typeof(PlayerMisifu))]
    public class DashAbility : MonoBehaviour
    {
        [Header("Dash")]
        [SerializeField] private float dashDistance = 10.5f;
        [SerializeField] private float dashDuration = 0.22f;
        [SerializeField] private float cooldown = 0.55f;
        [SerializeField] private float exitSpeedFactor = 0.65f;
        [SerializeField] private float extraInvulnerability = 0.22f;
        [SerializeField] private bool allowAirDash = true;

        [Header("Tronco de sustitución")]
        [SerializeField] private TroncoDecoy troncoPrefab;

        private PlayerMisifu _player;
        private Rigidbody2D _rb;
        private float _nextDashTime;
        private bool _airDashUsed;
        private readonly RaycastHit2D[] _castHits = new RaycastHit2D[8];
        private ContactFilter2D _obstacleFilter;
        private static Sprite _runtimeTroncoSprite;

        public bool IsDashing { get; private set; }
        public float CooldownRemaining01 => Mathf.Clamp01((_nextDashTime - Time.time) / cooldown);
        public event Action OnDashStarted;

        private void Awake()
        {
            _player = GetComponent<PlayerMisifu>();
            _rb = GetComponent<Rigidbody2D>();
        }

        private void Start()
        {
            _obstacleFilter = new ContactFilter2D { useTriggers = false };
            _obstacleFilter.SetLayerMask(_player.GroundLayer);
        }

        private void Update()
        {
            if (_player.IsGrounded) _airDashUsed = false;
            if (IsDashing || PlayerMisifu.IsGameplayFrozen || !_player.CanAct || _player.IsMovementLocked) return;

            bool canUseInAir = allowAirDash && !_airDashUsed;
            if (MisifuInput.DashPressed && Time.time >= _nextDashTime && (_player.IsGrounded || canUseInAir))
                StartCoroutine(DashRoutine());
        }

        private IEnumerator DashRoutine()
        {
            float input = MisifuInput.Horizontal;
            int dir = Mathf.Abs(input) > 0.1f ? (input > 0f ? 1 : -1) : _player.FacingDirection;
            _player.FaceDirection(dir);

            float distance = ComputeSafeDistance(dir);
            Vector2 origin = _rb.position;
            Vector2 target = origin + Vector2.right * (dir * distance);
            bool startedGrounded = _player.IsGrounded;

            // Tronco + humo en el punto de partida (sustitución)
            SpawnTronco(origin, dir);
            RuntimeVfxFactory.Burst(origin, new Color(0.95f, 0.95f, 0.95f, 0.85f), 18, 3f, 0.6f, 0.5f, -0.2f);
            RuntimeVfxFactory.Burst(origin, new Color(0.55f, 0.35f, 0.18f), 8, 4f, 0.2f, 0.4f, 1.5f);

            IsDashing = true;
            OnDashStarted?.Invoke();
            _player.SetMovementLock(true);
            _player.GrantInvulnerability(dashDuration + extraInvulnerability);
            _player.PlayPose(MisifuPose.Dash, dashDuration + 0.06f);
            _player.TriggerAnimatorDash();
            AudioManager.Instance?.PlaySfx(SfxType.DashTronco);

            // Atravesar enemigos durante el dash
            int playerLayer = gameObject.layer;
            int enemyLayer = LayerMask.NameToLayer("Enemy");
            bool previousIgnore = enemyLayer >= 0 && Physics2D.GetIgnoreLayerCollision(playerLayer, enemyLayer);
            if (enemyLayer >= 0) Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, true);

            float storedGravity = _rb.gravityScale;
            _rb.gravityScale = 0f;
            _rb.SetVelocity(Vector2.zero);

            float t = 0f;
            while (t < dashDuration)
            {
                yield return new WaitForFixedUpdate();
                t += Time.fixedDeltaTime;
                float p = Mathf.Clamp01(t / dashDuration);
                float eased = 1f - (1f - p) * (1f - p);
                _rb.MovePosition(Vector2.Lerp(origin, target, eased));
            }

            _rb.gravityScale = storedGravity;
            _rb.SetVelocity(new Vector2(dir * _player.MaxRunSpeed * exitSpeedFactor, 0f));
            if (enemyLayer >= 0) Physics2D.IgnoreLayerCollision(playerLayer, enemyLayer, previousIgnore);

            RuntimeVfxFactory.Burst(_rb.position, new Color(0.95f, 0.95f, 0.95f, 0.6f), 8, 1.5f, 0.4f, 0.35f);

            _player.SetMovementLock(false);
            IsDashing = false;
            _nextDashTime = Time.time + cooldown;
            if (!startedGrounded) _airDashUsed = true;
        }

        /// <summary>Limita la distancia solo ante paredes verticales reales (ignora el suelo y enemigos).</summary>
        private float ComputeSafeDistance(int dir)
        {
            float safe = dashDistance;
            int count = _rb.Cast(Vector2.right * dir, _obstacleFilter, _castHits, dashDistance);
            for (int i = 0; i < count; i++)
            {
                Collider2D c = _castHits[i].collider;
                if (c == null || c.GetComponentInParent<IDamageable>() != null) continue;
                // Ignorar roces con la superficie del suelo para no acortar el dash
                if (Mathf.Abs(_castHits[i].normal.x) < 0.5f) continue;
                safe = Mathf.Min(safe, _castHits[i].distance - 0.05f);
            }
            return Mathf.Max(0f, safe);
        }

        private void SpawnTronco(Vector2 position, int dir)
        {
            TroncoDecoy tronco;
            if (troncoPrefab != null)
            {
                tronco = Instantiate(troncoPrefab, position, Quaternion.identity);
            }
            else
            {
                if (_runtimeTroncoSprite == null)
                    _runtimeTroncoSprite = ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateTroncoDashTexture());

                GameObject go = new GameObject("TroncoDash");
                go.transform.position = position;
                SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = _runtimeTroncoSprite;
                sr.sortingOrder = _player.BodySortingOrder - 1;
                tronco = go.AddComponent<TroncoDecoy>();
            }

            tronco.Initialize(_player.GroundLayer, dir);
        }
    }
}
