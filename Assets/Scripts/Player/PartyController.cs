using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PartyController : MonoBehaviour
{
	[Header("Movement")]
	[SerializeField]
	private float moveSpeed = 5f;
	[SerializeField]
	private float maxSpeed = 10f;
	[SerializeField]
	private bool isHarpooned;

	[Header("Rotation")]
	[SerializeField]
	private float rotateSpeed = 25f;

	[Header("Break")]
	[SerializeField]
	private bool isBreaking;
	[SerializeField]
	private float BreakSpeed;
	[SerializeField]
	private float breakRotationMultiplier;

	[Header("Run In")]
	[SerializeField]
	private GameObject runInObject;
	private GameObject currentRunInObject;

	[Header("Hooked")]
	[SerializeField]
	private float autoBreakOutTime;
	[SerializeField]
	private float autoBreakForce;

	[Header("Gravity")]
	[SerializeField]
	private float downwardForce;
	[SerializeField]
	private float groundCheckLength;
	[SerializeField]
	private LayerMask whatIsGround;

	[Header("Animation")]
	[SerializeField]
	private Animator characterAnimator;

	[Header("Particles")]
	[SerializeField]
	private List<GameObject> particleList = new List<GameObject>();

	private Rigidbody rb;
	private PlayerData playerData;
	private PlayerCollisionManager collisionManager;
	private PartyHarpoon harpoon;
	private PartyHarpoon enemyHarpoon;
	private ParticleSystem dust;
	private ParticleSystemRenderer dustRenderer;
	private ArenaCamera arenaCamera;

	private Vector2 moveInput;

	private void Awake()
	{
		rb = GetComponent<Rigidbody>();
		playerData = GetComponent<PlayerData>();
		collisionManager = GetComponent<PlayerCollisionManager>();
		harpoon = GetComponentInChildren<PartyHarpoon>();
		dust = GetComponentInChildren<ParticleSystem>();
		dustRenderer = dust.GetComponent<ParticleSystemRenderer>();
		characterAnimator = GetComponentInChildren<Animator>();
		arenaCamera = ArenaCamera.Instance;

		foreach (var particle in particleList)
		{
			particle.SetActive(false);
		}
	}

	private void Start()
	{
		dustRenderer.material.color = playerData.GetPlayerPrimaryColor();
	}

	private void Update()
	{
		if (isHarpooned || playerData.GetPlayerIsDead())
		{
			return;
		}
	}

	private void FixedUpdate()
	{
		if (isHarpooned || playerData.GetPlayerIsDead())
		{
			return;
		}

		if (isBreaking)
		{
			Break();
		}

		if (!IsGrounded())
		{
			rb.linearVelocity += Vector3.down * downwardForce * Time.fixedDeltaTime;
		}

		RotatePlayer();

		SpeedLimiter();

		if (!isHarpooned)
		{
			if (arenaCamera.CalculateIfPlayerOutOfBounds(rb.position))
			{
				Debug.Log("Player left bounds and thus was respawned at the center");
				playerData.ResetRigidBody();
			}
		}
	}

	#region Input
	public void Move(InputAction.CallbackContext context)
	{
		moveInput = context.ReadValue<Vector2>();
	}

	public void Accelerate(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			if (isHarpooned || playerData.GetPlayerIsDead())
			{
				return;
			}

			PlayerGallop();
		}
	}

	public void Break(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			isBreaking = true;
		}

		if (context.canceled)
		{
			isBreaking = false;
		}
	}

	#endregion Input

	private void PlayerGallop()
	{
		if (!enabled)
		{
			return;
		}

		rb.AddForce(transform.forward * moveSpeed, ForceMode.Impulse);
		characterAnimator.Play("Move");
	}

	private void RotatePlayer()
	{
		if (!enabled)
		{
			return;
		}

		if (moveInput.x > 0)
		{
			moveInput.x = 1;
		}
		else if (moveInput.x < 0)
		{
			moveInput.x = -1;
		}
		else if (moveInput.x == 0)
		{
			moveInput.x = 0;
		}

		if (isBreaking)
		{
			transform.Rotate(0, moveInput.x * rotateSpeed * breakRotationMultiplier * Time.fixedDeltaTime, 0);
		}
		else
		{
			//transform.Rotate(0, moveInput.x * rotateSpeed * Time.deltaTime, 0);
			transform.Rotate(Vector3.up, moveInput.x * rotateSpeed * Time.fixedDeltaTime);
		}
	}

	private void Break()
	{
		Vector3 desiredVel = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
		desiredVel = Vector3.MoveTowards(desiredVel, Vector3.zero, BreakSpeed * Time.fixedDeltaTime);
		rb.linearVelocity = new Vector3(desiredVel.x, rb.linearVelocity.y, desiredVel.z);
	}

	private void SpeedLimiter()
	{
		if (rb.linearVelocity.magnitude > maxSpeed)
		{
			Vector3 limitedVelocity = rb.linearVelocity.normalized * maxSpeed;
			rb.linearVelocity = limitedVelocity;
		}
	}

	private void FlyingLimiter()
	{
		if (Vector3.Distance(transform.position, playerData.GetSpawnPos()) > 100f)
		{
			collisionManager.KillPlayer();
		}
	}

	private bool IsGrounded()
	{
		Debug.DrawRay(transform.position + (Vector3.up), Vector3.down * groundCheckLength);

		if (Physics.Raycast(transform.position + (Vector3.up), Vector3.down, groundCheckLength, whatIsGround))
		{
			return true;
		}
		else
		{
			return false;
		}
	}

	public void Harpooned(PartyHarpoon newEnemyHarpoon)
	{
		isHarpooned = true;

		if (harpoon.GetHasHarpoonedPlayer())
		{
			harpoon.ForcedReleasePlayer();
		}

		harpoon.AttachHarpoon();
		harpoon.PauseCollisions();

		//harpoon.HarpoonReturn();

		enemyHarpoon = newEnemyHarpoon;

		dust.gameObject.SetActive(false);

		rb.isKinematic = true;
		rb.useGravity = false;

		currentRunInObject = Instantiate(runInObject, transform.position, Quaternion.identity);
		currentRunInObject.GetComponent<RunInCollision>().SetValues(playerData, collisionManager, transform);

		CancelInvoke();

		Invoke(nameof(AutoReleaseFromHook), autoBreakOutTime);

		characterAnimator.Play("Damage");
	}

	public void AutoReleaseFromHook()
	{
		if (enemyHarpoon != null)
		{
			Vector3 dir = enemyHarpoon.transform.position - transform.position;
			enemyHarpoon.GetPlayerCollisionManager().BounceInDirectionWithForce(dir, autoBreakForce);

			enemyHarpoon.ForcedReleasePlayer();
		}
	}

	public void ReleaseFromHarpoon()
	{
		isHarpooned = false;

		enemyHarpoon = null;

		dust.gameObject.SetActive(true);

		rb.isKinematic = false;
		rb.useGravity = true;

		harpoon.ResumeCollisions();

		if (currentRunInObject != null)
		{
			Destroy(currentRunInObject);
			currentRunInObject = null;
		}

		characterAnimator.Play("Falling-Thrown");
	}

	public void EnableParticles()
	{
		foreach (var particle in particleList)
		{
			particle.SetActive(true);
		}
	}

	public void DisableParticles()
	{
		foreach (var particle in particleList)
		{
			particle.SetActive(false);
		}
	}

	public bool GetIsHarpooned()
	{
		return isHarpooned;
	}

	public float GetMaxSpeed()
	{
		return maxSpeed;
	}

	public PartyHarpoon GetEnemyHarpoon()
	{
		return enemyHarpoon;
	}
}