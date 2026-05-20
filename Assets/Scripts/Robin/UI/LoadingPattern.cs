using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LoadingPattern : MonoBehaviour
{
    private static LoadingPattern Current;
    private static int activeTransitionId = -1;

    [Header("Reference")]
    [SerializeField] private Image targetImage;
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private Sprite[] sprites;

    [Header("Pattern Timing")]
    [SerializeField, Min(0.01f)] private float timeToDisplay = 0.15f;
    [SerializeField, Min(0f)] private float fadeInDuration = 0.1f;
    [SerializeField, Min(0f)] private float fadeOutDuration = 0.2f;

    [Header("Horizontal Scroll")]
    [SerializeField] private bool useHorizontalScroll = true;
    [SerializeField] private RectTransform scrollArea;
    [SerializeField] private float scrollSpeed = 1200f;
    [SerializeField] private float outsidePadding = 150f;

    [Header("Image Scale Effect")]
    [Tooltip("Final small scale = default image scale divided by this value.")]
    [SerializeField, Min(0.0001f)] private float imageScaleDivider = 3f;
    [SerializeField, Min(0f)] private float imageScaleDuration = 0.15f;

    [Header("Shake")]
    [SerializeField, Min(0f)] private float shakeDuration = 0.18f;
    [SerializeField, Min(0f)] private float shakeStrength = 18f;
    [SerializeField, Min(1f)] private float shakeFrequency = 45f;

    [Header("Options")]
    [SerializeField] private bool hideWhenInactive = true;

    private RectTransform targetRect;
    private Vector3 imageDefaultScale = Vector3.one;
    private Vector2 defaultPosition;
    private Vector2 basePosition;

    private Coroutine fadeRoutine;
    private Coroutine imageEffectRoutine;

    private int index;
    private float timer;
    private float scrollX;
    private bool isPlaying;
    private bool isFadingOut;

    private Vector3 ImageSmallScale => imageDefaultScale / Mathf.Max(0.0001f, imageScaleDivider);

    private void Reset()
    {
        targetImage = GetComponent<Image>();
        canvasGroup = GetComponent<CanvasGroup>();
        scrollArea = transform.parent as RectTransform;
    }

    private void Awake()
    {
        if (!targetImage)
            targetImage = GetComponent<Image>();

        if (!canvasGroup)
            canvasGroup = GetComponent<CanvasGroup>();

        if (!scrollArea && transform.parent)
            scrollArea = transform.parent as RectTransform;

        if (targetImage)
        {
            targetRect = targetImage.rectTransform;
            imageDefaultScale = targetRect.localScale;
            defaultPosition = targetRect.anchoredPosition;
            basePosition = defaultPosition;
        }

        ForceHidden();
    }

    private void OnEnable()
    {
        SceneTransition.TransitionStarted += StartPattern;
        SceneTransition.FadeOutFromBlackStarted += BeginFadeOut;
        SceneTransition.TransitionFinished += FinishPattern;

        if (SceneTransition.IsPlaying && activeTransitionId == SceneTransition.CurrentTransitionId && Current == null)
            ContinueCurrentTransition(SceneTransition.CurrentTransitionId);
        else if (Current != this)
            ForceHidden();
    }

    private void OnDisable()
    {
        SceneTransition.TransitionStarted -= StartPattern;
        SceneTransition.FadeOutFromBlackStarted -= BeginFadeOut;
        SceneTransition.TransitionFinished -= FinishPattern;

        if (Current == this)
            Current = null;
    }

    private void OnDestroy()
    {
        if (Current == this)
            Current = null;
    }

    private void Update()
    {
        if (Current != this || !isPlaying || !targetImage || sprites.Length == 0)
            return;

        UpdateScroll();
        UpdateSprite();
    }

    private void StartPattern(int transitionId)
    {
        if (activeTransitionId == transitionId && Current == this)
            return;

        activeTransitionId = transitionId;
        ClaimOwner();

        isPlaying = true;
        isFadingOut = false;
        index = 0;
        timer = 0f;

        ResetScroll();
        ApplySprite();
        ApplyBasePosition();

        StopRunningCoroutines();

        SetImageVisible(true);
        fadeRoutine = StartCoroutine(FadeCanvas(1f, fadeInDuration));
        imageEffectRoutine = StartCoroutine(PlayScaleDownAndShake());
    }

    private void ContinueCurrentTransition(int transitionId)
    {
        activeTransitionId = transitionId;
        ClaimOwner();

        isPlaying = true;
        isFadingOut = false;
        index = 0;
        timer = 0f;

        ResetScroll();
        ApplySprite();
        ApplyBasePosition();

        StopRunningCoroutines();

        SetImageVisible(true);

        if (canvasGroup)
        {
            canvasGroup.alpha = 1f;
            canvasGroup.blocksRaycasts = true;
            canvasGroup.interactable = true;
        }

        if (targetRect)
            targetRect.localScale = ImageSmallScale;
    }

    private void BeginFadeOut(int transitionId)
    {
        if (transitionId != activeTransitionId)
            return;

        if (Current != this)
        {
            ForceHidden();
            return;
        }

        if (isFadingOut)
            return;

        isPlaying = false;
        isFadingOut = true;
        timer = 0f;

        StopRunningCoroutines();

        imageEffectRoutine = StartCoroutine(PlayScaleUpAndShake());
        fadeRoutine = StartCoroutine(FadeCanvas(0f, fadeOutDuration, true));
    }

    private void FinishPattern(int transitionId)
    {
        if (transitionId != activeTransitionId && Current != this)
            return;

        ForceHidden();

        if (Current == this)
            Current = null;

        if (transitionId == activeTransitionId)
            activeTransitionId = -1;
    }

    private void ClaimOwner()
    {
        if (Current != null && Current != this)
            Current.ForceHidden();

        Current = this;
    }

    private void ForceHidden()
    {
        isPlaying = false;
        isFadingOut = false;
        index = 0;
        timer = 0f;

        StopRunningCoroutines();

        if (targetRect)
        {
            targetRect.localScale = imageDefaultScale;
            targetRect.anchoredPosition = defaultPosition;
        }

        basePosition = defaultPosition;

        if (canvasGroup)
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            canvasGroup.interactable = false;
        }

        SetImageVisible(false);
    }

    private void StopRunningCoroutines()
    {
        if (fadeRoutine != null)
            StopCoroutine(fadeRoutine);

        if (imageEffectRoutine != null)
            StopCoroutine(imageEffectRoutine);

        fadeRoutine = null;
        imageEffectRoutine = null;
    }

    private void UpdateSprite()
    {
        timer += Time.unscaledDeltaTime;

        if (timer < timeToDisplay)
            return;

        timer = 0f;
        index = (index + 1) % sprites.Length;

        ApplySprite();
    }

    private void ApplySprite()
    {
        if (targetImage && sprites.Length > 0)
            targetImage.sprite = sprites[index];
    }

    private void ResetScroll()
    {
        basePosition = defaultPosition;

        if (!targetRect || !useHorizontalScroll)
            return;

        float width = GetScrollWidth();
        scrollX = -width * 0.5f - outsidePadding;
        basePosition = new Vector2(scrollX, defaultPosition.y);
    }

    private void UpdateScroll()
    {
        if (!targetRect || !useHorizontalScroll)
            return;

        float width = GetScrollWidth();
        float rightLimit = width * 0.5f + outsidePadding;
        float leftLimit = -width * 0.5f - outsidePadding;

        scrollX += scrollSpeed * Time.unscaledDeltaTime;

        if (scrollX > rightLimit)
            scrollX = leftLimit;

        basePosition = new Vector2(scrollX, defaultPosition.y);
        ApplyBasePosition();
    }

    private float GetScrollWidth()
    {
        if (scrollArea)
            return scrollArea.rect.width;

        if (targetRect && targetRect.parent is RectTransform parent)
            return parent.rect.width;

        return Screen.width;
    }

    private void ApplyBasePosition()
    {
        if (targetRect)
            targetRect.anchoredPosition = basePosition;
    }

    private IEnumerator PlayScaleDownAndShake()
    {
        if (!targetRect)
            yield break;

        yield return PlayScaleAndShake(imageDefaultScale, ImageSmallScale);
    }

    private IEnumerator PlayScaleUpAndShake()
    {
        if (!targetRect)
            yield break;

        yield return PlayScaleAndShake(targetRect.localScale, imageDefaultScale);
    }

    private IEnumerator PlayScaleAndShake(Vector3 from, Vector3 to)
    {
        if (!targetRect)
            yield break;

        float duration = Mathf.Max(imageScaleDuration, shakeDuration);

        if (duration <= 0f)
        {
            targetRect.localScale = to;
            targetRect.anchoredPosition = basePosition;
            yield break;
        }

        for (float timer = 0f; timer < duration; timer += Time.unscaledDeltaTime)
        {
            float scaleT = imageScaleDuration <= 0f ? 1f : Mathf.Clamp01(timer / imageScaleDuration);
            targetRect.localScale = Vector3.Lerp(from, to, scaleT);

            if (shakeDuration > 0f && shakeStrength > 0f)
                ApplyShake(targetRect, basePosition, timer);
            else
                targetRect.anchoredPosition = basePosition;

            yield return null;
        }

        targetRect.localScale = to;
        targetRect.anchoredPosition = basePosition;
    }

    private void ApplyShake(RectTransform rect, Vector2 position, float timer)
    {
        float progress = shakeDuration <= 0f ? 1f : Mathf.Clamp01(timer / shakeDuration);
        float damper = 1f - progress;

        float x = Mathf.Sin(timer * shakeFrequency) * shakeStrength * damper;
        float y = Mathf.Cos(timer * shakeFrequency * 1.35f) * shakeStrength * damper;

        rect.anchoredPosition = position + new Vector2(x, y);
    }

    private IEnumerator FadeCanvas(float targetAlpha, float duration, bool hideAfter = false)
    {
        if (!canvasGroup)
        {
            if (hideAfter)
                SetImageVisible(false);

            yield break;
        }

        float startAlpha = canvasGroup.alpha;

        canvasGroup.blocksRaycasts = targetAlpha > 0f;
        canvasGroup.interactable = targetAlpha > 0f;

        if (duration <= 0f)
        {
            canvasGroup.alpha = targetAlpha;

            if (hideAfter)
                SetImageVisible(false);

            yield break;
        }

        for (float timer = 0f; timer < duration; timer += Time.unscaledDeltaTime)
        {
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, Mathf.Clamp01(timer / duration));
            yield return null;
        }

        canvasGroup.alpha = targetAlpha;

        if (hideAfter)
            SetImageVisible(false);

        fadeRoutine = null;
    }

    private void SetImageVisible(bool visible)
    {
        if (targetImage && hideWhenInactive)
            targetImage.enabled = visible;

        if (canvasGroup)
        {
            canvasGroup.blocksRaycasts = visible;
            canvasGroup.interactable = visible;
        }
    }
}