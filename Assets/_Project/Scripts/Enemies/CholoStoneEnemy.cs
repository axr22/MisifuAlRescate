using System.Collections;
using UnityEngine;
using MisifuAlRescate.Combat;
using MisifuAlRescate.Core;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.Enemies
{
    /// <summary>
    /// Cholos (Enemigo a distancia — Capítulos 2 y 3).
    /// Vida reducida (2 golpes normales o 1 ataque fuerte).
    /// Apuntan y lanzan piedras en trayectoria parabólica hacia la posición real de Misifu
    /// hasta impactar o salir de la pantalla, sin desaparecer antes de tiempo.
    /// </summary>
    public class CholoStoneEnemy : EnemyBase
    {
        [Header("Ataque con Piedras")]
        [SerializeField] private Projectile stonePrefab;
        [SerializeField] private Transform throwPoint;
        [SerializeField] private float preferredMinRange = 3.2f;
        [SerializeField] private float throwRange = 12f;
        [SerializeField] private float throwCooldown = 1.9f;
        [SerializeField] private float windupDuration = 0.42f;
        [SerializeField] private float stoneGravityScale = 0.85f;
        [SerializeField] private float minFlightTime = 0.45f;
        [SerializeField] private float maxFlightTime = 0.95f;
        [SerializeField] private int stoneDamage = 1;

        [Header("Sprites Reales (Idle, Walk, Attack, Death)")]
        [SerializeField] private Sprite idleSprite;
        [SerializeField] private Sprite[] walkSprites;
        [SerializeField] private Sprite pickupSprite;
        [SerializeField] private Sprite windupSprite;
        [SerializeField] private Sprite throwSprite;
        [SerializeField] private Sprite[] deathSprites;

        private float _nextThrowTime;
        private bool _throwing;
        private float _walkAnimTimer;
        private int _walkFrameIndex;
        private static Sprite _runtimeStoneSprite;

        protected override void Awake()
        {
            // Balance: vida reducida (2 golpes normales o 1 ataque fuerte)
            maxHealth = 2;
            moveSpeed = 2.4f;
            detectionRange = 13f;
            scoreValue = 90;
            base.Awake();

            if (idleSprite != null && bodyRenderer != null)
                bodyRenderer.sprite = idleSprite;

            if (throwPoint == null)
            {
                GameObject tp = new GameObject("ThrowPoint");
                tp.transform.SetParent(transform, false);
                tp.transform.localPosition = new Vector3(0.55f, 0.45f, 0f);
                throwPoint = tp.transform;
            }
        }

        protected override Sprite CreateFallbackSprite()
        {
            return ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateCholoTexture());
        }

        protected override void UpdateAI(float dt)
        {
            if (_throwing) return;

            float dist = DistanceToPlayer();
            if (dist <= throwRange)
            {
                FaceTarget();

                if (dist < preferredMinRange)
                    MoveSafely(-Facing * moveSpeed, allowSafeDrop: false);
                else
                    SetHorizontalVelocity(0f);

                if (Time.time >= _nextThrowTime)
                    StartCoroutine(ThrowStoneRoutine());
            }
            else
            {
                Patrol();
            }

            // Animación real de caminata (5 frames) o Idle cuando no está lanzando piedra
            if (bodyRenderer != null)
            {
                float speedX = Mathf.Abs(Rb.GetVelocity().x);
                if (speedX > 0.2f && walkSprites != null && walkSprites.Length > 0)
                {
                    _walkAnimTimer += dt * 10f;
                    if (_walkAnimTimer >= 1f)
                    {
                        _walkAnimTimer -= 1f;
                        _walkFrameIndex = (_walkFrameIndex + 1) % walkSprites.Length;
                    }
                    bodyRenderer.sprite = walkSprites[_walkFrameIndex];
                }
                else if (idleSprite != null)
                {
                    bodyRenderer.sprite = idleSprite;
                }
            }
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

            // Desactiva colisiones para que Misifú no choque con el Cholo mientras cae derrotado
            Collider2D col = GetComponent<Collider2D>();
            if (col != null) col.enabled = false;
            Rb.bodyType = RigidbodyType2D.Kinematic;
            Rb.SetVelocity(Vector2.zero);

            GameManager.Instance?.AddScore(scoreValue);
            RuntimeVfxFactory.Burst(transform.position, new Color(0.85f, 0.78f, 0.66f), 16, 4.5f, 0.4f, 0.5f, 0.3f);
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
                yield return new WaitForSeconds(i == deathSprites.Length - 1 ? 0.35f : 0.11f);
            }

            // Fade out suave tirado en el suelo
            float fade = 0.25f;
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

        private IEnumerator ThrowStoneRoutine()
        {
            _throwing = true;
            _nextThrowTime = Time.time + throwCooldown;
            SetHorizontalVelocity(0f);
            FaceTarget();

            float t = 0f;
            while (t < windupDuration)
            {
                if (Dead) yield break;
                t += Time.deltaTime;
                float p = Mathf.Clamp01(t / windupDuration);
                TelegraphFactor = p;

                // Secuencia real de ataque: 1) agacharse por piedra -> 2) alzar piedra atrás
                if (bodyRenderer != null)
                {
                    if (p < 0.45f && pickupSprite != null) bodyRenderer.sprite = pickupSprite;
                    else if (p >= 0.45f && windupSprite != null) bodyRenderer.sprite = windupSprite;
                }
                yield return null;
            }
            TelegraphFactor = 0f;
            ActionPoseTimer = 0.30f;

            // 3) Frame de lanzamiento con brazo extendido
            if (bodyRenderer != null && throwSprite != null)
                bodyRenderer.sprite = throwSprite;

            Vector3 spawnPos = transform.position + new Vector3(Facing * 0.65f, 0.45f, 0f);

            Projectile stone = stonePrefab != null
                ? Instantiate(stonePrefab, spawnPos, Quaternion.identity)
                : BuildRuntimeStone(spawnPos);

            Vector2 launchVelocity = ComputeBallisticVelocity(spawnPos);
            stone.Launch(launchVelocity, "Player", stoneDamage, stoneGravityScale, gameObject);

            AudioManager.Instance?.PlaySfx(SfxType.Piedra);
            RuntimeVfxFactory.Burst(spawnPos, new Color(0.75f, 0.72f, 0.68f), 6, 2.5f, 0.22f, 0.25f);

            yield return new WaitForSeconds(0.32f);

            // Regresar a pose Idle apuntando
            if (bodyRenderer != null && idleSprite != null)
                bodyRenderer.sprite = idleSprite;

            _throwing = false;
        }

        /// <summary>
        /// Calcula la velocidad parabólica exacta para que la piedra viaje hacia la posición actual de Misifu.
        /// </summary>
        private Vector2 ComputeBallisticVelocity(Vector3 spawnPos)
        {
            if (TargetPlayer == null)
                return new Vector2(Facing * 9f, 3.5f);

            Vector3 targetPos = TargetPlayer.transform.position + Vector3.up * 0.15f;
            Vector2 delta = targetPos - spawnPos;
            float dist = delta.magnitude;
            float flightTime = Mathf.Clamp(dist / 11f, minFlightTime, maxFlightTime);

            float g = Mathf.Abs(Physics2D.gravity.y) * stoneGravityScale;
            float vx = delta.x / flightTime;
            float vy = (delta.y + 0.5f * g * flightTime * flightTime) / flightTime;

            return new Vector2(vx, vy);
        }

        private static Projectile BuildRuntimeStone(Vector3 position)
        {
            if (_runtimeStoneSprite == null)
                _runtimeStoneSprite = ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreatePiedraTexture());

            GameObject go = new GameObject("PFB_Piedra");
            go.transform.position = position;
            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = _runtimeStoneSprite;
            sr.sortingOrder = 18;

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0.85f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.22f;

            return go.AddComponent<Projectile>();
        }
    }
}
