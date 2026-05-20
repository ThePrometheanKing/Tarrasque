using UnityEngine;

public class RunInCollision : MonoBehaviour
{
	private PlayerData playerData;
	private PlayerCollisionManager collisionManager;
	private Transform target;
	private Rigidbody rb;

	private void Awake()
	{
		rb = GetComponent<Rigidbody>();
	}

	private void Update()
	{
		if (target != null)
		{
			rb.position = target.position;
		}
	}

	public void SetValues(PlayerData newData, PlayerCollisionManager newCollision, Transform newTarget)
	{
		playerData = newData;
		collisionManager = newCollision;
		target = newTarget;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Obstacle"))
		{
			if (other.TryGetComponent<ObstacleHazard>(out ObstacleHazard obstacleHazard))
			{
				if (obstacleHazard.gameObject.name[0] == 'S')
				{
					//Hit shield
					collisionManager.WasBouncedFromShield();
					collisionManager.GetPartyController().AutoReleaseFromHook();

					var dir = transform.position - other.transform.parent.parent.position;
					dir.Normalize();
					dir = new Vector3(dir.x, 0, dir.z);

					collisionManager.BounceInDirectionAtMaxSpeed(dir);

					Destroy(gameObject);
					return;
				}

				if (obstacleHazard.GetIsDeadly())
				{
					collisionManager.KillPlayer();
					Destroy(gameObject);
					return;
				}
				else
				{
					collisionManager.GetPartyController().AutoReleaseFromHook();

					var dir = transform.position - other.transform.parent.parent.position;
					dir.Normalize();
					dir = new Vector3(dir.x, 0, dir.z);

					collisionManager.BounceInDirectionAtMaxSpeed(dir);
					Destroy(gameObject);
					return;
				}
			}
		}
	}
}