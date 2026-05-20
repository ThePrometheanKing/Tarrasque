using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class SceneTransition : MonoBehaviour
{
    public static SceneTransition Instance { get; private set; }

    public static event System.Action<int> TransitionStarted;
    public static event System.Action<int> FadeOutFromBlackStarted;
    public static event System.Action<int> FadeOutFromBlackFinished;
    public static event System.Action<int> TransitionFinished;

    public static bool IsPlaying => isAnyTransitionPlaying;
    public static int CurrentTransitionId => currentTransitionId;

    private static bool isAnyTransitionPlaying;
    private static int currentTransitionId;

    [Header("Scene Names")]
    [SerializeField] private string gameSceneName = "Map_1_Resized";
    [SerializeField] private string creditsSceneName = "Credits";
    [SerializeField] private string mainMenuSceneName = "MainMenu";

    [Header("Fade")]
    [SerializeField] private Canvas fadeCanvas;
    [SerializeField] private CanvasGroup fadeGroup;

    [Header("Image Effect")]
    [SerializeField] private Image scaleImage;

    [Tooltip("Final small scale = default image scale divided by this value. Example: 3 = smaller. 0.02 = much bigger.")]
    [SerializeField, Min(0.0001f)] private float imageScaleDivider = 3f;

    [SerializeField, Min(0f)] private float imageScaleDuration = 0.15f;
    [SerializeField] private bool hideImageAfterTransition = true;

    [Header("Shake")]
    [SerializeField, Min(0f)] private float shakeDuration = 0.18f;
    [SerializeField, Min(0f)] private float shakeStrength = 18f;
    [SerializeField, Min(1f)] private float shakeFrequency = 45f;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip reachSmallSizeClip;
    [SerializeField] private AudioClip shrinkBeforeRevealClip;
    [SerializeField, Range(0f, 1f)] private float audioVolume = 1f;

    [Header("Timing")]
    [Tooltip("Fade In = black appears / screen gets covered.")]
    [SerializeField, Min(0f)] private float fadeInToBlackDuration = 0.5f;

    [Tooltip("Fade Out = black disappears / new scene reveals.")]
    [SerializeField, Min(0f)] private float fadeOutFromBlackDuration = 0.2f;

    [SerializeField, Min(0f)] private float holdBlackAfterLoad = 0.1f;

    [Header("Options")]
    [SerializeField] private bool useUnscaledTime = true;
    [SerializeField] private int sortingOrder = 9999;

    private Vector3 imageDefaultScale = Vector3.one;
    private Vector2 imageDefaultPosition;

    private Coroutine transitionRoutine;
    private Coroutine endImageEffectRoutine;
    private SceneTransition replacementInstance;

    private bool initialized;

    private float DeltaTime => useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
    private Vector3 ImageSmallScale => imageDefaultScale / Mathf.Max(0.0001f, imageScaleDivider);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            if (isAnyTransitionPlaying)
            {
                Instance.replacementInstance = this;
                InitializeSceneObject();
                return;
            }

            Destroy(gameObject);
            return;
        }

        Instance = this;
        InitializeSceneObject();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    private void InitializeSceneObject()
    {
        if (initialized)
            return;

        initialized = true;

        CacheImageDefaults();
        SetupCanvas();
        SetFade(0f, false);
        SetScaleImageVisible(false);
    }

    private void BecomeActiveInstance()
    {
        Instance = this;
        replacementInstance = null;
        initialized = false;
        InitializeSceneObject();
    }

    public void PlayTransitionToGame()
    {
        PlayTransitionToScene(gameSceneName);
    }

    public void PlayTransitionToCredits()
    {
        PlayTransitionToScene(creditsSceneName);
    }

    public void PlayTransitionToMainMenu()
    {
        PlayTransitionToScene(mainMenuSceneName);
    }

    public static bool TryPlayTransitionToScene(string targetScene)
    {
        if (Instance == null)
        {
            Debug.LogWarning("No SceneTransition instance found. Scene will load directly.");
            SceneManager.LoadScene(targetScene);
            return false;
        }

        Instance.PlayTransitionToScene(targetScene);
        return true;
    }

    public static bool TryPlayTransitionToGame()
    {
        if (Instance == null)
        {
            Debug.LogWarning("No SceneTransition instance found. Scene will load directly.");
            SceneManager.LoadScene("Map_1_Resized");
            return false;
        }

        Instance.PlayTransitionToGame();
        return true;
    }

    public static bool TryPlayTransitionToCredits()
    {
        if (Instance == null)
        {
            Debug.LogWarning("No SceneTransition instance found. Scene will load directly.");
            SceneManager.LoadScene("Credits");
            return false;
        }

        Instance.PlayTransitionToCredits();
        return true;
    }

    public static bool TryPlayTransitionToMainMenu()
    {
        if (Instance == null)
        {
            Debug.LogWarning("No SceneTransition instance found. Scene will load directly.");
            SceneManager.LoadScene("MainMenu");
            return false;
        }

        Instance.PlayTransitionToMainMenu();
        return true;
    }

    public void PlayTransitionToScene(string targetScene)
    {
        if (isAnyTransitionPlaying || string.IsNullOrWhiteSpace(targetScene))
            return;

        DontDestroyOnLoad(gameObject);
        transitionRoutine = StartCoroutine(TransitionRoutine(targetScene));
    }

    private IEnumerator TransitionRoutine(string targetScene)
    {
        isAnyTransitionPlaying = true;
        currentTransitionId++;

        int transitionId = currentTransitionId;

        TransitionStarted?.Invoke(transitionId);

        SetupCanvas();
        SetFade(0f, true);
        ResetScaleImage();
        SetScaleImageVisible(false);

        yield return FadeTo(1f, fadeInToBlackDuration);

        yield return PlayScale(imageDefaultScale, ImageSmallScale);

        PlaySfx(reachSmallSizeClip);

        yield return ShakeScaleImage();

        yield return SceneManager.LoadSceneAsync(targetScene);

        if (holdBlackAfterLoad > 0f)
            yield return Wait(holdBlackAfterLoad);

        yield return PlayFadeOutRevealPhase(transitionId);

        FadeOutFromBlackFinished?.Invoke(transitionId);

        if (hideImageAfterTransition)
            SetScaleImageVisible(false);

        ResetScaleImage();
        SetFade(0f, false);

        isAnyTransitionPlaying = false;
        TransitionFinished?.Invoke(transitionId);

        transitionRoutine = null;

        if (replacementInstance != null)
            replacementInstance.BecomeActiveInstance();

        Destroy(gameObject);
    }

    private IEnumerator PlayFadeOutRevealPhase(int transitionId)
    {
        if (endImageEffectRoutine != null)
            StopCoroutine(endImageEffectRoutine);

        FadeOutFromBlackStarted?.Invoke(transitionId);

        PlaySfx(shrinkBeforeRevealClip);

        endImageEffectRoutine = StartCoroutine(PlayScaleUpAndShake());

        yield return FadeTo(0f, fadeOutFromBlackDuration);

        endImageEffectRoutine = null;
    }

    private IEnumerator PlayScale(Vector3 from, Vector3 to)
    {
        if (scaleImage == null)
            yield break;

        SetScaleImageVisible(true);

        RectTransform rect = scaleImage.rectTransform;
        rect.localScale = from;
        rect.anchoredPosition = imageDefaultPosition;

        if (imageScaleDuration <= 0f)
        {
            rect.localScale = to;
            yield break;
        }

        for (float timer = 0f; timer < imageScaleDuration; timer += DeltaTime)
        {
            rect.localScale = Vector3.Lerp(from, to, Mathf.Clamp01(timer / imageScaleDuration));
            yield return null;
        }

        rect.localScale = to;
    }

    private IEnumerator PlayScaleUpAndShake()
    {
        if (scaleImage == null)
            yield break;

        SetScaleImageVisible(true);

        RectTransform rect = scaleImage.rectTransform;

        Vector3 startScale = ImageSmallScale;
        Vector3 endScale = imageDefaultScale;

        rect.localScale = startScale;
        rect.anchoredPosition = imageDefaultPosition;

        float duration = Mathf.Max(imageScaleDuration, shakeDuration);

        if (duration <= 0f)
        {
            rect.localScale = endScale;
            rect.anchoredPosition = imageDefaultPosition;
            yield break;
        }

        for (float timer = 0f; timer < duration; timer += DeltaTime)
        {
            float scaleT = imageScaleDuration <= 0f ? 1f : Mathf.Clamp01(timer / imageScaleDuration);
            rect.localScale = Vector3.Lerp(startScale, endScale, scaleT);

            if (shakeDuration > 0f && shakeStrength > 0f)
                ApplyShake(rect, imageDefaultPosition, timer);

            yield return null;
        }

        rect.localScale = endScale;
        rect.anchoredPosition = imageDefaultPosition;
    }

    private IEnumerator ShakeScaleImage()
    {
        if (scaleImage == null || shakeDuration <= 0f || shakeStrength <= 0f)
            yield break;

        RectTransform rect = scaleImage.rectTransform;
        rect.anchoredPosition = imageDefaultPosition;

        for (float timer = 0f; timer < shakeDuration; timer += DeltaTime)
        {
            ApplyShake(rect, imageDefaultPosition, timer);
            yield return null;
        }

        rect.anchoredPosition = imageDefaultPosition;
    }

    private void ApplyShake(RectTransform rect, Vector2 basePosition, float timer)
    {
        float progress = shakeDuration <= 0f ? 1f : Mathf.Clamp01(timer / shakeDuration);
        float damper = 1f - progress;

        float x = Mathf.Sin(timer * shakeFrequency) * shakeStrength * damper;
        float y = Mathf.Cos(timer * shakeFrequency * 1.35f) * shakeStrength * damper;

        rect.anchoredPosition = basePosition + new Vector2(x, y);
    }

    private IEnumerator FadeTo(float targetAlpha, float duration)
    {
        if (fadeGroup == null)
            yield break;

        float startAlpha = fadeGroup.alpha;

        if (duration <= 0f)
        {
            SetFade(targetAlpha, targetAlpha > 0f);
            yield break;
        }

        for (float timer = 0f; timer < duration; timer += DeltaTime)
        {
            SetFade(Mathf.Lerp(startAlpha, targetAlpha, Mathf.Clamp01(timer / duration)), true);
            yield return null;
        }

        SetFade(targetAlpha, targetAlpha > 0f);
    }

    private void PlaySfx(AudioClip clip)
    {
        if (audioSource != null && clip != null)
            audioSource.PlayOneShot(clip, audioVolume);
    }

    private void CacheImageDefaults()
    {
        if (scaleImage == null)
            return;

        RectTransform rect = scaleImage.rectTransform;
        imageDefaultScale = rect.localScale;
        imageDefaultPosition = rect.anchoredPosition;
    }

    private void ResetScaleImage()
    {
        if (scaleImage == null)
            return;

        RectTransform rect = scaleImage.rectTransform;
        rect.localScale = imageDefaultScale;
        rect.anchoredPosition = imageDefaultPosition;
    }

    private void SetFade(float alpha, bool blockInput)
    {
        if (fadeGroup == null)
            return;

        fadeGroup.alpha = alpha;
        fadeGroup.blocksRaycasts = blockInput;
        fadeGroup.interactable = blockInput;
    }

    private void SetScaleImageVisible(bool visible)
    {
        if (scaleImage != null)
            scaleImage.gameObject.SetActive(visible);
    }

    private void SetupCanvas()
    {
        if (fadeCanvas == null)
            return;

        fadeCanvas.gameObject.SetActive(true);
        fadeCanvas.sortingOrder = sortingOrder;
    }

    private IEnumerator Wait(float duration)
    {
        if (useUnscaledTime)
            yield return new WaitForSecondsRealtime(duration);
        else
            yield return new WaitForSeconds(duration);
    }
}