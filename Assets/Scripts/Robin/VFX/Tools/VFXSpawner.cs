using UnityEngine;

public class VFXSpawner : MonoBehaviour
{
    [SerializeField] private GameObject vfxPrefab;
    [SerializeField] private Transform spawnPoint;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SpawnVFX();
        }
    }

    private void SpawnVFX()
    {
        if (vfxPrefab == null)
        {
            Debug.LogWarning("VFXSpawner: No VFX prefab assigned.");
            return;
        }

        Vector3 position = spawnPoint != null ? spawnPoint.position : transform.position;
        Quaternion rotation = spawnPoint != null ? spawnPoint.rotation : transform.rotation;

        Instantiate(vfxPrefab, position, rotation);
    }
}