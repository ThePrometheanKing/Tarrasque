using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource sfxSource;

    [Header("Music")]
    public AudioClip menuMusic;
    public AudioClip gameMusic;

    [Range(0f, 1f)] public float musicVolume = 0.5f;
    [Range(0f, 1f)] public float masterVolume = 1f;

    [Header("Music Fade")]
    [SerializeField, Min(0f)] private float musicFadeOutDuration = 0.35f;
    [SerializeField, Min(0f)] private float musicFadeInDuration = 0.45f;

    [Header("Music Ducking")]
    [SerializeField, Range(0f, 1f)] private float duckedMusicMultiplier = 0.25f;
    [SerializeField, Min(0f)] private float duckFadeOutDuration = 0.08f;
    [SerializeField, Min(0f)] private float duckFadeInDuration = 0.25f;

    [Header("Music Cue Mode")]
    [Tooltip("OFF = SceneSwitchCue. ON = RoundModeCue.")]
    public bool useRoundModeCue = true;

    public string mainMenuSceneName = "MainMenu";
    public string creditsSceneName = "Credits";
    [SerializeField, Min(0.05f)] private float musicCheckRate = 0.15f;

    [Header("SFX Volume")]
    [Range(0f, 1f)] public float masterSfxVolume = 1f;
    [Range(0f, 1f)] public float confirmVolume = 0.5f;
    [Range(0f, 1f)] public float selectVolume = 0.5f;
    [Range(0f, 1f)] public float returnVolume = 0.5f;

    public AudioClip confirmSfx;
    public AudioClip selectSfx;
    public AudioClip returnSfx;

    private float lastSfxTime;
    private const float SfxCooldown = 0.1f;

    private FieldInfo presetField;
    private float checkTimer;
    private string pendingSceneMusicScene;
    private string lastSceneName;
    private Coroutine musicFadeRoutine;
    private Coroutine musicDuckRoutine;
    private bool waitForTransitionMusicCue;
    private float musicDuckMultiplier = 1f;

    private float TargetMusicVolume => musicVolume * masterVolume * musicDuckMultiplier;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (sfxSource != null)
            sfxSource.ignoreListenerPause = true;

        if (musicSource != null)
            musicSource.ignoreListenerPause = true;

        AudioListener.pause = false;

        presetField = typeof(RoundManager).GetField(
            "currentPreset",
            BindingFlags.Instance | BindingFlags.NonPublic
        );
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneTransition.FadeOutFromBlackFinished += OnTransitionFadeOutFinished;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneTransition.FadeOutFromBlackFinished -= OnTransitionFadeOutFinished;
    }

    private void Start()
    {
        lastSceneName = SceneManager.GetActiveScene().name;
        PlayTargetMusic(ShouldPlayGameMusic() ? gameMusic : menuMusic);
    }

    private void Update()
    {
        if (musicSource != null && musicFadeRoutine == null)
            musicSource.volume = TargetMusicVolume;

        if (!useRoundModeCue)
            return;

        if (waitForTransitionMusicCue)
            return;

        checkTimer -= Time.unscaledDeltaTime;

        if (checkTimer <= 0f)
        {
            checkTimer = musicCheckRate;
            PlayTargetMusic(ShouldPlayGameMusic() ? gameMusic : menuMusic);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AudioListener.pause = false;

        bool creditsToMainMenu = lastSceneName == creditsSceneName && scene.name == mainMenuSceneName;

        if (creditsToMainMenu)
        {
            pendingSceneMusicScene = scene.name;
            waitForTransitionMusicCue = true;
            lastSceneName = scene.name;
            return;
        }

        if (scene.name == mainMenuSceneName)
        {
            pendingSceneMusicScene = null;
            waitForTransitionMusicCue = false;
            PlayTargetMusic(menuMusic);
            lastSceneName = scene.name;
            return;
        }

        if (!useRoundModeCue)
            pendingSceneMusicScene = scene.name;

        lastSceneName = scene.name;
    }

    private void OnTransitionFadeOutFinished(int transitionId)
    {
        if (string.IsNullOrEmpty(pendingSceneMusicScene))
            return;

        PlayTargetMusic(pendingSceneMusicScene == mainMenuSceneName ? menuMusic : gameMusic);

        pendingSceneMusicScene = null;
        waitForTransitionMusicCue = false;
    }

    private bool ShouldPlayGameMusic()
    {
        if (!useRoundModeCue)
            return SceneManager.GetActiveScene().name != mainMenuSceneName;

        if (SceneManager.GetActiveScene().name == mainMenuSceneName)
            return false;

        return RoundManager.Instance != null
            && presetField != null
            && presetField.GetValue(RoundManager.Instance) != null;
    }

    private void PlayTargetMusic(AudioClip clip)
    {
        if (musicSource == null || clip == null)
            return;

        if (musicSource.clip == clip && musicSource.isPlaying)
            return;

        if (musicFadeRoutine != null)
            StopCoroutine(musicFadeRoutine);

        musicFadeRoutine = StartCoroutine(FadeToMusic(clip));
    }

    private IEnumerator FadeToMusic(AudioClip nextClip)
    {
        float startVolume = musicSource.volume;

        if (musicSource.isPlaying && musicFadeOutDuration > 0f)
        {
            for (float timer = 0f; timer < musicFadeOutDuration; timer += Time.unscaledDeltaTime)
            {
                musicSource.volume = Mathf.Lerp(startVolume, 0f, timer / musicFadeOutDuration);
                yield return null;
            }
        }

        musicSource.volume = 0f;
        musicSource.clip = nextClip;
        musicSource.loop = true;
        musicSource.Play();

        if (musicFadeInDuration > 0f)
        {
            for (float timer = 0f; timer < musicFadeInDuration; timer += Time.unscaledDeltaTime)
            {
                musicSource.volume = Mathf.Lerp(0f, TargetMusicVolume, timer / musicFadeInDuration);
                yield return null;
            }
        }

        musicSource.volume = TargetMusicVolume;
        musicFadeRoutine = null;
    }

    public void DuckMusicFor(float duration)
    {
        if (musicSource == null)
            return;

        if (musicDuckRoutine != null)
            StopCoroutine(musicDuckRoutine);

        musicDuckRoutine = StartCoroutine(DuckMusicRoutine(duration));
    }

    private IEnumerator DuckMusicRoutine(float duration)
    {
        duration = Mathf.Max(0f, duration);

        yield return FadeMusicDuckMultiplier(duckedMusicMultiplier, duckFadeOutDuration);
        yield return new WaitForSecondsRealtime(duration);
        yield return FadeMusicDuckMultiplier(1f, duckFadeInDuration);

        musicDuckRoutine = null;
    }

    private IEnumerator FadeMusicDuckMultiplier(float targetMultiplier, float duration)
    {
        float startMultiplier = musicDuckMultiplier;

        if (duration <= 0f)
        {
            musicDuckMultiplier = targetMultiplier;

            if (musicSource != null && musicFadeRoutine == null)
                musicSource.volume = TargetMusicVolume;

            yield break;
        }

        for (float timer = 0f; timer < duration; timer += Time.unscaledDeltaTime)
        {
            musicDuckMultiplier = Mathf.Lerp(startMultiplier, targetMultiplier, timer / duration);

            if (musicSource != null && musicFadeRoutine == null)
                musicSource.volume = TargetMusicVolume;

            yield return null;
        }

        musicDuckMultiplier = targetMultiplier;

        if (musicSource != null && musicFadeRoutine == null)
            musicSource.volume = TargetMusicVolume;
    }

    private void PlaySFX(AudioClip clip, float volume)
    {
        if (clip == null || sfxSource == null)
            return;

        if (Time.unscaledTime - lastSfxTime < SfxCooldown)
            return;

        lastSfxTime = Time.unscaledTime;
        sfxSource.PlayOneShot(clip, volume * masterSfxVolume * masterVolume);
    }

    public void PlayConfirmSfx()
    {
        PlaySFX(confirmSfx, confirmVolume);
    }

    public void PlaySelectSfx()
    {
        PlaySFX(selectSfx, selectVolume);
    }

    public void PlayReturnSfx()
    {
        PlaySFX(returnSfx, returnVolume);
    }
}