using UnityEngine;
using System.Collections.Generic;

public class BreakableObject : MonoBehaviour
{
    [Header("Detection")]
    [SerializeField] private LayerMask breakLayers;
    [SerializeField] private bool breakOnCatapultProjectile = true;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip breakClip;
    [SerializeField, Range(0f, 1f)] private float breakVolume = 1f;
    [SerializeField, Range(0.1f, 3f)] private float minBreakPitch = 0.95f;
    [SerializeField, Range(0.1f, 3f)] private float maxBreakPitch = 1.05f;

    [Header("Force")]
    [SerializeField] private float forceAmount = 10f;

    [Header("Debris")]
    [SerializeField] private List<Rigidbody> debrisRigidBodies = new();

    private bool hasBroken;

    private void Reset()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Awake()
    {
        audioSource ??= GetComponent<AudioSource>();
    }

    private void Start()
    {
        for (int i = 0; i < debrisRigidBodies.Count; i++)
        {
            if (debrisRigidBodies[i])
                debrisRigidBodies[i].gameObject.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        TryBreak(other.gameObject, other.transform.position);
    }

    private void OnCollisionEnter(Collision collision)
    {
        Vector3 point = collision.contactCount > 0
            ? collision.GetContact(0).point
            : collision.transform.position;

        TryBreak(collision.gameObject, point);
    }

    private void TryBreak(GameObject other, Vector3 impactPoint)
    {
        if (hasBroken || !CanBreakFrom(other))
            return;

        BreakFence(impactPoint);
    }

    private bool CanBreakFrom(GameObject other)
    {
        if (!other)
            return false;

        if (breakOnCatapultProjectile && IsCatapultProjectile(other))
            return true;

        return IsInBreakLayer(other.layer);
    }

    private bool IsInBreakLayer(int layer)
    {
        return (breakLayers.value & (1 << layer)) != 0;
    }

    private static bool IsCatapultProjectile(GameObject other)
    {
        return other.GetComponentInParent<CatapultProjectileDownwardForce>() != null
            || other.GetComponentInParent<CatapultProjectileFreezeOnLand>() != null
            || other.GetComponentInChildren<CatapultProjectileDownwardForce>() != null
            || other.GetComponentInChildren<CatapultProjectileFreezeOnLand>() != null;
    }

    private void BreakFence(Vector3 impactPoint)
    {
        hasBroken = true;

        PlayBreakSound();

        for (int i = 0; i < debrisRigidBodies.Count; i++)
        {
            Rigidbody body = debrisRigidBodies[i];

            if (!body)
                continue;

            body.gameObject.SetActive(true);

            if (body.TryGetComponent(out DestroyAfterEnable destroyAfterEnable))
                destroyAfterEnable.StartDelayedDestroy();

            body.transform.parent = null;

            Vector3 impactDir = body.transform.position - impactPoint;
            body.AddForce(GetRandomDirection(impactDir).normalized * forceAmount, ForceMode.Impulse);
        }

        Destroy(gameObject);
    }

    private void PlayBreakSound()
    {
        if (!breakClip)
            return;

        float pitch = Random.Range(
            Mathf.Min(minBreakPitch, maxBreakPitch),
            Mathf.Max(minBreakPitch, maxBreakPitch)
        );

        GameObject audioObject = new("BreakableObject_BreakSFX");
        audioObject.transform.position = transform.position;

        AudioSource source = audioObject.AddComponent<AudioSource>();
        source.clip = breakClip;
        source.volume = audioSource ? audioSource.volume * breakVolume : breakVolume;
        source.pitch = pitch;
        source.spatialBlend = audioSource ? audioSource.spatialBlend : 1f;
        source.outputAudioMixerGroup = audioSource ? audioSource.outputAudioMixerGroup : null;

        source.Play();

        Destroy(audioObject, breakClip.length / Mathf.Max(0.01f, Mathf.Abs(pitch)));
    }

    private static Vector3 GetRandomDirection(Vector3 impactDir)
    {
        return impactDir.normalized + new Vector3(
            Random.Range(-0.6f, 0.6f),
            Random.Range(0.15f, 0.7f),
            Random.Range(-0.6f, 0.6f)
        );
    }
}