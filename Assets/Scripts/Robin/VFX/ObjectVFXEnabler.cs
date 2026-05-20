using System.Collections;
using UnityEngine;

public class ObjectVFXEnabler : MonoBehaviour
{
    [Header("Sphere")]
    [SerializeField] private Transform sphereVisual;
    [SerializeField] private Vector3 targetScale = Vector3.one;
    [SerializeField] private float scaleInTime = 0.05f;
    [SerializeField] private float scaleOutTime = 0.03f;

    [Header("Particles")]
    [SerializeField] private ParticleSystem[] particles;

    [Header("Lifetime")]
    [SerializeField] private float destroyAfter = 2f;

    private void OnEnable()
    {
        if (sphereVisual != null)
        {
            sphereVisual.localScale = Vector3.zero;
            StartCoroutine(ScaleRoutine());
        }

        for (int i = 0; i < particles.Length; i++)
        {
            if (particles[i] == null) continue;
            particles[i].Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            particles[i].Play(true);
        }

        if (destroyAfter > 0f)
            Destroy(gameObject, destroyAfter);
    }

    private IEnumerator ScaleRoutine()
    {
        float t = 0f;

        while (t < scaleInTime)
        {
            t += Time.deltaTime;
            sphereVisual.localScale = Vector3.Lerp(Vector3.zero, targetScale, scaleInTime <= 0f ? 1f : t / scaleInTime);
            yield return null;
        }

        t = 0f;

        while (t < scaleOutTime)
        {
            t += Time.deltaTime;
            sphereVisual.localScale = Vector3.Lerp(targetScale, Vector3.zero, scaleOutTime <= 0f ? 1f : t / scaleOutTime);
            yield return null;
        }

        sphereVisual.localScale = Vector3.zero;
    }
}