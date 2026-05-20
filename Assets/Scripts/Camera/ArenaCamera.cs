using System.Collections.Generic;
using UnityEngine;

public class ArenaCamera : MonoBehaviour
{
	[SerializeField]
	private List<Transform> activePlayers = new List<Transform>();

	[Header("Camera")]
	[SerializeField]
	private float cameraBoundsX;
	[SerializeField]
	private float cameraBoundsZ;
	[SerializeField]
	private float followSpeed;

	[Header("Map Bounds")]
	[SerializeField]
	private float mapBoundsX;
	[SerializeField]
	private float mapBoundsZ;

	public static ArenaCamera Instance;

	private void Awake()
	{
		Instance = this;
	}

	private void LateUpdate()
	{
		if (activePlayers.Count == 0)
		{
			return;
		}

		MoveCameraToCenter();
	}

	public void AddActivePlayer(Transform player)
	{
		activePlayers.Add(player);
	}

	public void RemovePlayer(Transform player)
	{
		if (activePlayers.Contains(player))
		{
			activePlayers.Remove(player);
		}
	}

	private Vector3 CalculateCenterOfAllPlayers()
	{
		if (activePlayers.Count == 1)
		{
			return activePlayers[0].position;
		}

		var playerBounds = new Bounds(activePlayers[0].position, Vector3.zero);

		for (int i = 0; i < activePlayers.Count; i++)
		{
			playerBounds.Encapsulate(activePlayers[i].position);
		}

		return playerBounds.center;
	}

	private void MoveCameraToCenter()
	{
		Vector3 center = CalculateCenterOfAllPlayers();

		if (center.x < -cameraBoundsX * 0.5f)
		{
			center.x = -cameraBoundsX * 0.5f;
		}

		if (center.x > cameraBoundsX * 0.5f)
		{
			center.x = cameraBoundsX * 0.5f;
		}

		if (center.z < -cameraBoundsZ * 0.5f)
		{
			center.z = -cameraBoundsZ * 0.5f;
		}

		if (center.z > cameraBoundsZ * 0.5f)
		{
			center.z = cameraBoundsZ * 0.5f;
		}

		center.y = 0;

		transform.position = Vector3.Lerp(transform.position, center, followSpeed * Time.deltaTime);
	}

	public bool CalculateIfPlayerOutOfBounds(Vector3 playerPosition)
	{
		if (playerPosition.x > mapBoundsX * 0.5f || playerPosition.x < -mapBoundsX * 0.5f)
		{
			Debug.Log("Player too far in X");
			return true;
		}

		if (playerPosition.z > mapBoundsZ * 0.5f || playerPosition.z < -mapBoundsZ * 0.5f)
		{
			Debug.Log("Player too far in X");
			return true;
		}

		return false;
	}

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.white;
		Vector3 cameraBounds = new Vector3(cameraBoundsX, 1f, cameraBoundsZ);
		Gizmos.DrawWireCube(Vector3.zero, cameraBounds);

		Gizmos.color = Color.red;
		Vector3 mapBounds = new Vector3(mapBoundsX, 1f, mapBoundsZ);
		Gizmos.DrawWireCube(Vector3.zero, mapBounds);
	}
}