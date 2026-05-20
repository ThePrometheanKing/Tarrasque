using System.Collections.Generic;
using UnityEngine;

public class CollectableManager : MonoBehaviour
{
	[Header("Spawning")]
	[SerializeField]
	private float spawnTime;
	[SerializeField]
	private GameObject collectableObject;
	[SerializeField]
	private List<GameObject> possiblePowerups = new List<GameObject>();

	[SerializeField]
	private Vector2 mapSize;

	private void Start()
	{
		InvokeRepeating(nameof(SpawnPowerup), 1, spawnTime);
	}

	private void SpawnPowerup()
	{
		var randPower = Random.Range(0, possiblePowerups.Count);

		var xValue = mapSize.x * 0.5f;
		var yValue = mapSize.y * 0.5f;

		var randX = Random.Range(-xValue, xValue);
		var randZ = Random.Range(-yValue, yValue);

		var temp = Instantiate(collectableObject, transform.position + new Vector3(randX, 0, randZ), Quaternion.identity);
		temp.GetComponent<Collectable>().SetPowerUp(possiblePowerups[randPower]);
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.green;
		Vector3 cubeBounds = new Vector3(mapSize.x, 1, mapSize.y);
		Gizmos.DrawWireCube(transform.position, cubeBounds);
	}
}