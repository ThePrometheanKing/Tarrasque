using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CatapultProjectileDownwardForce : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody rb;

    [Header("Downward Force")]
    [SerializeField] private float downwardForce = 20f;
    [SerializeField] private ForceMode forceMode = ForceMode.Force;

    private void Reset()
    {
        rb = GetComponent<Rigidbody>();
    }

    private void Awake()
    {
        rb ??= GetComponent<Rigidbody>();
    }

    private void OnEnable()
    {
        rb ??= GetComponent<Rigidbody>();

        if (!rb)
            return;

#if UNITY_6000_0_OR_NEWER
        rb.linearVelocity = Vector3.zero;
#else
        rb.velocity = Vector3.zero;
#endif

        rb.angularVelocity = Vector3.zero;
    }

    private void FixedUpdate()
    {
        if (!rb || rb.constraints == RigidbodyConstraints.FreezeAll)
            return;

        rb.AddForce(Vector3.down * downwardForce, forceMode);
    }
}