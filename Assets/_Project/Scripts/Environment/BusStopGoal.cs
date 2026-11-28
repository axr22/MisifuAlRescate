using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using MisifuAlRescate.Core;
using MisifuAlRescate.Player;
using MisifuAlRescate.Tools;
using MisifuAlRescate.UI;

namespace MisifuAlRescate.Environment
{
    /// <summary>
    /// Meta de nivel "La Parada del Camión":
    /// Un camión urbano estacionado con un Trigger en la puerta. Al entrar Misifú,
    /// oculta al jugador, enciende humo de escape, arranca el camión hacia la derecha
    /// con un fade out suave y carga el siguiente nivel (o la pantalla de victoria en Cap. 3).
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class BusStopGoal : MonoBehaviour
    {
        [Header("Configuración de Transición")]
        [SerializeField] private bool isFinalVictoryBus;
        [SerializeField] private bool requireBossDefeated;
        [SerializeField] private Transform busVisualRoot;
        [SerializeField] private float driveDuration = 1.35f;
        [SerializeField] private float driveAcceleration = 16f;

        private bool _triggered;
        private bool _unlocked = true;

        public void Configure(bool finalVictory, bool waitForBoss, Transform busTransform)
        {
            isFinalVictoryBus = finalVictory;
            requireBossDefeated = waitForBoss;
            busVisualRoot = busTransform;
            _unlocked = !waitForBoss;
        }

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            col.isTrigger = true;
            _unlocked = !requireBossDefeated;
        }

        public void UnlockBus()
        {
            _unlocked = true;
            RuntimeVfxFactory.Burst(transform.position + Vector3.up * 1f, ProceduralAssetBuilder.MadridGold, 24, 5f, 0.45f, 0.7f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_triggered || !_unlocked || !other.CompareTag("Player")) return;

            PlayerMisifu player = other.GetComponentInParent<PlayerMisifu>();
            if (player == null || !player.IsAlive) return;

            _triggered = true;
            StartCoroutine(BoardBusAndDepartRoutine(player));
        }

        private IEnumerator BoardBusAndDepartRoutine(PlayerMisifu player)
        {
            // Desbloquear camisa del Real Madrid al terminar el Capítulo 1
            GameManager gm = GameManager.Instance;
            if (gm != null && gm.CurrentChapter == 1)
                gm.UnlockRealMadridShirt();

            // Misifú sube al camión: se bloquea el control y se oculta su sprite
            player.SetMovementLock(true);
            player.Body.SetVelocity(Vector2.zero);
            player.Body.simulated = false;
            if (player.VisualRoot != null)
                player.VisualRoot.gameObject.SetActive(false);

            AudioManager.Instance?.PlaySfx(SfxType.Pickup);
            RuntimeVfxFactory.Burst(transform.position, ProceduralAssetBuilder.SaberCyanCore, 16, 4f, 0.35f, 0.45f);

            // Overlay para fade out suave
            Image fadeOverlay = CreateFadeOverlay();

            Transform mover = busVisualRoot != null ? busVisualRoot : transform;
            Vector3 startPos = mover.position;
            float speed = 0f;
            float elapsed = 0f;
            float smokeTimer = 0f;

            while (elapsed < driveDuration)
            {
                float dt = Time.deltaTime;
                elapsed += dt;
                speed += driveAcceleration * dt;

                // Movimiento hacia la derecha con leve rebote de suspensión
                float bounce = Mathf.Sin(elapsed * 26f) * 0.04f;
                mover.position = new Vector3(mover.position.x + speed * dt, startPos.y + bounce, mover.position.z);

                smokeTimer += dt;
                if (smokeTimer >= 0.09f)
                {
                    smokeTimer = 0f;
                    Vector3 exhaustPos = mover.position + new Vector3(-2.6f, -0.8f, 0f);
                    RuntimeVfxFactory.Burst(exhaustPos, new Color(0.75f, 0.78f, 0.82f, 0.65f), 4, 2f, 0.45f, 0.5f, -0.3f);
                }

                // Fade out progresivo en la segunda mitad del arranque
                if (fadeOverlay != null)
                {
                    float fadeT = Mathf.Clamp01((elapsed - driveDuration * 0.35f) / (driveDuration * 0.65f));
                    fadeOverlay.color = new Color(0.02f, 0.02f, 0.05f, fadeT);
                }

                yield return null;
            }

            if (fadeOverlay != null && fadeOverlay.canvas != null)
                Destroy(fadeOverlay.canvas.gameObject);

            if (gm != null)
                gm.TriggerLevelComplete(isFinalVictoryBus);
            else if (isFinalVictoryBus)
                GameManager.Instance?.TriggerVictory();
            else
                GameManager.Instance?.LoadNextChapter();
        }

        private static Image CreateFadeOverlay()
        {
            Canvas canvas = MainMenuUI.CreateScreenCanvas("Canvas_BusFade", 100);
            GameObject go = new GameObject("FadeOverlay", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(canvas.transform, false);
            MainMenuUI.StretchFull(go.GetComponent<RectTransform>());
            Image img = go.GetComponent<Image>();
            img.color = new Color(0.02f, 0.02f, 0.05f, 0f);
            img.raycastTarget = false;
            return img;
        }
    }
}
