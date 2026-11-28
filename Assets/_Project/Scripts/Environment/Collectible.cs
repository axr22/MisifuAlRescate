using UnityEngine;
using MisifuAlRescate.Core;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.Environment
{
    public enum CollectibleType
    {
        PointsItem,
        HealHeart,
        ExtraHeart,
        RayGunPickup,
        RealMadridShirt,
        Checkpoint,
        LevelStar
    }

    /// <summary>
    /// Coleccionables e interactivos de "Misifu al rescate":
    /// monedas/emblemas de puntaje, corazones de curación, corazones extra (Cap. 3),
    /// Ray Gun (Cap. 2), camisa del Real Madrid (cierre Cap. 1) y checkpoints.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class Collectible : MonoBehaviour
    {
        [SerializeField] private CollectibleType type = CollectibleType.PointsItem;
        [SerializeField] private int value = 100;
        [SerializeField] private float bobAmplitude = 0.16f;
        [SerializeField] private float bobSpeed = 3.2f;
        [SerializeField] private string cutsceneKeyOnPickup = "";

        private Vector3 _origin;
        private Vector3 _baseScale;
        private bool _collected;
        private float _checkpointPulseTimer;
        private SpriteRenderer _sr;

        public CollectibleType Type => type;

        public void Configure(CollectibleType newType, int newValue, string cutsceneKey = "")
        {
            type = newType;
            value = newValue;
            cutsceneKeyOnPickup = cutsceneKey;
        }

        private void Awake()
        {
            _origin = transform.position;
            _baseScale = transform.localScale;
            Collider2D col = GetComponent<Collider2D>();
            col.isTrigger = true;
            _sr = GetComponent<SpriteRenderer>();

            if (type == CollectibleType.Checkpoint && _sr != null && _sr.sprite == null)
                _sr.sprite = ProceduralAssetBuilder.TextureToSprite(ProceduralAssetBuilder.CreateCheckpointFlagTexture());
        }

        private void Update()
        {
            if (type == CollectibleType.Checkpoint)
            {
                // El checkpoint permanece plantado en el suelo; al activarse hace un rebote elástico y brilla en verde/cian
                if (_checkpointPulseTimer > 0f)
                {
                    _checkpointPulseTimer -= Time.deltaTime;
                    float w = Mathf.Sin(Mathf.Clamp01(_checkpointPulseTimer / 0.35f) * Mathf.PI);
                    transform.localScale = new Vector3(_baseScale.x * (1f + 0.18f * w), _baseScale.y * (1f + 0.25f * w), 1f);
                }
                else
                {
                    transform.localScale = _baseScale;
                }
                return;
            }

            if (_collected) return;
            float offset = Mathf.Sin(Time.time * bobSpeed + _origin.x) * bobAmplitude;
            transform.position = _origin + Vector3.up * offset;

            if (type == CollectibleType.LevelStar)
            {
                float pulse = 1f + Mathf.Sin(Time.time * 4.5f) * 0.08f;
                transform.localScale = _baseScale * pulse;
                transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 2.8f) * 10f);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_collected || !other.CompareTag("Player")) return;
            _collected = true;

            GameManager gm = GameManager.Instance;
            Color fxColor = ProceduralAssetBuilder.MadridGold;

            switch (type)
            {
                case CollectibleType.PointsItem:
                    gm?.AddScore(value);
                    fxColor = ProceduralAssetBuilder.MadridGold;
                    break;

                case CollectibleType.HealHeart:
                    gm?.ModifyHealth(Mathf.Max(1, value));
                    gm?.AddScore(50);
                    fxColor = new Color(1f, 0.25f, 0.35f);
                    break;

                case CollectibleType.ExtraHeart:
                    gm?.AddExtraHeartContainer(Mathf.Max(1, value), true);
                    gm?.AddScore(150);
                    fxColor = new Color(1f, 0.25f, 0.45f);
                    break;

                case CollectibleType.RayGunPickup:
                    gm?.UnlockRayGun(12);
                    gm?.AddScore(200);
                    fxColor = ProceduralAssetBuilder.RayGunGreen;
                    break;

                case CollectibleType.RealMadridShirt:
                    gm?.UnlockRealMadridShirt();
                    gm?.AddScore(250);
                    fxColor = ProceduralAssetBuilder.MadridWhite;
                    break;

                case CollectibleType.Checkpoint:
                    gm?.SetCheckpoint(transform.position + Vector3.up * 0.6f);
                    fxColor = ProceduralAssetBuilder.RayGunGreen;
                    _checkpointPulseTimer = 0.35f;
                    if (_sr != null) _sr.color = new Color(0.35f, 1f, 0.55f, 1f);
                    break;

                case CollectibleType.LevelStar:
                    gm?.CollectLevelStar();
                    gm?.AddScore(Mathf.Max(300, value));
                    fxColor = ProceduralAssetBuilder.MadridGold;
                    break;
            }

            AudioManager.Instance?.PlaySfx(SfxType.Pickup);
            RuntimeVfxFactory.Burst(transform.position, fxColor, 18, 4.5f, 0.35f, 0.5f);

            if (type != CollectibleType.Checkpoint)
                Destroy(gameObject);
        }
    }
}
