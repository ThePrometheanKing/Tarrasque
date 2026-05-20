using UnityEngine;

public class ImpactVfxSpawner : MonoBehaviour
{
    [SerializeField] private GameObject impactVfxPrefab;

    private void OnCollisionEnter(Collision collision)
    {
        if (impactVfxPrefab == null || collision.contactCount == 0)
            return;

        PartyController party = collision.collider.GetComponentInParent<PartyController>();
        if (party == null)
            return;

        ContactPoint contact = collision.GetContact(0);
        Instantiate(impactVfxPrefab, contact.point, Quaternion.identity);
    }
}