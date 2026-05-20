using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CatapultProjectileFreezeOnLand : MonoBehaviour
{
    public static event Action<Vector3> Landed;

    [Header("References")]
    [SerializeField] private Rigidbody rb;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private CameraFeedback cameraFeedback;

    [Header("Ground Detection")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float groundedYOffset = 0f;

    [Header("Freeze")]
    [SerializeField] private bool freezeOnLand = true;

    [Header("Feedback")]
    [SerializeField] private bool shakeCameraOnLand = true;
    [SerializeField] private AudioClip groundHitClip;
    [SerializeField, Range(0f, 1f)] private float groundHitVolume = 1f;

    [Header("Ground Impact Sprite")]
    [SerializeField] private SpriteRenderer groundImpactPrefab;
    [SerializeField] private float groundImpactYOffset = 0.02f;
    [SerializeField] private bool randomizeGroundImpactRotation = true;
    [SerializeField] private Vector3 groundImpactRandomAxis = Vector3.up;
    [SerializeField] private bool parentGroundImpactToProjectileGroup = true;
    [SerializeField] private float destroyGroundImpactAfter = 0f;

    [Header("Impact VFX")]
    [SerializeField] private GameObject impactVFXPrefab;
    [SerializeField] private float impactVFXYOffset = 0.02f;

    private bool hasLanded;
    private RigidbodyConstraints defaultConstraints;

    private void Reset()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    private void Awake()
    {
        rb ??= GetComponent<Rigidbody>();
        audioSource ??= GetComponent<AudioSource>();

        if (!cameraFeedback && Camera.main)
            cameraFeedback = Camera.main.GetComponent<CameraFeedback>();

        if (rb)
            defaultConstraints = rb.constraints;
    }

    private void OnEnable()
    {
        hasLanded = false;

        rb ??= GetComponent<Rigidbody>();

        if (!rb)
            return;

        rb.constraints = defaultConstraints;
        rb.isKinematic = false;

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector3.zero;
#else
        rb.velocity = Vector3.zero;
#endif

        rb.angularVelocity = Vector3.zero;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasLanded || !IsGround(collision.gameObject))
            return;

        hasLanded = true;

        ContactPoint contact = collision.GetContact(0);
        Vector3 impactPoint = contact.point;
        float visualGroundY = GetVisualGroundY(impactPoint);

        if (freezeOnLand)
            FreezeProjectile(impactPoint);

        SpawnGroundImpact(impactPoint, visualGroundY);
        SpawnImpactVFX(impactPoint, visualGroundY);
        PlayGroundHitSFX();

        if (shakeCameraOnLand && cameraFeedback)
            cameraFeedback.Shake();

        Landed?.Invoke(impactPoint);
    }

    private void FreezeProjectile(Vector3 impactPoint)
    {
        Vector3 p = transform.position;
        p.y = impactPoint.y + groundedYOffset;
        transform.position = p;

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector3.zero;
#else
        rb.velocity = Vector3.zero;
#endif

        rb.angularVelocity = Vector3.zero;
        rb.constraints = RigidbodyConstraints.FreezeAll;
    }

    private float GetVisualGroundY(Vector3 impactPoint)
    {
        return transform.parent ? transform.parent.position.y : impactPoint.y;
    }

    private void SpawnGroundImpact(Vector3 impactPoint, float groundY)
    {
        if (!groundImpactPrefab)
            return;

        Vector3 pos = new(
            impactPoint.x,
            groundY + groundImpactYOffset,
            impactPoint.z
        );

        Transform parent = parentGroundImpactToProjectileGroup && transform.parent
            ? transform.parent
            : null;

        Quaternion rot = groundImpactPrefab.transform.rotation;

        if (randomizeGroundImpactRotation)
            rot *= Quaternion.AngleAxis(UnityEngine.Random.Range(0f, 360f), groundImpactRandomAxis);

        SpriteRenderer impact = Instantiate(groundImpactPrefab, pos, rot, parent);

        if (destroyGroundImpactAfter > 0f)
            Destroy(impact.gameObject, destroyGroundImpactAfter);
    }

    private void SpawnImpactVFX(Vector3 impactPoint, float groundY)
    {
        if (!impactVFXPrefab)
            return;

        Vector3 pos = new(
            impactPoint.x,
            groundY + impactVFXYOffset,
            impactPoint.z
        );

        Instantiate(impactVFXPrefab, pos, impactVFXPrefab.transform.rotation);
    }

    private void PlayGroundHitSFX()
    {
        if (audioSource && groundHitClip)
            audioSource.PlayOneShot(groundHitClip, groundHitVolume);
    }

    private bool IsGround(GameObject other)
    {
        return (groundLayer.value & (1 << other.layer)) != 0;
    }
}