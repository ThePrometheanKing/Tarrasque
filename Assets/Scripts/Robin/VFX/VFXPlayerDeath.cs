using System.Collections.Generic;
using UnityEngine;

public class VFXPlayerDeath : MonoBehaviour
{
	[Header("Body Parts")]
	[SerializeField] private GameObject[] bodyPartPrefabs;
	[SerializeField] private Transform spawnRoot;

	[Header("Force")]
	[SerializeField] private float minForce = 5000f;
	[SerializeField] private float maxForce = 8008f;
	[SerializeField] private Vector3 forceDirection = Vector3.up;
	[SerializeField] private float randomDirectionSpread = 0.75f;
	[SerializeField] private float randomTorque = 10f;

	[Header("Cleanup")]
	[SerializeField] private bool destroySpawnerAfterSpawn = true;

	private void OnEnable()
	{
		SpawnBodyParts();

		Invoke(nameof(DestroyAfterDelay), 4f);
	}

	private void DestroyAfterDelay()
	{
		if (destroySpawnerAfterSpawn)
			Destroy(gameObject);
	}

	private void SpawnBodyParts()
	{
		if (bodyPartPrefabs == null || bodyPartPrefabs.Length == 0)
			return;

		Vector3 spawnPosition = spawnRoot != null ? spawnRoot.position : transform.position;
		Quaternion spawnRotation = spawnRoot != null ? spawnRoot.rotation : transform.rotation;

		Vector3 baseDirection = forceDirection.sqrMagnitude > 0.0001f ? forceDirection.normalized : Vector3.up;

		for (int i = 0; i < bodyPartPrefabs.Length; i++)
		{
			GameObject prefab = bodyPartPrefabs[i];
			if (prefab == null) continue;

			GameObject instance = Instantiate(prefab, spawnPosition, spawnRotation);

			instance.GetComponent<DestroyAfterEnable>().StartDelayedDestroy();

			Rigidbody rb = instance.GetComponent<Rigidbody>();
			if (rb == null) continue;

			Vector3 randomOffset = Random.insideUnitSphere * randomDirectionSpread;
			Vector3 finalDirection = (baseDirection + randomOffset).normalized;
			float force = Random.Range(minForce, maxForce);

			rb.AddForce(finalDirection.normalized * force, ForceMode.Impulse);
			rb.AddTorque(Random.insideUnitSphere * randomTorque, ForceMode.Impulse);
		}
	}
}