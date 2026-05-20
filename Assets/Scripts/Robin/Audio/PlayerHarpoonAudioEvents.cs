using UnityEngine;

public class PlayerHarpoonAudioEvents : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private PlayerAudioManager audioManager;
	[SerializeField] private Transform harpoonTip;

	[Header("Parry")]
	[SerializeField] private PlayerCollisionManager playerCollisionManager;

	[Header("Default Collision Detection")]
	[SerializeField] private LayerMask groundLayer;
	[SerializeField] private string obstacleTag = "Obstacle";

	[Header("Collision Audio Cooldowns")]
	[SerializeField] private float hookSoundCooldown = 0.15f;
	[SerializeField] private float spearToSpearSoundCooldown = 0.25f;
	[SerializeField] private float defaultCollisionSoundCooldown = 0.25f;
	[SerializeField] private float parrySoundCooldown = 0.25f;

	private PartyHarpoon partyHarpoon;
	private Transform attachedParent;

	private bool wasAttached;
	private bool wasHoldingHookedPlayer;

	private float nextHookSoundTime;
	private float nextSpearToSpearSoundTime;
	private float nextDefaultCollisionSoundTime;
	private float nextParrySoundTime;

	private void Awake()
	{
		if (audioManager == null)
		{
			audioManager = GetComponentInParent<PlayerAudioManager>();
		}

		if (playerCollisionManager == null)
		{
			playerCollisionManager = GetComponentInParent<PlayerCollisionManager>();
		}

		partyHarpoon = GetComponent<PartyHarpoon>();

		attachedParent = transform.parent;
		wasAttached = IsAttachedToOrigin();
		wasHoldingHookedPlayer = IsHoldingHookedPlayer();

		if (audioManager != null && wasAttached)
		{
			audioManager.MarkHarponNotOut();
		}
	}

	private void Update()
	{
		bool isAttachedNow = IsAttachedToOrigin();
		bool isHoldingHookedPlayerNow = IsHoldingHookedPlayer();

		if (wasAttached && !isAttachedNow)
		{
			if (audioManager != null)
			{
				audioManager.PlayHarpoonShoot();
			}
		}
		else if (!wasAttached && isAttachedNow)
		{
			if (audioManager != null)
			{
				audioManager.PlayHarpoonReturned();
			}
		}

		if (wasHoldingHookedPlayer && !isHoldingHookedPlayerNow && isAttachedNow)
		{
			if (audioManager != null)
			{
				audioManager.PlayHookThrow();
			}
		}

		wasAttached = isAttachedNow;
		wasHoldingHookedPlayer = isHoldingHookedPlayerNow;
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (audioManager == null || collision.collider == null)
		{
			return;
		}

		if (collision.collider.CompareTag("Player"))
		{
			TryPlayHook();
			return;
		}

		if (collision.collider.CompareTag("Harpoon"))
		{
			TryPlaySpearToSpear();
			return;
		}

		if (collision.collider.CompareTag(obstacleTag) || IsInLayerMask(collision.collider.gameObject.layer, groundLayer))
		{
			TryPlayDefaultCollision();
		}
	}

	private void OnTriggerEnter(Collider other)
	{
		if (audioManager == null || other == null)
		{
			return;
		}

		if (!other.CompareTag("Parry"))
		{
			return;
		}

		if (partyHarpoon == null || partyHarpoon.GetHasHarpoonedPlayer())
		{
			return;
		}

		if (harpoonTip == null || playerCollisionManager == null)
		{
			TryPlayParrySuccess();
			return;
		}

		float dist = Vector3.Distance(harpoonTip.position, other.transform.root.position);

		if (dist > playerCollisionManager.GetMinParryDistance())
		{
			TryPlayParrySuccess();
		}
	}

	private void TryPlayHook()
	{
		if (Time.time < nextHookSoundTime)
		{
			return;
		}

		nextHookSoundTime = Time.time + hookSoundCooldown;
		audioManager.PlayHook();
	}

	private void TryPlaySpearToSpear()
	{
		if (Time.time < nextSpearToSpearSoundTime)
		{
			return;
		}

		nextSpearToSpearSoundTime = Time.time + spearToSpearSoundCooldown;
		audioManager.PlaySpearToSpear();
	}

	private void TryPlayDefaultCollision()
	{
		if (Time.time < nextDefaultCollisionSoundTime)
		{
			return;
		}

		if (!audioManager.CanPlayHarponOutDefaultCollision())
		{
			return;
		}

		nextDefaultCollisionSoundTime = Time.time + defaultCollisionSoundCooldown;
		audioManager.PlayHarponOutDefaultCollision();
	}

	private void TryPlayParrySuccess()
	{
		if (Time.time < nextParrySoundTime)
		{
			return;
		}

		nextParrySoundTime = Time.time + parrySoundCooldown;
		audioManager.PlayParrySuccess();
	}

	private bool IsAttachedToOrigin()
	{
		return attachedParent != null && transform.parent == attachedParent;
	}

	private bool IsHoldingHookedPlayer()
	{
		return partyHarpoon != null && partyHarpoon.GetHasHarpoonedPlayer();
	}

	private bool IsInLayerMask(int layer, LayerMask layerMask)
	{
		return (layerMask.value & (1 << layer)) != 0;
	}
}