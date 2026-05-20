using System.Collections.Generic;
using UnityEngine;

public class ArenaCamera : MonoBehaviour
{
	[SerializeField]
	private List<Transform> activePlayers = new List<Transform>();
	[SerializeField]
	private float cameraBoundsX;
	[SerializeField]
	private float cameraBoundsZ;

	[SerializeField]
	private float followSpeed;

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

	private void OnDrawGizmos()
	{
		Vector3 cameraBounds = new Vector3(cameraBoundsX, 1f, cameraBoundsZ);
		Gizmos.DrawWireCube(Vector3.zero, cameraBounds);
	}
}