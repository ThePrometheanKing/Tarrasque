using UnityEngine;

public class PlayerCollisionAudioEvent : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private PlayerAudioManager audioManager;
	[SerializeField] private PlayerData playerData;

	[Header("Default Collision")]
	[SerializeField] private string obstacleTag = "Obstacle";
	[SerializeField] private float playerDefaultCollisionSoundCooldown = 0.25f;

	private bool wasDead;
	private float nextPlayerDefaultCollisionSoundTime;

	private void Awake()
	{
		if (audioManager == null)
		{
			audioManager = GetComponent<PlayerAudioManager>();
		}

		if (audioManager == null)
		{
			audioManager = GetComponentInParent<PlayerAudioManager>();
		}

		if (playerData == null)
		{
			playerData = GetComponent<PlayerData>();
		}

		if (playerData == null)
		{
			playerData = GetComponentInParent<PlayerData>();
		}
	}

	private void OnEnable()
	{
		wasDead = playerData != null && playerData.GetPlayerIsDead();
		nextPlayerDefaultCollisionSoundTime = 0f;
	}

	private void Update()
	{
		UpdateDeathAudio();
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.collider == null)
		{
			return;
		}

		if (!collision.collider.CompareTag(obstacleTag))
		{
			return;
		}

		if (playerData != null && playerData.GetPlayerIsDead())
		{
			return;
		}

		TryPlayPlayerDefaultCollisionAudio();
	}

	private void UpdateDeathAudio()
	{
		if (playerData == null)
		{
			return;
		}

		bool isDeadNow = playerData.GetPlayerIsDead();

		if (!wasDead && isDeadNow)
		{
			PlayDeathAudio();
		}

		wasDead = isDeadNow;
	}

	private void PlayDeathAudio()
	{
		if (audioManager != null)
		{
			audioManager.PlayDeath();
		}

		if (CroudAudioManager.Instance != null)
		{
			CroudAudioManager.Instance.PlayPlayerKilledCrowd();
		}
	}

	private void TryPlayPlayerDefaultCollisionAudio()
	{
		if (Time.time < nextPlayerDefaultCollisionSoundTime)
		{
			return;
		}

		nextPlayerDefaultCollisionSoundTime = Time.time + playerDefaultCollisionSoundCooldown;

		if (audioManager != null)
		{
			audioManager.PlayPlayerDefaultCollision();
		}
	}
}