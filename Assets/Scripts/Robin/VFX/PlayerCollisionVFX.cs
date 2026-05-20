using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class PlayerCollisionVFX : MonoBehaviour
{
	[Header("Obstacle Detection")]
	[SerializeField] private string obstacleTag = "Obstacle";

	[Header("VFX")]
	[SerializeField] private GameObject collisionVFXPrefab;
	[SerializeField] private bool alignToCollisionNormal = true;
	[SerializeField] private Vector3 positionOffset;
	[SerializeField] private Vector3 rotationOffset;

	[Header("Spawn Protection")]
	[SerializeField] private float spawnCooldown = 0.15f;
	[SerializeField] private bool oneSpawnPerObstacleUntilExit = true;

	private float lastSpawnTime = -999f;
	private readonly HashSet<Collider> touchedObstacles = new HashSet<Collider>();

	private void OnCollisionEnter(Collision collision)
	{
		if (collisionVFXPrefab == null)
		{
			return;
		}

		if (!collision.collider.CompareTag(obstacleTag))
		{
			return;
		}

		if (Time.time < lastSpawnTime + spawnCooldown)
		{
			return;
		}

		if (oneSpawnPerObstacleUntilExit && !touchedObstacles.Add(collision.collider))
		{
			return;
		}

		SpawnVFX(collision);
		lastSpawnTime = Time.time;
	}

	private void OnCollisionExit(Collision collision)
	{
		if (!oneSpawnPerObstacleUntilExit)
		{
			return;
		}

		if (collision.collider.CompareTag(obstacleTag))
		{
			touchedObstacles.Remove(collision.collider);
		}
	}

	private void SpawnVFX(Collision collision)
	{
		ContactPoint contact = collision.GetContact(0);

		Quaternion spawnRotation = alignToCollisionNormal
			? Quaternion.LookRotation(contact.normal) * Quaternion.Euler(rotationOffset)
			: Quaternion.Euler(rotationOffset);

		Instantiate(collisionVFXPrefab, contact.point + positionOffset, spawnRotation);
	}
}