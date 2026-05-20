using UnityEngine;
using UnityEngine.InputSystem;

public class HorseController : MonoBehaviour
{
	[SerializeField]
	private bool isKeyboardHorse;
	private bool autoMove;

	[Header("Movement")]
	[SerializeField]
	private float moveSpeed = 5f;
	[SerializeField]
	private float maxSpeed = 10f;
	private const float SPEED_MULTIPLIER = 10f;

	[Header("Rotation")]
	[SerializeField]
	private float rotateSpeed;

	[Header("Break")]
	[SerializeField]
	private bool isBreaking;
	[SerializeField]
	private float breakSpeed;
	[SerializeField]
	private float breakRotationMultiplier;

	[Header("Bounce")]
	[SerializeField]
	private float bounceForce;
	private const float BOUNCE_MULTIPLIER = 40f;
	//private float velocityNormalized;
	[SerializeField]
	private float lanceBounceForce;

	[Header("Death")]
	[SerializeField]
	private float maxDamageAllowed;

	[Header("Harpoon")]
	[SerializeField]
	private int inputsNeededToBreakoutOfHarpoon;
	private int currentInputs;
	private bool isHarpooned;
	private bool canBeHarpooned;
	private PlayerHarpoon enemyHarpoon;

	[Header("Lance")]
	[SerializeField]
	private BoxCollider playerLanceHitbox;

	[Header("Dust")]
	private ParticleSystem dust;
	private ParticleSystemRenderer dustRenderer;
	[SerializeField]
	private GameObject deathVFX;

	private Vector2 moveInput;
	private Vector3 move;

	public bool isAlive;

	private Rigidbody rb;
	private CapsuleCollider capsuleCollider;
	private PlayerData playerData;
	private UIManager uiManager;
	private ArenaCamera arenaCamera;
	private PlayerHarpoon playerHarpoon;
	private UIWorldPlayer worldUI;
	private RoundManager roundManager;

	private void Awake()
	{
		rb = GetComponent<Rigidbody>();
		capsuleCollider = GetComponentInChildren<CapsuleCollider>();
		playerData = GetComponent<PlayerData>();
		dust = GetComponentInChildren<ParticleSystem>();
		dustRenderer = dust.GetComponent<ParticleSystemRenderer>();
		playerHarpoon = GetComponentInChildren<PlayerHarpoon>();
		worldUI = GetComponentInChildren<UIWorldPlayer>();
	}

	private void Start()
	{
		arenaCamera = ArenaCamera.Instance;
		uiManager = UIManager.Instance;
		roundManager = RoundManager.Instance;

		//	roundManager.AddPlayer(this);

		dustRenderer.material.color = playerData.GetPlayerPrimaryColor();

		canBeHarpooned = true;
		isAlive = true;

		//worldUI.SetPlayerText(playerData.GetPlayerIndex().ToString(), playerData.GetPlayerColor());

		UpdateUI();
	}

	private void FixedUpdate()
	{
		if (isHarpooned)
		{
			SpeedLimiter();
			return;
		}

		move = new Vector3(moveInput.x, 0, moveInput.y);

		//velocityNormalized = rb.linearVelocity.magnitude;

		if (autoMove)
		{
			rb.AddForce(transform.forward * moveSpeed * SPEED_MULTIPLIER * Time.fixedDeltaTime, ForceMode.Impulse);
		}

		if (isBreaking)
		{
			transform.Rotate(0, move.x * rotateSpeed * breakRotationMultiplier * Time.fixedDeltaTime, 0);

			rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, breakSpeed * Time.fixedDeltaTime);
		}
		else
		{
			transform.Rotate(0, move.x * rotateSpeed * Time.fixedDeltaTime, 0);
		}

		if (autoMove)
		{
			rb.linearVelocity = Vector3.ClampMagnitude(rb.linearVelocity, moveSpeed);
		}

