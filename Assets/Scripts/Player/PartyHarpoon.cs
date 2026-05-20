using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PartyHarpoon : MonoBehaviour
{
	//Harpoon to harpoon collision

	[Header("Harpoon State")]
	[SerializeField]
	private bool isAttached;
	[SerializeField]
	private bool isReturning;
	[SerializeField]
	private Transform harpoonOrigin;

	[Header("Movement")]
	[SerializeField]
	private float fireSpeed;
	[SerializeField]
	private float returnSpeed;
	[SerializeField]
	private float maxLength;

	[Header("Jousting")]
	[SerializeField]
	private int joustDamage;

	[Header("Shooting")]
	[SerializeField]
	private float shootForce;
	[SerializeField]
	private float meleeGracePeriodOnShoot;
	[SerializeField]
	private float killAttributionDuration;

	[Header("Shooting Through Wall Prevention")]
	[SerializeField]
	private float wallPreventionRayLength;
	[SerializeField]
	private LayerMask whatAreObstacles;

	[Header("Parent Player")]
	[SerializeField]
	private SphereCollider playerHitbox;

	[Header("Harpooned Player")]
	[SerializeField]
	private bool hasHarpoonedPlayer;
	[SerializeField]
	private Transform harpoonTip;
	[SerializeField]
	private float timeToIgnoreLastHookedPlayer;
	private Rigidbody targetRB;
	private PartyController targetController;
	private Collider targetCollider;
	private PlayerCollisionManager targetCollisionManager;
	private Collider lastEnemyCollider;

	[Header("Run in")]
	[SerializeField]
	private float runInBackwardsForce;

	[Header("Chain")]
	[SerializeField]
	private GameObject harpoonChain;
	private LineRenderer currentChain;

	[Header("Parry")]
	[SerializeField]
	private SphereCollider parryHitbox;

	[Header("VFX")]
	[SerializeField]
	private GameObject hookVFX;
	[SerializeField]
	private GameObject parryVFX;
	[SerializeField]
	private GameObject clashVFX;
	[SerializeField]
	private GameObject defaultCollisionVFX;

	private bool spawnedHookVFXThisShot;
	private bool spawnedClashVFXThisShot;
	private bool spawnedDefaultCollisionVFXThisShot;

	private Rigidbody rb;
	private BoxCollider hitbox;
	private PlayerCollisionManager playerCollisionManager;
	private PlayerData playerData;

	private void Awake()
	{
		rb = GetComponent<Rigidbody>();
		hitbox = GetComponent<BoxCollider>();
		playerCollisionManager = GetComponentInParent<PlayerCollisionManager>();
		playerData = GetComponentInParent<PlayerData>();
		Physics.IgnoreCollision(hitbox, transform.root.GetComponentInChildren<Collider>());
		Physics.IgnoreCollision(hitbox, parryHitbox);
	}

	private void Start()
	{
		isAttached = true;

		rb.isKinematic = false;
	}

	private void Update()
	{
		if (!isAttached)
		{
			float dist = Vector3.Distance(transform.position, playerHitbox.transform.position);

			if (dist > maxLength)
			{
				HarpoonReturn();
			}

			currentChain.SetPosition(0, transform.position);
			currentChain.SetPosition(1, harpoonOrigin.position);
		}
		else
		{
			if (transform.localPosition != Vector3.zero)
			{
				transform.localPosition = Vector3.zero;
			}

			if (transform.localRotation != Quaternion.identity)
			{
				transform.localRotation = Quaternion.identity;
			}
		}

		if (isReturning)
		{
			rb.position = Vector3.MoveTowards(rb.position, harpoonOrigin.position, returnSpeed * Time.deltaTime);

			if (Vector3.Distance(rb.position, harpoonOrigin.position) <= 0.1f)
			{
				AttachHarpoon();
			}
		}
	}

	private void FixedUpdate()
	{
		if (hasHarpoonedPlayer)
		{
			targetRB.position = harpoonTip.position;
		}
	}

	public void Action(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			if (!enabled)
			{
				return;
			}

			if (isAttached)
			{
				if (hasHarpoonedPlayer)
				{
					ShootPlayer();
				}
				else
				{
					DetachHarpoon();
				}
			}
		}
	}

	private void DetachHarpoon()
	{
		transform.parent = null;

		isAttached = false;

		spawnedHookVFXThisShot = false;
		spawnedClashVFXThisShot = false;
		spawnedDefaultCollisionVFXThisShot = false;

		//rb.isKinematic = false;
		rb.linearVelocity = transform.forward.normalized * fireSpeed;

		rb.interpolation = RigidbodyInterpolation.Interpolate;
		rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

		currentChain = Instantiate(harpoonChain, Vector3.zero, Quaternion.identity).GetComponent<LineRenderer>();
		currentChain.material.color = playerData.GetPlayerPrimaryColor();
	}

	public void HarpoonReturn()
	{
		if (!rb.isKinematic)
		{
			rb.linearVelocity = Vector3.zero;
			rb.angularVelocity = Vector3.zero;
		}

		isReturning = true;
		hitbox.enabled = false;
	}

	public void AttachHarpoon()
	{
		isAttached = true;
		isReturning = false;
		hitbox.enabled = true;
		//rb.isKinematic = true;

		transform.parent = harpoonOrigin;
		transform.position = harpoonOrigin.position;
		transform.rotation = harpoonOrigin.rotation;

		if (currentChain != null)
		{
			Destroy(currentChain.gameObject);
			currentChain = null;
		}

		rb.interpolation = RigidbodyInterpolation.None;
		rb.collisionDetectionMode = CollisionDetectionMode.Discrete;

		ResumeCollisions();
	}

	private void ShootPlayer()
	{
		hitbox.enabled = true;

		targetController.ReleaseFromHarpoon();
		targetCollisionManager.WasShotByOtherPlayer(killAttributionDuration);

		RaycastHit hit;

		if (Physics.Raycast(playerHitbox.transform.position, transform.forward, out hit, wallPreventionRayLength, whatAreObstacles))
		{
			//Shot player too close to a wall, prevent from shooting outside the map
			targetRB.position = hit.point;
			Vector3 reflectedDir = Vector3.Reflect(transform.forward, hit.normal);
			targetCollisionManager.BounceInDirectionAtMaxSpeed(reflectedDir);
		}
		else
		{
			targetCollisionManager.BounceInDirectionAtMaxSpeed(transform.forward);
		}

		Invoke(nameof(ResetCollision), meleeGracePeriodOnShoot);

		targetRB = null;
		targetController = null;
		//targetCollider = null;
		targetCollisionManager = null;

		hasHarpoonedPlayer = false;
	}

	public void ForcedReleasePlayer()
	{
		if (!hasHarpoonedPlayer)
		{
			return;
		}

		//lastEnemyCollider = enemyHitbox;
		//Physics.IgnoreCollision(hitbox, lastEnemyCollider, true);

		//Invoke(nameof(ResetCollisionWithLastEnemy), timeToIgnoreLastHookedPlayer);

		hitbox.enabled = true;

		targetController.ReleaseFromHarpoon();

		Invoke(nameof(ResetCollision), meleeGracePeriodOnShoot);

		targetRB = null;
		targetController = null;
		//targetCollider = null;
		targetCollisionManager = null;

		hasHarpoonedPlayer = false;
	}

	//private void ResetCollisionWithLastEnemy()
	//{
	//	Physics.IgnoreCollision(hitbox, lastEnemyCollider, false);
	//}

	private void AttachPlayerToHarpoon(GameObject enemyPlayer)
	{
		targetRB = enemyPlayer.GetComponent<Rigidbody>();
		targetController = enemyPlayer.GetComponent<PartyController>();
		targetCollider = enemyPlayer.GetComponentInChildren<Collider>();
		targetCollisionManager = enemyPlayer.GetComponent<PlayerCollisionManager>();
		targetCollisionManager.WasHookedByOtherPlayer(playerData);

		Physics.IgnoreCollision(hitbox, targetCollider, true);

		targetController.Harpooned(this);
	}

	private void ResetCollision()
	{
		Physics.IgnoreCollision(hitbox, targetCollider, false);
		targetCollider = null;
	}

	public void BounceBackOnRunIn()
	{
		playerCollisionManager.BounceInDirectionWithForce(-transform.forward, runInBackwardsForce);
	}

	public void PauseCollisions()
	{
		hitbox.enabled = false;
	}

	public void ResumeCollisions()
	{
		hitbox.enabled = true;
	}

	public void ForceDestroyChain()
	{
		if (currentChain != null)
		{
			Destroy(currentChain.gameObject);
			currentChain = null;
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (playerData.GetPlayerController().GetIsHarpooned() || playerData.GetPlayerIsDead())
		{
			return;
		}

		if (collision.collider.CompareTag("Player"))
		{
			if (collision.gameObject.GetComponent<PlayerData>().GetPlayerIsInvincible())
			{
				HarpoonReturn();
				PauseCollisions();
				return;
			}

			AttachPlayerToHarpoon(collision.transform.root.gameObject);

			if (!spawnedHookVFXThisShot && hookVFX != null)
			{
				Instantiate(hookVFX, collision.contacts[0].point, Quaternion.identity);
				spawnedHookVFXThisShot = true;
			}

			hasHarpoonedPlayer = true;
			PauseCollisions();
		}

		if (collision.collider.CompareTag("Harpoon"))
		{
			if (collision.gameObject.GetComponent<PartyHarpoon>().GetPlayerData().GetPlayerIsInvincible())
			{
				HarpoonReturn();
				PauseCollisions();

				return;
			}

			if (collision.collider.GetComponent<PartyHarpoon>().isAttached)
			{
				//if other harpoon is attached, bounce that player back

				if (isAttached && transform.position != Vector3.zero)
				{
					HarpoonReturn();
					Debug.Log("Illegal collision");
					return;
				}

				Vector3 dir = collision.transform.position - transform.position;

				if (!collision.gameObject.GetComponent<PartyHarpoon>().GetPlayerData().GetPlayerIsInvincible())
				{
					collision.collider.GetComponent<PartyHarpoon>().GetPlayerCollisionManager().BounceInDirectionAtMaxSpeed(dir);
					Debug.Log("collision while other player has harpoon attached and is not invincible: " + transform.position);
				}
			}
			else
			{
				//if this mid air harpoon hits another harpoon (regardless of if mid air or attached), return this harpoon to caster

				HarpoonReturn();
			}

			if (!spawnedClashVFXThisShot && clashVFX != null)
			{
				Instantiate(clashVFX, collision.contacts[0].point, Quaternion.identity);
				spawnedClashVFXThisShot = true;
			}

			PauseCollisions();
		}

		if (collision.collider.CompareTag("Obstacle"))
		{
			if (!spawnedDefaultCollisionVFXThisShot && defaultCollisionVFX != null)
			{
				Instantiate(defaultCollisionVFX, collision.contacts[0].point, Quaternion.identity);
				spawnedDefaultCollisionVFXThisShot = true;
			}

			PauseCollisions();
		}

		if (collision.collider != null)
		{
			HarpoonReturn();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Parry"))
		{
			if (isAttached)
			{
				return;
			}

			var dist = Vector3.Distance(harpoonTip.position, other.transform.root.position);

			if (dist > playerCollisionManager.GetMinParryDistance())
			{
				//Parry
				if (parryVFX != null)
				{
					var temp = Instantiate(parryVFX, harpoonTip.position, Quaternion.identity);
					//Get colour of other player to display in parry vfx
				}

				HarpoonReturn();

				Debug.Log("Parried " + dist);
			}
			else
			{
				//Too late to parry
				Debug.Log("Parry too late " + dist);
			}
		}
	}

	public bool GetHasHarpoonedPlayer()
	{
		return hasHarpoonedPlayer;
	}

	public PlayerCollisionManager GetPlayerCollisionManager()
	{
		return playerCollisionManager;
	}

	public PlayerData GetPlayerData()
	{
		return playerData;
	}
}