using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Light))]
public class LightFlicker : MonoBehaviour
{
    [Header("Reference")]
    [SerializeField] private Light targetLight;

    [Header("Flicker Intensity")]
    [SerializeField] private float minIntensity = 0.8f;
    [SerializeField] private float maxIntensity = 1.4f;

    [Header("Flicker Speed")]
    [SerializeField] private float flickerSpeed = 12f;

    private float noiseOffset;

    private void Reset()
    {
        targetLight = GetComponent<Light>();
    }

    private void Awake()
    {
        if (targetLight == null)
            targetLight = GetComponent<Light>();

        noiseOffset = Random.Range(0f, 1000f);
    }

    private void Update()
    {
        if (targetLight == null)
            return;

        float noise = Mathf.PerlinNoise(noiseOffset, Time.time * flickerSpeed);
        targetLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, noise);
    }
}