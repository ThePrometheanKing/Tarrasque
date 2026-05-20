using System.Collections;
using UnityEngine;

public class ImpactLightFlash : MonoBehaviour
{
    [SerializeField] private Light targetLight;
    [SerializeField] private float impactIntensity = 5f;
    [SerializeField] private float fadeInTime = 0.03f;
    [SerializeField] private float holdTime = 0.05f;
    [SerializeField] private float fadeOutTime = 0.08f;

    private float defaultIntensity;
    private Coroutine routine;

    private void Awake()
    {
        if (targetLight != null)
            defaultIntensity = targetLight.intensity;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (targetLight == null || collision.collider.GetComponentInParent<PartyController>() == null)
            return;

        if (routine != null)
            StopCoroutine(routine);

        routine = StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        float t = 0f;

        while (t < fadeInTime)
        {
            t += Time.deltaTime;
            targetLight.intensity = Mathf.Lerp(defaultIntensity, impactIntensity, t / fadeInTime);
            yield return null;
        }

        targetLight.intensity = impactIntensity;

        if (holdTime > 0f)
            yield return new WaitForSeconds(holdTime);

        t = 0f;

        while (t < fadeOutTime)
        {
            t += Time.deltaTime;
            targetLight.intensity = Mathf.Lerp(impactIntensity, defaultIntensity, t / fadeOutTime);
            yield return null;
        }

        targetLight.intensity = defaultIntensity;
    }
}