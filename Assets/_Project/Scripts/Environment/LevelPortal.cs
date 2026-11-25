using UnityEngine;
using MisifuAlRescate.Core;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.Environment
{
    /// <summary>
    /// Portal de fin de capítulo (o punto de rescate de Alexander al final del Capítulo 3).
    /// Dispara la viñeta narrativa estilo Cuphead y avanza al siguiente capítulo o victoria.
    /// </summary>
    [RequireComponent(typeof(Collider2D))]
    public class LevelPortal : MonoBehaviour
    {
        [SerializeField] private bool isAlexanderRescue;
        [SerializeField] private bool requireBossDefeated;
        [SerializeField] private string exitCutsceneKey = "";

        private bool _triggered;
        private bool _unlocked = true;

        public void Configure(bool alexanderRescue, bool waitForBoss, string cutsceneKey)
        {
            isAlexanderRescue = alexanderRescue;
            requireBossDefeated = waitForBoss;
            exitCutsceneKey = cutsceneKey;
            _unlocked = !waitForBoss;
        }

        private void Awake()
        {
            Collider2D col = GetComponent<Collider2D>();
            col.isTrigger = true;
            _unlocked = !requireBossDefeated;
        }

        public void UnlockPortal()
        {
            _unlocked = true;
            RuntimeVfxFactory.Burst(transform.position, ProceduralAssetBuilder.MadridGold, 24, 5f, 0.45f, 0.7f);
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (_triggered || !_unlocked || !other.CompareTag("Player")) return;
            _triggered = true;

            AudioManager.Instance?.PlaySfx(SfxType.Pickup);
            RuntimeVfxFactory.Burst(transform.position, ProceduralAssetBuilder.SaberCyanCore, 25, 5.5f, 0.45f, 0.65f);

            GameManager gm = GameManager.Instance;
            if (gm != null && gm.CurrentChapter == 1)
                gm.UnlockRealMadridShirt();

            if (LevelManager.Instance != null && !string.IsNullOrEmpty(exitCutsceneKey))
            {
                LevelManager.Instance.PlayStoryCutscene(exitCutsceneKey, () =>
                {
                    if (isAlexanderRescue)
                        GameManager.Instance?.TriggerVictory();
                    else
                        GameManager.Instance?.LoadNextChapter();
                });
            }
            else
            {
                if (isAlexanderRescue)
                    gm?.TriggerVictory();
                else
                    gm?.LoadNextChapter();
            }
        }
    }
}
