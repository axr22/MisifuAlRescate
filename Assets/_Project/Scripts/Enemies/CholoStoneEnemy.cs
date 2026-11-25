using System.Collections;
using UnityEngine;
using MisifuAlRescate.Combat;
using MisifuAlRescate.Core;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.Enemies
{
    /// <summary>
    /// Cholos (Enemigo a distancia — Capítulos 2 y 3).
    /// Mantienen distancia media y lanzan piedras en trayectoria parabólica con animación
    /// de carga y lanzamiento. Obligan a usar el dash con tronco, desviar con sable o usar la Ray Gun.
    /// </summary>
    public class CholoStoneEnemy : EnemyBase
    {
        [Header("Ataque con Piedras")]
        [SerializeField] private Projectile stonePrefab;
        [SerializeField] private Transform throwPoint;
        [SerializeField] private float preferredMinRange = 3.2f;
        [SerializeField] private float throwRange = 10.5f;
        [SerializeField] private float throwCooldown = 1.9f;
        [SerializeField] private float windupDuration = 0.42f;
        [SerializeField] private float stoneSpeedX = 8.5f;
        [SerializeField] private float stoneArcY = 5.2f;
        [SerializeField] private int stoneDamage = 1;

        private float _nextThrowTime;
        private bool _throwing;
        private static Sprite _runtimeStoneSprite;

        protected override void Awake()
        {
            maxHealth = 3;
            moveSpeed = 2.4f;
            detectionRange = 11.5f;
            scoreValue = 90;
            base.Awake();

            if (throwPoint == null)
            {
                GameObject tp = new GameObject("ThrowPoint");
                tp.transform.SetParent(transform, false);
                tp.transform.localPosition = new Vector3(0.45f, 0.35f, 0f);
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
                {
                    // Retrocede para mantener distancia de tiro
                    SetHorizontalVelocity(-Facing * moveSpeed);
                }
                else
                {
                    SetHorizontalVelocity(0f);
                }

                if (Time.time >= _nextThrowTime)
                    StartCoroutine(ThrowStoneRoutine());
            }
            else
            {
                Patrol();
            }
        }

        private IEnumerator ThrowStoneRoutine()
        {
            _throwing = true;
            _nextThrowTime = Time.time + throwCooldown;
            SetHorizontalVelocity(0f);
            FaceTarget();

            // Animación de carga antes de lanzar la piedra
            float t = 0f;
            while (t < windupDuration)
            {
                if (Dead) yield break;
                t += Time.deltaTime;
                TelegraphFactor = Mathf.Clamp01(t / windupDuration);
                yield return null;
            }
            TelegraphFactor = 0f;
            ActionPoseTimer = 0.25f;

            Vector3 spawnPos = throwPoint != null
                ? transform.position + new Vector3(Facing * 0.55f, 0.35f, 0f)
                : transform.position + Vector3.up * 0.35f;

            Projectile stone = stonePrefab != null
                ? Instantiate(stonePrefab, spawnPos, Quaternion.identity)
                : BuildRuntimeStone(spawnPos);

            // Ajusta ligeramente la velocidad horizontal según la distancia a Misifu
            float dx = TargetPlayer != null ? Mathf.Abs(TargetPlayer.transform.position.x - transform.position.x) : 6f;
            float speedX = Mathf.Clamp(dx * 1.15f, 6.0f, stoneSpeedX + 2.5f);
            stone.Launch(new Vector2(Facing * speedX, stoneArcY), "Player", stoneDamage, 1.4f);

            AudioManager.Instance?.PlaySfx(SfxType.Piedra);
            RuntimeVfxFactory.Burst(spawnPos, new Color(0.75f, 0.72f, 0.68f), 6, 2.5f, 0.22f, 0.25f);

            yield return new WaitForSeconds(0.25f);
            _throwing = false;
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
            rb.gravityScale = 1.4f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.22f;

            return go.AddComponent<Projectile>();
        }
    }
}
