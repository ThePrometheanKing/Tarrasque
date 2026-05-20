using System.Collections;
using UnityEngine;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class JoinEmblemShake : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform target;
    [SerializeField] private Image emblemImage;

    [Header("Shake")]
    [SerializeField] private float duration = 0.18f;
    [SerializeField] private float strength = 8f;
    [SerializeField] private float frequency = 40f;

    private Sprite lastSprite;
    private Vector2 baseAnchoredPosition;
    private Coroutine shakeRoutine;

    private void Reset()
    {
        target = GetComponent<RectTransform>();
        emblemImage = GetComponent<Image>();
    }

    private void Awake()
    {
        if (target == null) target = GetComponent<RectTransform>();
        if (emblemImage == null) emblemImage = GetComponent<Image>();

        if (target != null)
            baseAnchoredPosition = target.anchoredPosition;

        lastSprite = emblemImage != null ? emblemImage.sprite : null;
    }

    private void OnEnable()
    {
        if (target != null)
            baseAnchoredPosition = target.anchoredPosition;

        lastSprite = emblemImage != null ? emblemImage.sprite : null;
    }

    private void Update()
    {
        if (emblemImage == null || target == null)
            return;

        Sprite currentSprite = emblemImage.sprite;

        if (currentSprite == lastSprite)
            return;

        lastSprite = currentSprite;

        if (currentSprite != null)
            PlayShake();
    }

    public void PlayShake()
    {
        if (target == null)
            return;

        if (emblemImage != null)
            lastSprite = emblemImage.sprite;

        if (shakeRoutine != null)
            StopCoroutine(shakeRoutine);

        baseAnchoredPosition = target.anchoredPosition;
        shakeRoutine = StartCoroutine(ShakeRoutine());
    }

    private IEnumerator ShakeRoutine()
    {
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(elapsed / duration);
            float fade = 1f - progress;

            float x = Mathf.Sin(elapsed * frequency) * strength * fade;
            float y = Mathf.Cos(elapsed * frequency * 1.25f) * strength * 0.5f * fade;

            target.anchoredPosition = baseAnchoredPosition + new Vector2(x, y);

            yield return null;
        }

        target.anchoredPosition = baseAnchoredPosition;
        shakeRoutine = null;
    }

    private void OnDisable()
    {
        if (shakeRoutine != null)
        {
            StopCoroutine(shakeRoutine);
            shakeRoutine = null;
        }

        if (target != null)
            target.anchoredPosition = baseAnchoredPosition;
    }
}