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
        Checkpoint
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
        private bool _collected;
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
            Collider2D col = GetComponent<Collider2D>();
            col.isTrigger = true;
            _sr = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (_collected) return;
            float offset = Mathf.Sin(Time.time * bobSpeed + _origin.x) * bobAmplitude;
            transform.position = _origin + Vector3.up * offset;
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
                    gm?.SetCheckpoint(transform.position + Vector3.up * 0.5f);
                    fxColor = ProceduralAssetBuilder.SaberCyanGlow;
                    if (_sr != null) _sr.color = ProceduralAssetBuilder.SaberCyanGlow;
                    break;
            }

            AudioManager.Instance?.PlaySfx(SfxType.Pickup);
            RuntimeVfxFactory.Burst(transform.position, fxColor, 18, 4.5f, 0.35f, 0.5f);

            if (!string.IsNullOrEmpty(cutsceneKeyOnPickup))
            {
                LevelManager.Instance?.PlayStoryCutscene(cutsceneKeyOnPickup);
            }

            if (type != CollectibleType.Checkpoint)
                Destroy(gameObject);
        }
    }
}
