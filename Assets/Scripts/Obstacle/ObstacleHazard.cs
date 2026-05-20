using UnityEngine;

public class ObstacleHazard : MonoBehaviour
{
	[SerializeField]
	private bool isDeadly;
	[SerializeField]
	private float bounceForce;
	[SerializeField, Tooltip("If left empty then bounce direction will happen in relation to the normal")]
	private Vector3 bounceDirection;

	[Header("Reset Time")]
	[SerializeField]
	private float resetTime;

	private Collider hitbox;

	private void Awake()
	{
		hitbox = GetComponent<Collider>();
	}

	public bool GetIsDeadly()
	{
		return isDeadly;
	}

	public float GetBounceForce()
	{
		return bounceForce;
	}

	public Vector3 GetBounceDirection()
	{
		return bounceDirection;
	}

	public void DisableCollider()
	{
		hitbox.enabled = false;

		Invoke(nameof(EnableCollider), resetTime);
	}

	public void EnableCollider()
	{
		hitbox.enabled = true;
	}

	public float GetResetTime()
	{
		return resetTime;
	}
}