		SpeedLimiter();
	}

	private void SpeedLimiter()
	{
		if (rb.linearVelocity.y > 2)
		{
			rb.linearVelocity = new Vector3(rb.linearVelocity.x, -1, rb.linearVelocity.z);
		}

		if (rb.linearVelocity.magnitude > maxSpeed)
		{
			Vector3 limitedVelocity = rb.linearVelocity.normalized * maxSpeed;
			rb.linearVelocity = limitedVelocity;
		}
	}

	public void Move(InputAction.CallbackContext context)
	{
		if (isHarpooned)
		{
			return;
		}

		moveInput = context.ReadValue<Vector2>();
	}

	public void Right(InputAction.CallbackContext context)
	{
		if (isHarpooned)
		{
			return;
		}

		moveInput.x = context.ReadValue<float>();
	}

	public void Left(InputAction.CallbackContext context)
	{
		if (isHarpooned)
		{
			return;
		}

		moveInput.x = -context.ReadValue<float>();
	}

	public void Accelerate(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			if (isHarpooned)
			{
				//spam A to break free
				HarpoonBreakSpam();
				return;
			}

			if (isKeyboardHorse)
			{
				autoMove = true;
			}
			else
			{
				rb.AddForce(transform.forward * moveSpeed * SPEED_MULTIPLIER, ForceMode.Impulse);
			}
		}

		if (context.canceled)
		{
			autoMove = false;
		}
	}

	public void Break(InputAction.CallbackContext context)
	{
		if (isHarpooned)
		{
			return;
		}

		if (context.performed)
		{
			isBreaking = true;
		}

		if (context.canceled)
		{
			isBreaking = false;
		}
	}

	private void OnCollisionExit(Collision collision)
	{
		if (collision.collider.CompareTag("Obstacle"))
		{
			//Debug.Log(name + " Body Hit Obstacle: " + collision.collider.name);
			ObstacleCollision();
		}

		if (collision.collider.CompareTag("Player"))
		{
			//Debug.Log(name + " Body Hit Body: " + collision.collider.name);
			//collision.collider.GetComponentInParent<HorseController>().PlayerToPlayerCollision(playerData.GetPlayerCollisionDamage(), transform.position);
		}

		if (collision.collider.CompareTag("Collectable"))
		{
			//Assign powerup to harpoon
			//currentPowerup = collision.collider.GetComponent<Collectable>().PowerupCollected();
			//uiManager.UpdatePlayerItemElementReady(playerData.GetPlayerIndex());
			//	Destroy(collision.gameObject);
		}

		if (collision.collider.CompareTag("OutOfBounds"))
		{
			MoveToSpawn();
		}
	}

	public void ObstacleCollision()
	{
		//Triggered when hitting a wall / obstacle

		//Get wall damage if any then apply it
		//bounceForce += damageToTake;

		rb.linearVelocity *= bounceForce * BOUNCE_MULTIPLIER;

		//Debug.Log(bounceForce);

		UpdateUI();
	}

	public void PlayerToPlayerCollision(float damageToTake, Vector3 impactPoint)
	{
		//Triggered when hitting another player
		bounceForce += damageToTake;

		PlayerDeath();

		//Vector3 backwardsDir = transform.position - impactPoint;
		//backwardsDir = backwardsDir.normalized;

		rb.linearVelocity = Vector3.zero;

		rb.AddForce(GetBackwardsDirectionOfCollisionPoint(impactPoint) * bounceForce * BOUNCE_MULTIPLIER, ForceMode.Impulse);
		//Debug.Log(bounceForce);

		UpdateUI();
	}

	public void LanceToPlayerCollision(float damageToTake, Vector3 impactPoint)
	{
		//Triggered when hitting another player with lance
		bounceForce += damageToTake;

		PlayerDeath();

		//Vector3 backwardsDir = transform.position - impactPoint;
		//backwardsDir = backwardsDir.normalized;

		rb.linearVelocity = Vector3.zero;

		rb.AddForce(GetBackwardsDirectionOfCollisionPoint(impactPoint) * bounceForce * BOUNCE_MULTIPLIER, ForceMode.Impulse);
		//Debug.Log(bounceForce);

		UpdateUI();
	}

	public void LanceToLanceCollision(Vector3 impactPoint)
	{
		//Triggered when hitting another lance with lance

		//Vector3 backwardsDir = transform.position - impactPoint;
		//backwardsDir = backwardsDir.normalized;

		rb.linearVelocity = Vector3.zero;

		rb.AddForce(GetBackwardsDirectionOfCollisionPoint(impactPoint) * lanceBounceForce * BOUNCE_MULTIPLIER, ForceMode.Impulse);
	}

	private Vector3 GetBackwardsDirectionOfCollisionPoint(Vector3 impactPoint)
	{
		Vector3 backwardsDir = transform.position - impactPoint;
		backwardsDir = backwardsDir.normalized;

		return backwardsDir;
	}

	private void UpdateUI()
	{
		//uiManager.UpdatePlayerElementUI(playerData.GetPlayerIndex(), playerData.GetCurrentLives());
	}

	private void PlayerDeath()
	{
		if (bounceForce >= maxDamageAllowed)
		{
			Debug.Log(gameObject.name + " died");

			arenaCamera.RemovePlayer(transform);
			gameObject.SetActive(false);
			isAlive = false;
			//roundManager.CheckIfLastPlayerAlive();
			Instantiate(deathVFX, transform.position, Quaternion.identity);
		}
	}

	public void TakeDamage(float damageToTake)
	{
		bounceForce += damageToTake;

		PlayerDeath();

		UpdateUI();
	}

	public void MoveToSpawn()
	{
		rb.linearVelocity = Vector3.zero;
		transform.rotation = Quaternion.identity;
		rb.position = playerData.GetSpawnPos();
	}

	public void Harpooned(Color casterColor, PlayerHarpoon newEnemyHarpoon)
	{
		if (playerHarpoon.GetHasAttachedPlayer())
		{
			//Was harpooned whilst carrying another player, must release player
			playerHarpoon.ForceReleaseTarget();
		}

		rb.linearVelocity = Vector3.zero;
		rb.angularVelocity = Vector3.zero;

		isHarpooned = true;
		canBeHarpooned = false;

		capsuleCollider.enabled = false;
		playerLanceHitbox.enabled = false;

		dustRenderer.material.color = casterColor;

		enemyHarpoon = newEnemyHarpoon;

		worldUI.EnableBreakoutText();
	}

	public void GotShotFromHarpoon(Vector3 fireDirection, float fireForce, float timeToReset)
	{
		//bounceForce += playerData.GetLanceCollisionDamage();
		//apply force in direction of shot for X seconds
		rb.isKinematic = false;
		//rb.AddForce(fireDirection * fireForce * BOUNCE_MULTIPLIER, ForceMode.Impulse);
		rb.linearVelocity = fireDirection.normalized * maxSpeed;

		LeftHarpoon(timeToReset);
	}

	public void BrokeOutFromHarpoon()
	{
		//leave harpoon and have a grace period
		LeftHarpoon(0);
	}

	private void LeftHarpoon(float timeToReset)
	{
		rb.isKinematic = false;

		capsuleCollider.enabled = true;
		playerLanceHitbox.enabled = true;
		enemyHarpoon = null;
		currentInputs = 0;

		transform.parent = null;
		transform.localScale = Vector3.one;

		worldUI.DisableBreakoutText();

		Invoke(nameof(ResetHarpoonedState), timeToReset);
	}

	private void ResetHarpoonedState()
	{
		canBeHarpooned = true;
		isHarpooned = false;
		dustRenderer.material.color = playerData.GetPlayerPrimaryColor();
	}

	private void HarpoonBreakSpam()
	{
		if (currentInputs >= inputsNeededToBreakoutOfHarpoon)
		{
			enemyHarpoon.ForceReleaseTarget();
		}

		currentInputs++;
	}

	public bool GetHarpooned()
	{
		return isHarpooned;
	}

	public bool GetCanGetHarpooned()
	{
		return canBeHarpooned;
	}
	public void NewRound()
	{
		gameObject.SetActive(true);
		arenaCamera.AddActivePlayer(transform);
		isAlive = true;

		rb.linearVelocity = Vector3.zero;
		rb.angularVelocity = Vector3.zero;

		rb.position = playerData.GetSpawnPos();

		bounceForce = 0;

		UpdateUI();
	}
}