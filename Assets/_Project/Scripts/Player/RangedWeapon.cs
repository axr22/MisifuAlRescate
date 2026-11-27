using UnityEngine;
using MisifuAlRescate.Combat;
using MisifuAlRescate.Core;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.Player
{
    /// <summary>
    /// Ray Gun estilo Call of Duty Zombies: se desbloquea en el Capítulo 2, consume munición
    /// (recargable golpeando con el sable), dispara rayos verdes con retroceso y destello.
    /// </summary>
    [RequireComponent(typeof(PlayerMisifu))]
    public class RangedWeapon : MonoBehaviour
    {
        [Header("Referencias")]
        [SerializeField] private SpriteRenderer rayGunRenderer;
        [SerializeField] private Transform muzzle;
        [SerializeField] private Projectile projectilePrefab;

        [Header("Disparo")]
        [SerializeField] private int damage = 2;
        [SerializeField] private float projectileSpeed = 18f;
        [SerializeField] private float cooldown = 0.22f;
        [SerializeField] private float recoilPush = 1.2f;

        private PlayerMisifu _player;
        private float _nextShotTime;
        private float _recoil;
        private Vector3 _gunBaseLocalPos;
        private static Sprite _runtimeBulletSprite;

        private void Awake()
        {
            _player = GetComponent<PlayerMisifu>();
        }

        private void OnEnable()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnRayGunUnlocked += SetGunVisible;
        }

        private void OnDisable()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnRayGunUnlocked -= SetGunVisible;
        }

        private void Start()
        {
            AutoWire();
            _gunBaseLocalPos = rayGunRenderer.transform.localPosition;
            SetGunVisible(GameManager.Instance != null && GameManager.Instance.HasRayGun);
        }

        private void Update()
        {
            if (rayGunRenderer != null && rayGunRenderer.enabled)
            {
                // Retroceso visual del arma
                _recoil = Mathf.MoveTowards(_recoil, 0f, Time.deltaTime * 8f);
                rayGunRenderer.transform.localPosition = _gunBaseLocalPos + Vector3.left * (_recoil * 0.15f);
            }

            if (PlayerMisifu.IsGameplayFrozen || !_player.CanAct || _player.IsMovementLocked) return;

            if (MisifuInput.ShootPressed && Time.time >= _nextShotTime)
                TryShoot();
        }

        private void TryShoot()
        {
            GameManager gm = GameManager.Instance;
            if (gm == null || !gm.HasRayGun) return;

            _nextShotTime = Time.time + cooldown;

            if (!gm.ConsumeRayGunAmmo(1))
            {
                // Sin munición: chasquido de humo gris (pista para usar el sable y recargar)
                RuntimeVfxFactory.Burst(muzzle.position, new Color(0.6f, 0.6f, 0.6f, 0.7f), 5, 1f, 0.25f, 0.3f);
                _nextShotTime += 0.15f;
                return;
            }

            int dir = _player.FacingDirection;
            Projectile bullet = projectilePrefab != null
                ? Instantiate(projectilePrefab, muzzle.position, Quaternion.identity)
                : BuildRuntimeBullet(muzzle.position);

            bullet.Launch(new Vector2(dir * projectileSpeed, 0f), "Enemy", damage, 0f);

            AudioManager.Instance?.PlaySfx(SfxType.RayGun);
            RuntimeVfxFactory.Burst(muzzle.position, ProceduralAssetBuilder.RayGunGreen, 10, 4f, 0.35f, 0.2f);
            _player.PlayPose(MisifuPose.Shoot, 0.15f);
            _player.TriggerAnimatorShoot();
            _recoil = 1f;

            if (_player.IsGrounded)
            {
                Vector2 v = _player.Body.GetVelocity();
                v.x -= dir * recoilPush;
                _player.Body.SetVelocity(v);
            }
        }

        private void SetGunVisible(bool visible)
        {
            if (rayGunRenderer == null) return;
            // Si Misifú usa sprites reales con Animator (ya dibujan la Ray Gun), mantener oculto el placeholder
            if (_player != null && _player.HasSpriteAnimator)
            {
                rayGunRenderer.enabled = false;
                return;
            }
            bool wasVisible = rayGunRenderer.enabled;
            rayGunRenderer.enabled = visible;
            if (visible && !wasVisible && Time.timeSinceLevelLoad > 0.5f)
                RuntimeVfxFactory.Burst(rayGunRenderer.transform.position, ProceduralAssetBuilder.RayGunGreen, 24, 3.5f, 0.35f, 0.7f);
        }

        private static Projectile BuildRuntimeBullet(Vector3 position)
        {
            if (_runtimeBulletSprite == null)
                _runtimeBulletSprite = ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateRayGunBulletTexture());

            GameObject go = new GameObject("RayGunBullet");
            go.transform.position = position;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = _runtimeBulletSprite;
            sr.sortingOrder = 20;

            Rigidbody2D rb = go.AddComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;

            CircleCollider2D col = go.AddComponent<CircleCollider2D>();
            col.isTrigger = true;
            col.radius = 0.18f;

            return go.AddComponent<Projectile>();
        }

        private void AutoWire()
        {
            Transform visual = _player.VisualRoot != null ? _player.VisualRoot : transform;

            if (rayGunRenderer == null)
            {
                Transform t = transform.FindDeep("RayGun");
                if (t != null) rayGunRenderer = t.GetComponent<SpriteRenderer>();
            }
            if (rayGunRenderer == null)
            {
                GameObject gun = new GameObject("RayGun");
                gun.transform.SetParent(visual, false);
                gun.transform.localPosition = new Vector3(0.3f, -0.1f, 0f);
                gun.transform.localScale = Vector3.one * 0.55f;
                rayGunRenderer = gun.AddComponent<SpriteRenderer>();
                rayGunRenderer.sprite = ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateRayGunTexture());
                rayGunRenderer.sortingOrder = _player.BodySortingOrder + 3;
            }

            if (muzzle == null) muzzle = transform.FindDeep("Muzzle");
            if (muzzle == null)
            {
                GameObject m = new GameObject("Muzzle");
                m.transform.SetParent(rayGunRenderer.transform, false);
                m.transform.localPosition = new Vector3(0.8f, 0f, 0f);
                muzzle = m.transform;
            }
        }
    }
}
