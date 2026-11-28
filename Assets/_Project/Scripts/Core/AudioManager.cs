using System.Collections.Generic;
using UnityEngine;
using MisifuAlRescate.Tools;

namespace MisifuAlRescate.Core
{
    public enum SfxType { SableSlash, RayGun, DashTronco, Piedra, Manopla, Pickup, Damage }

    /// <summary>
    /// Música (BGM_) y efectos (SFX_). Si un clip no está asignado, sintetiza un respaldo
    /// con ProceduralAssetBuilder para que el juego nunca quede en silencio.
    /// </summary>
    public class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Volúmenes")]
        [Range(0f, 1f)] [SerializeField] private float musicVolume = 0.45f;
        [Range(0f, 1f)] [SerializeField] private float sfxVolume = 0.75f;

        [Header("Música (BGM_)")]
        [SerializeField] private AudioClip bgmMenu;
        [SerializeField] private AudioClip bgmCap1Cantera;
        [SerializeField] private AudioClip bgmCap2DosDeAgosto;
        [SerializeField] private AudioClip bgmCap3TierraLibertad;
        [SerializeField] private AudioClip bgmBossGatoTuerca;

        [Header("Efectos (SFX_)")]
        [SerializeField] private AudioClip sfxSableSlash;
        [SerializeField] private AudioClip sfxRayGun;
        [SerializeField] private AudioClip sfxDashTronco;
        [SerializeField] private AudioClip sfxPiedra;
        [SerializeField] private AudioClip sfxManopla;
        [SerializeField] private AudioClip sfxPickup;
        [SerializeField] private AudioClip sfxDamage;

        private AudioSource _musicSource;
        private AudioSource _sfxSource;
        private readonly Dictionary<SfxType, AudioClip> _sfx = new Dictionary<SfxType, AudioClip>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(this);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            _musicSource = gameObject.AddComponent<AudioSource>();
            _musicSource.loop = true;
            _musicSource.playOnAwake = false;
            _musicSource.ignoreListenerPause = true;
            _musicSource.volume = musicVolume;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.playOnAwake = false;
            _sfxSource.ignoreListenerPause = true;

            EnsureFallbackClips();
            _sfx[SfxType.SableSlash] = sfxSableSlash;
            _sfx[SfxType.RayGun] = sfxRayGun;
            _sfx[SfxType.DashTronco] = sfxDashTronco;
            _sfx[SfxType.Piedra] = sfxPiedra;
            _sfx[SfxType.Manopla] = sfxManopla;
            _sfx[SfxType.Pickup] = sfxPickup;
            _sfx[SfxType.Damage] = sfxDamage;
        }

        private void EnsureFallbackClips()
        {
            if (bgmMenu == null) bgmMenu = ProceduralAssetBuilder.CreateMusicClip("BGM_Menu", new[] { 261.6f, 329.6f, 392f, 523.2f, 440f, 392f, 329.6f, 392f }, 118f, 6f, 0.35f);
            if (bgmCap1Cantera == null) bgmCap1Cantera = ProceduralAssetBuilder.CreateMusicClip("BGM_Cap1_Cantera", new[] { 293.7f, 349.2f, 440f, 392f, 349.2f, 329.6f, 293.7f, 220f }, 126f, 6f, 0.40f);
            if (bgmCap2DosDeAgosto == null) bgmCap2DosDeAgosto = ProceduralAssetBuilder.CreateMusicClip("BGM_Cap2_2DeAgosto", new[] { 220f, 261.6f, 293.7f, 311.1f, 293.7f, 261.6f, 196f, 220f }, 134f, 6f, 0.65f);
            if (bgmCap3TierraLibertad == null) bgmCap3TierraLibertad = ProceduralAssetBuilder.CreateMusicClip("BGM_Cap3_TierraLibertad", new[] { 196f, 207.7f, 246.9f, 233.1f, 196f, 174.6f, 185f, 196f }, 110f, 6f, 0.55f);
            if (bgmBossGatoTuerca == null) bgmBossGatoTuerca = ProceduralAssetBuilder.CreateMusicClip("BGM_Boss_GatoTuerca", new[] { 220f, 233.1f, 293.7f, 329.6f, 349.2f, 329.6f, 293.7f, 233.1f }, 156f, 6f, 0.85f);

            if (sfxSableSlash == null) sfxSableSlash = ProceduralAssetBuilder.CreateSfxClip("SFX_SableSlash", "slash");
            if (sfxRayGun == null) sfxRayGun = ProceduralAssetBuilder.CreateSfxClip("SFX_RayGun", "raygun");
            if (sfxDashTronco == null) sfxDashTronco = ProceduralAssetBuilder.CreateSfxClip("SFX_DashTronco", "dash");
            if (sfxPiedra == null) sfxPiedra = ProceduralAssetBuilder.CreateSfxClip("SFX_Piedra", "stone");
            if (sfxManopla == null) sfxManopla = ProceduralAssetBuilder.CreateSfxClip("SFX_Manopla", "manopla");
            if (sfxPickup == null) sfxPickup = ProceduralAssetBuilder.CreateSfxClip("SFX_Pickup", "pickup");
            if (sfxDamage == null) sfxDamage = ProceduralAssetBuilder.CreateSfxClip("SFX_Damage", "damage");
        }

        public void PlayMenuMusic() => PlayMusic(bgmMenu);
        public void PlayBossMusic() => PlayMusic(bgmBossGatoTuerca);

        public void PlayChapterMusic(int chapter)
        {
            switch (chapter)
            {
                case 1: PlayMusic(bgmCap1Cantera); break;
                case 2: PlayMusic(bgmCap2DosDeAgosto); break;
                case 3: PlayMusic(bgmCap3TierraLibertad); break;
                default: PlayMusic(bgmMenu); break;
            }
        }

        public void PlayMusic(AudioClip clip)
        {
            if (clip == null || (_musicSource.clip == clip && _musicSource.isPlaying)) return;
            _musicSource.clip = clip;
            _musicSource.volume = musicVolume;
            _musicSource.Play();
        }

        public void PlaySfx(SfxType type, float pitchVariance = 0.08f)
        {
            if (!_sfx.TryGetValue(type, out AudioClip clip) || clip == null) return;
            _sfxSource.pitch = 1f + Random.Range(-pitchVariance, pitchVariance);
            _sfxSource.PlayOneShot(clip, sfxVolume);
        }

        public void SetMusicVolume(float value)
        {
            musicVolume = Mathf.Clamp01(value);
            if (_musicSource != null) _musicSource.volume = musicVolume;
        }

        public void SetSfxVolume(float value) => sfxVolume = Mathf.Clamp01(value);
    }
}
