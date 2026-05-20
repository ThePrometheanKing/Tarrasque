using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerHarpoon : MonoBehaviour
{
	[Header("Harpoon")]
	[SerializeField]
	private float moveSpeed;
	[SerializeField]
	private bool isHunting;
	[SerializeField]
	private bool hasAttachedPlayer;
	[SerializeField]
	private bool isReturning;
	[SerializeField]
	private float returnSpeed;
	[SerializeField]
	private BoxCollider lanceHitbox;
	[SerializeField]
	private Transform originalPosition;
	[SerializeField]
	private float harpoonCooldown;
	[SerializeField]
	private Transform harpoonTip;
	[SerializeField]
	private float harpoonFireForce;
	[SerializeField]
	private LayerMask whatAreObstacles;
	[SerializeField]
	private float harpoonRayDistance;
	[SerializeField]
	private float maxTravelDistance;
	private Transform playerTransform;

	[Header("Target")]
	[SerializeField]
	private float timeToRegainControl;
	private Rigidbody targetRB;
	private HorseController targetController;
	private Collider targetCollider;
	private Vector3 shotAtDirection;

	[Header("Power up")]
	[SerializeField]
	private GameObject currentPowerup;

	[Header("Line")]
	[SerializeField]
	private GameObject chainPrefab;
	private LineRenderer chainRenderer;

	private Transform playerTransfrom;
	private Rigidbody rb;
	private BoxCollider hitbox;
	private HorseController horseController;
	private PlayerData playerData;

	private void Awake()
	{
		rb = GetComponent<Rigidbody>();
		hitbox = GetComponent<BoxCollider>();
		horseController = transform.root.GetComponent<HorseController>();
		playerData = transform.root.GetComponent<PlayerData>();

		playerTransfrom = transform.root;
		originalPosition.localPosition = transform.position;

		Physics.IgnoreCollision(hitbox, playerTransfrom.GetComponentInChildren<Collider>());
	}

	private void Start()
	{
		StopHunting();

		playerTransform = transform.root;
	}

	private void Update()
	{
		if (!isHunting)
		{
			transform.position = originalPosition.position;
			transform.rotation = originalPosition.rotation;
		}
		else
		{
			//if (rb.linearVelocity != shotAtDirection)
			//{
			//	StopHunting();
			//}

			float dist = Vector3.Distance(transform.position, originalPosition.position);

			if (dist >= maxTravelDistance)
			{
				//Cancel hunt
				rb.linearVelocity = Vector3.zero;
				rb.angularVelocity = Vector3.zero;

				isReturning = true;
				hitbox.enabled = false;
			}
		}

		if (isReturning)
		{
			rb.position = Vector3.MoveTowards(rb.position, playerTransfrom.position, returnSpeed * Time.deltaTime);

			if (Vector3.Distance(rb.position, playerTransfrom.position) <= 0.1f)
			{
				StopHunting();
			}
		}

		if (transform.parent == null && chainRenderer != null)
		{
			chainRenderer.SetPosition(0, transform.position);
			chainRenderer.SetPosition(1, originalPosition.position);
		}

		if (hasAttachedPlayer && targetRB != null)
		{
			targetRB.position = harpoonTip.position;
		}
	}

	public void Action(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			if (horseController.GetHarpooned())
			{
				//prevent harpooned player from harpooning
				return;
			}

			//Send harpoon
			//shoot player if has attached player

			if (!isHunting)
			{
				if (hasAttachedPlayer)
				{
					ShootPlayer();
				}
				else
				{
					StartHunting();
				}
			}
		}
	}

	private void StartHunting()
	{
		//set rb to not kinematic
		//unparent from parent
		//activate collider
		transform.parent = null;

		rb.isKinematic = false;
		hitbox.enabled = true;
		lanceHitbox.enabled = false;

		isHunting = true;

		chainRenderer = Instantiate(chainPrefab).GetComponent<LineRenderer>();

		rb.AddForce(transform.forward * moveSpeed, ForceMode.Impulse);

		//shotAtDirection = rb.linearVelocity.normalized;
	}

	private void StopHunting()
	{
		//reattach to parent
		//come back
		//reactivate lance
		//if holding enemy set enemy as child
		//set rb to kinematic
		//re parent to player
		//deactivate collider

		transform.parent = originalPosition;

		rb.isKinematic = true;
		hitbox.enabled = false;
		lanceHitbox.enabled = true;

		isHunting = false;
		isReturning = false;

		if (chainRenderer != null)
		{
			Destroy(chainRenderer.gameObject);
			chainRenderer = null;
		}

		transform.position = originalPosition.position;
		transform.rotation = originalPosition.rotation;

		//shotAtDirection = Vector3.zero;
	}

	private void ShootPlayer()
	{
		//send attached player in forward direction
		if (targetRB == null)
		{
			return;
		}

		Vector3 shootDir = transform.forward;

		RaycastHit hit;

		if (Physics.Raycast(playerTransfrom.position, transform.forward, out hit, harpoonRayDistance, whatAreObstacles))
		{
			//Player shot too close to a wall

			shootDir = shootDir - playerTransfrom.position;
			shootDir.y = 0;

			targetRB.position = hit.point;
		}
		else
		{
			targetRB.position = harpoonTip.position;
		}

		Invoke(nameof(ResetHarpoon), harpoonCooldown);

		targetController.GotShotFromHarpoon(shootDir.normalized, harpoonFireForce, timeToRegainControl);

		targetRB = null;
		targetController = null;
		targetCollider = null;
	}

	private void ResetHarpoon()
	{
		hasAttachedPlayer = false;
	}

	public void DestroyChain()
	{
		if (chainRenderer != null)
		{
			Destroy(chainRenderer.gameObject);
			chainRenderer = null;
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.collider.CompareTag("Obstacle"))
		{
			//hit wall, return to player
			rb.linearVelocity = Vector3.zero;
			rb.angularVelocity = Vector3.zero;

			isReturning = true;
			hitbox.enabled = false;

			return;
		}

		if (collision.collider.CompareTag("Player"))
		{
			//hit player, return to player with target

			rb.linearVelocity = Vector3.zero;
			rb.angularVelocity = Vector3.zero;

			isReturning = true;
			hitbox.enabled = false;

			if (!collision.collider.GetComponentInParent<HorseController>().GetCanGetHarpooned())
			{
				Debug.Log(collision.gameObject.name + " Can not be harpooned");
				return;
			}

			hasAttachedPlayer = true;

			targetRB = collision.collider.GetComponentInParent<Rigidbody>();
			targetController = collision.collider.GetComponentInParent<HorseController>();
			targetCollider = collision.collider;

			targetRB.isKinematic = true;

			targetController.transform.SetParent(playerTransform);
			targetController.transform.localScale = Vector3.one;

			targetController.Harpooned(playerData.GetPlayerPrimaryColor(), this);

			return;
		}

		if (collision != null)
		{
			//Hit generic object
			rb.linearVelocity = Vector3.zero;
			rb.angularVelocity = Vector3.zero;

			isReturning = true;
			hitbox.enabled = false;

			return;
		}
	}

	public bool GetHasAttachedPlayer()
	{
		return hasAttachedPlayer;
	}

	public void ForceReleaseTarget()
	{
		if (targetController != null)
		{
			targetController.BrokeOutFromHarpoon();

			targetRB = null;
			targetController = null;
			targetCollider = null;

			hasAttachedPlayer = false;
		}
	}

	//public void Action(InputAction.CallbackContext context)
	//{
	//	if (context.performed)
	//	{
	//		if (currentPowerup == null)
	//		{
	//			return;
	//		}

	//		var tempPowerup = Instantiate(currentPowerup, transform.position, transform.rotation).GetComponent<BasePowerup>();
	//		Physics.IgnoreCollision(capsuleCollider, tempPowerup.GetComponent<Collider>());
	//		tempPowerup.AssignPlayer(gameObject);

	//		uiManager.UpdatePlayerItemElementUsed(playerData.GetPlayerIndex());

	//		currentPowerup = null;
	//	}
	//}
}