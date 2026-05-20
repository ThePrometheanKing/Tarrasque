using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCollisionManager : MonoBehaviour
{
	[Header("Parry")]
	[SerializeField]
	private float parryRadius;
	[SerializeField]
	private float parryDuration;
	[SerializeField]
	private float parryCooldown;
	[SerializeField]
	private float minParryDistance;
	[SerializeField]
	private SphereCollider parryCollider;
	[SerializeField]
	private GameObject parryVisual;
	private bool canParry;

	public bool wasJustBouncedBackFromShield;

	private Vector3 rigidVelocity;

	private Rigidbody rb;
	private PartyController partyController;
	private PlayerData playerData;
	private PlayerData enemyPlayerData;

	private void Awake()
	{
		rb = GetComponent<Rigidbody>();
		partyController = GetComponent<PartyController>();
		playerData = GetComponent<PlayerData>();
	}

	private void Start()
	{
		parryCollider.radius = parryRadius;
		parryVisual.transform.localScale = Vector3.one * (parryRadius * 2);
		ResetParry();
		DeactivateParry();
	}

	private void Update()
	{
		rigidVelocity = rb.linearVelocity;
	}

	public void Parry(InputAction.CallbackContext context)
	{
		if (!enabled || playerData.GetPlayerIsDead())
		{
			return;
		}

		if (context.performed)
		{
			if (canParry)
			{
				ActivateParry();
			}
		}
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (partyController.GetIsHarpooned())
		{
			return;
		}

		if (collision.collider.CompareTag("Obstacle"))
		{
			if (collision.collider.TryGetComponent<ObstacleHazard>(out ObstacleHazard obstacleHazard))
			{
				if (obstacleHazard.GetIsDeadly())
				{
					if (wasJustBouncedBackFromShield)
					{
						return;
					}
					KillPlayer();
				}
				else
				{
					//Apply negative effect
					if (obstacleHazard.GetBounceDirection() == Vector3.zero)
					{
						BounceViaReflect(collision.contacts[0].normal);
					}
					else
					{
						obstacleHazard.DisableCollider();
						BounceInDirectionWithForce(obstacleHazard.GetBounceDirection(), obstacleHazard.GetBounceForce());
					}
				}
			}
			else
			{
				//Regular obstacle, bounce player like normal
				BounceViaReflect(collision.contacts[0].normal);
			}
		}

		if (collision.collider.CompareTag("Player"))
		{
			enemyPlayerData = collision.collider.GetComponentInParent<PlayerData>();

			Invoke(nameof(ResetEnemyPlayerData), 2f);
		}
	}

	public void KillPlayer()
	{
		//Kill player
		if (partyController.GetIsHarpooned())
		{
			partyController.GetEnemyHarpoon().BounceBackOnRunIn();
			partyController.GetEnemyHarpoon().ForcedReleasePlayer();
		}

		if (enemyPlayerData != null)
		{
			enemyPlayerData.IncreaseRoundKills();
		}

		playerData.ReduceLives(1);
	}

	public void BounceViaReflect(Vector3 reflectNormal)
	{
		//Bounce player by reflecting around the normal of the face hit
		//Re add Y bounce when needed

		Vector3 reflectedDir = Vector3.Reflect(rigidVelocity, reflectNormal);
		reflectedDir = new Vector3(reflectedDir.x, 0, reflectedDir.z);

		rb.linearVelocity = reflectedDir.normalized * rigidVelocity.magnitude;
	}

	public void BounceInDirection(Vector3 direction)
	{
		//Bounce player in a specific direction
		rb.linearVelocity = direction.normalized * rigidVelocity.magnitude;
	}

	public void BounceInDirectionWithForce(Vector3 direction, float force)
	{
		//Bounce player in a specific direction with a specific force
		rb.linearVelocity = direction.normalized * force;
	}

	public void BounceInDirectionAtMaxSpeed(Vector3 direction)
	{
		rb.linearVelocity = direction.normalized * partyController.GetMaxSpeed();
	}

	public void WasHookedByOtherPlayer(PlayerData shotByPlayerData)
	{
		enemyPlayerData = shotByPlayerData;
	}

	public void WasShotByOtherPlayer(float killAttributionTime)
	{
		Invoke(nameof(ResetEnemyPlayerData), killAttributionTime);
	}

	private void ResetEnemyPlayerData()
	{
		enemyPlayerData = null;
	}

	public void ActivateParry()
	{
		if (playerData.GetPartyHarpoon().GetHasHarpoonedPlayer())
		{
			return;
		}

		parryCollider.enabled = true;
		parryVisual.SetActive(true);
		canParry = false;

		Invoke(nameof(DeactivateParry), parryDuration);
		Invoke(nameof(ResetParry), parryCooldown);
	}

	private void DeactivateParry()
	{
		parryCollider.enabled = false;
		parryVisual.SetActive(false);
	}

	private void ResetParry()
	{
		canParry = true;
	}

	public float GetMinParryDistance()
	{
		return minParryDistance;
	}

	public PartyController GetPartyController()
	{
		return partyController;
	}

	public void WasBouncedFromShield()
	{
		wasJustBouncedBackFromShield = true;

		Invoke(nameof(ResetBounceBackFromShield), 1f);
	}

	public void ResetBounceBackFromShield()
	{
		wasJustBouncedBackFromShield = false;
	}
}