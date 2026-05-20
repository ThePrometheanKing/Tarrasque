using UnityEngine;

public class HornSpriteVFX : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private AudioSource hornAudio;
    [SerializeField] private SpriteRenderer[] hornSprites;

    [Header("Audio React")]
    [SerializeField] private int sampleSize = 128;
    [SerializeField] private float sensitivity = 25f;
    [SerializeField] private float smoothSpeed = 12f;

    [Header("VFX")]
    [SerializeField] private float pulseSpeed = 8f;
    [SerializeField] private float minScale = 0.85f;
    [SerializeField] private float maxScale = 1.25f;
    [SerializeField] private float minAlpha = 0.05f;
    [SerializeField] private float maxAlpha = 1f;

    [Header("Random")]
    [SerializeField] private float randomDelay = 0.35f;
    [SerializeField] private float randomScale = 0.12f;
    [SerializeField] private float randomAlpha = 0.15f;

    private Vector3[] baseScales;
    private float[] phaseOffsets;
    private float[] scaleOffsets;
    private float[] alphaOffsets;
    private float[] samples;

    private float audioLevel;
    private bool wasPlaying;

    private void Awake()
    {
        samples = new float[sampleSize];

        baseScales = new Vector3[hornSprites.Length];
        phaseOffsets = new float[hornSprites.Length];
        scaleOffsets = new float[hornSprites.Length];
        alphaOffsets = new float[hornSprites.Length];

        for (int i = 0; i < hornSprites.Length; i++)
        {
            if (!hornSprites[i]) continue;

            baseScales[i] = hornSprites[i].transform.localScale;
            phaseOffsets[i] = Random.Range(0f, randomDelay);
            scaleOffsets[i] = Random.Range(-randomScale, randomScale);
            alphaOffsets[i] = Random.Range(-randomAlpha, randomAlpha);

            SetSprite(hornSprites[i], false, 0f);
        }
    }

    private void Update()
    {
        bool playing = hornAudio && hornAudio.isPlaying;

        if (playing)
        {
            UpdateAudioLevel();
            PlayVFX();
        }
        else if (wasPlaying)
        {
            StopVFX();
        }

        wasPlaying = playing;
    }

    private void UpdateAudioLevel()
    {
        hornAudio.GetOutputData(samples, 0);

        float sum = 0f;

        for (int i = 0; i < samples.Length; i++)
            sum += samples[i] * samples[i];

        float rms = Mathf.Sqrt(sum / samples.Length);
        float targetLevel = Mathf.Clamp01(rms * sensitivity * hornAudio.volume);

        audioLevel = Mathf.Lerp(audioLevel, targetLevel, Time.deltaTime * smoothSpeed);
    }

    private void PlayVFX()
    {
        for (int i = 0; i < hornSprites.Length; i++)
        {
            if (!hornSprites[i]) continue;

            float pulse = Mathf.PingPong((Time.time + phaseOffsets[i]) * pulseSpeed, 1f);
            float reactivePulse = Mathf.Lerp(0.65f, 1f, pulse);

            float scale = Mathf.Lerp(minScale, maxScale, audioLevel) * reactivePulse;
            float alpha = Mathf.Lerp(minAlpha, maxAlpha, audioLevel);

            scale += scaleOffsets[i];
            alpha = Mathf.Clamp01(alpha + alphaOffsets[i]);

            hornSprites[i].enabled = true;
            hornSprites[i].transform.localScale = baseScales[i] * scale;
            SetAlpha(hornSprites[i], alpha);
        }
    }

    private void StopVFX()
    {
        audioLevel = 0f;

        for (int i = 0; i < hornSprites.Length; i++)
        {
            if (!hornSprites[i]) continue;

            hornSprites[i].transform.localScale = baseScales[i];
            SetSprite(hornSprites[i], false, 0f);
        }
    }

    private void SetSprite(SpriteRenderer sprite, bool enabled, float alpha)
    {
        sprite.enabled = enabled;
        SetAlpha(sprite, alpha);
    }

    private void SetAlpha(SpriteRenderer sprite, float alpha)
    {
        Color c = sprite.color;
        c.a = alpha;
        sprite.color = c;
    }
}