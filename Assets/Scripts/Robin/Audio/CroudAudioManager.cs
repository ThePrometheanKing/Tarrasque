using UnityEngine;

public class CroudAudioManager : MonoBehaviour
{
	public static CroudAudioManager Instance { get; private set; }

	[Header("Looping Crowd")]
	[SerializeField] private AudioSource loopingCrowdSource;
	[SerializeField] private AudioClip loopingCrowdClip;
	[SerializeField, Range(0f, 1f)] private float loopingCrowdVolume = 1f;

	[Header("Crowd Death One Shot")]
	[SerializeField] private AudioSource oneShotCrowdSource;
	[SerializeField] private AudioClip playerKilledCrowdClip;
	[SerializeField, Range(0f, 1f)] private float playerKilledVolume = 1f;

	[Header("Sync With Game Music")]
	[SerializeField] private bool syncWithGameMusic = true;
	[SerializeField] private float checkRate = 0.15f;

	private float checkTimer;

	private void Awake()
	{
		//if (Instance != null && Instance != this)
		//{
		//    Destroy(gameObject);
		//    return;
		//}

		Instance = this;
	}

	private void Start()
	{
		StopLoopingCrowd();
	}

	private void Update()
	{
		if (!syncWithGameMusic)
		{
			return;
		}

		checkTimer -= Time.unscaledDeltaTime;

		if (checkTimer > 0f)
		{
			return;
		}

		checkTimer = checkRate;
		SyncCrowdWithGameMusic();
	}

	private void SyncCrowdWithGameMusic()
	{
		if (ShouldCrowdPlay())
		{
			PlayLoopingCrowd();
		}
		else
		{
			StopLoopingCrowd();
		}
	}

	private bool ShouldCrowdPlay()
	{
		if (SoundManager.Instance == null)
		{
			return false;
		}

		if (SoundManager.Instance.musicSource == null)
		{
			return false;
		}

		if (SoundManager.Instance.gameMusic == null)
		{
			return false;
		}

		return SoundManager.Instance.musicSource.clip == SoundManager.Instance.gameMusic
			&& SoundManager.Instance.musicSource.isPlaying;
	}

	public void PlayLoopingCrowd()
	{
		if (loopingCrowdSource == null || loopingCrowdClip == null)
		{
			return;
		}

		loopingCrowdSource.clip = loopingCrowdClip;
		loopingCrowdSource.volume = loopingCrowdVolume;
		loopingCrowdSource.loop = true;

		if (!loopingCrowdSource.isPlaying)
		{
			loopingCrowdSource.Play();
		}
	}

	public void StopLoopingCrowd()
	{
		if (loopingCrowdSource == null)
		{
			return;
		}

		loopingCrowdSource.Stop();
	}

	public void PlayPlayerKilledCrowd()
	{
		if (oneShotCrowdSource == null || playerKilledCrowdClip == null)
		{
			return;
		}

		if (!ShouldCrowdPlay())
		{
			return;
		}

		oneShotCrowdSource.PlayOneShot(playerKilledCrowdClip, playerKilledVolume);
	}
}