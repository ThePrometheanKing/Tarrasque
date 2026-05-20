using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

[RequireComponent(typeof(AudioSource))]
public class PlayerAudioManager : MonoBehaviour
{
	[Header("Audio Sources")]
	[SerializeField] private AudioSource oneShotSource;
	[SerializeField] private AudioSource loopSource;

	[Header("Round End Safety")]
	[Tooltip("Exact scene object name of the End Of Round Panel. This is prefab-safe because the player finds it at runtime.")]
	[SerializeField] private string endOfRoundPanelObjectName = "EndOfRoundPanel";

	[SerializeField] private bool stopLoopWhenEndOfRoundPanelIsActive = true;

	[Header("Harpoon Runtime State")]
	[SerializeField, Tooltip("Debug only. True after shoot, false as soon as the harpoon hits, returns, or re-attaches.")]
	private bool harponIsOutAndCanCollide = false;

	[Header("Harpoon Shoot One Shot Clips")]
	[SerializeField] private List<AudioClip> harpoonShootClips = new List<AudioClip>();

	[Header("Harpoon Shoot Loop Clips")]
	[SerializeField] private List<AudioClip> harpoonShootLoopClips = new List<AudioClip>();

	[Header("Harpoon Returned Clips")]
	[SerializeField] private List<AudioClip> harpoonReturnedClips = new List<AudioClip>();

	[Header("Hook Clips")]
	[SerializeField] private List<AudioClip> hookClips = new List<AudioClip>();

	[Header("Hook Throw Clips")]
	[SerializeField] private List<AudioClip> hookThrowClips = new List<AudioClip>();

	[Header("Harpon Out Default Collision Clips")]
	[FormerlySerializedAs("defaultCollisionClips")]
	[SerializeField] private List<AudioClip> harponOutDefaultCollisionClips = new List<AudioClip>();

	[Header("Player Default Collision Clips")]
	[SerializeField] private List<AudioClip> playerDefaultCollisionClips = new List<AudioClip>();

	[Header("Parry Success Clips")]
	[SerializeField] private List<AudioClip> parrySuccessClips = new List<AudioClip>();

	[Header("Spear To Spear Clips")]
	[SerializeField] private List<AudioClip> spearToSpearClips = new List<AudioClip>();

	[Header("Death Clips")]
	[SerializeField] private List<AudioClip> deathClips = new List<AudioClip>();

	[Header("Volume")]
	[SerializeField, Range(0f, 1f)] private float harpoonShootVolume = 1f;
	[SerializeField, Range(0f, 1f)] private float harpoonShootLoopVolume = 1f;
	[SerializeField, Range(0f, 1f)] private float harpoonReturnedVolume = 1f;
	[SerializeField, Range(0f, 1f)] private float hookVolume = 1f;
	[SerializeField, Range(0f, 1f)] private float hookThrowVolume = 1f;

	[FormerlySerializedAs("defaultCollisionVolume")]
	[SerializeField, Range(0f, 1f)] private float harponOutDefaultCollisionVolume = 1f;

	[SerializeField, Range(0f, 1f)] private float playerDefaultCollisionVolume = 1f;
	[SerializeField, Range(0f, 1f)] private float parrySuccessVolume = 1f;
	[SerializeField, Range(0f, 1f)] private float spearToSpearVolume = 1f;
	[SerializeField, Range(0f, 1f)] private float deathVolume = 1f;

	[Header("Pitch Random Range")]
	[SerializeField] private Vector2 harpoonShootPitchRange = new Vector2(0.95f, 1.05f);
	[SerializeField] private Vector2 harpoonShootLoopPitchRange = new Vector2(0.95f, 1.05f);
	[SerializeField] private Vector2 harpoonReturnedPitchRange = new Vector2(0.95f, 1.05f);
	[SerializeField] private Vector2 hookPitchRange = new Vector2(0.95f, 1.05f);
	[SerializeField] private Vector2 hookThrowPitchRange = new Vector2(0.95f, 1.05f);

	[FormerlySerializedAs("defaultCollisionPitchRange")]
	[SerializeField] private Vector2 harponOutDefaultCollisionPitchRange = new Vector2(0.95f, 1.05f);

	[SerializeField] private Vector2 playerDefaultCollisionPitchRange = new Vector2(0.95f, 1.05f);
	[SerializeField] private Vector2 parrySuccessPitchRange = new Vector2(0.95f, 1.05f);
	[SerializeField] private Vector2 spearToSpearPitchRange = new Vector2(0.95f, 1.05f);
	[SerializeField] private Vector2 deathPitchRange = new Vector2(0.95f, 1.05f);

	[Header("Harpoon Shoot Loop Timing")]
	[SerializeField] private bool startLoopAfterShootClip = true;

	[Tooltip("Used only if there is no one-shot clip, or if Start Loop After Shoot Clip is disabled.")]
	[SerializeField] private float fallbackLoopDelay = 0.08f;

	private float oneShotDefaultPitch = 1f;
	private float loopDefaultPitch = 1f;
	private float loopDefaultVolume = 1f;

	private bool harpoonShootActive;
	private float loopStartTime;
	private AudioClip selectedLoopClip;
	private float selectedLoopPitch = 1f;
	private bool roundEndLoopStopped;

	private void Awake()
	{
		if (oneShotSource == null)
		{
			oneShotSource = GetComponent<AudioSource>();
		}

		if (loopSource == null)
		{
			loopSource = gameObject.AddComponent<AudioSource>();
		}

		SetupSource(oneShotSource, false);
		SetupSource(loopSource, true);

		if (oneShotSource != null)
		{
			oneShotDefaultPitch = oneShotSource.pitch;
		}

		if (loopSource != null)
		{
			loopDefaultPitch = loopSource.pitch;
			loopDefaultVolume = loopSource.volume;
		}
	}

	private void Update()
	{
		if (stopLoopWhenEndOfRoundPanelIsActive && IsEndOfRoundPanelActive())
		{
			if (!roundEndLoopStopped)
			{
				ForceStopLoopOnly();
				roundEndLoopStopped = true;
			}

			return;
		}

		roundEndLoopStopped = false;

		UpdateHarpoonLoop();
	}

	public void PlayHarpoonShoot()
	{
		if (oneShotSource == null)
		{
			return;
		}

		MarkHarponOut();

		harpoonShootActive = true;
		selectedLoopClip = null;
		selectedLoopPitch = 1f;

		if (TryGetRandomClip(harpoonShootLoopClips, out AudioClip loopClip))
		{
			selectedLoopClip = loopClip;
			selectedLoopPitch = GetRandomPitch(harpoonShootLoopPitchRange);
		}

		if (TryGetRandomClip(harpoonShootClips, out AudioClip shootClip))
		{
			PlayOneShot(oneShotSource, shootClip, harpoonShootVolume, harpoonShootPitchRange);
			loopStartTime = Time.time + (startLoopAfterShootClip ? shootClip.length : fallbackLoopDelay);
			return;
		}

		loopStartTime = Time.time + fallbackLoopDelay;
	}

	public void StopHarpoonShoot()
	{
		ForceStopLoopOnly();
	}

	public void PlayHarpoonReturned()
	{
		MarkHarponNotOut();

		ForceStopLoopOnly();
		PlayOneShotFromList(harpoonReturnedClips, harpoonReturnedVolume, harpoonReturnedPitchRange);
	}

	public void PlayHook()
	{
		MarkHarponNotOut();

		ForceStopLoopOnly();
		PlayOneShotFromList(hookClips, hookVolume, hookPitchRange);
	}

	public void PlayHookThrow()
	{
		MarkHarponNotOut();

		ForceStopLoopOnly();
		PlayOneShotFromList(hookThrowClips, hookThrowVolume, hookThrowPitchRange);
	}

	public void PlayHarponOutDefaultCollision()
	{
		if (!harponIsOutAndCanCollide)
		{
			return;
		}

		MarkHarponNotOut();

		ForceStopLoopOnly();
		PlayOneShotFromList(harponOutDefaultCollisionClips, harponOutDefaultCollisionVolume, harponOutDefaultCollisionPitchRange);
	}

	// Kept so older scripts, UnityEvents, or Animation Events using the old name do not break.
	public void PlayDefaultCollision()
	{
		PlayHarponOutDefaultCollision();
	}

	public void PlayPlayerDefaultCollision()
	{
		PlayOneShotFromList(playerDefaultCollisionClips, playerDefaultCollisionVolume, playerDefaultCollisionPitchRange);
	}

	public void PlayParrySuccess()
	{
		MarkHarponNotOut();

		ForceStopLoopOnly();
		PlayOneShotFromList(parrySuccessClips, parrySuccessVolume, parrySuccessPitchRange);
	}

	public void PlaySpearToSpear()
	{
		MarkHarponNotOut();

		ForceStopLoopOnly();
		PlayOneShotFromList(spearToSpearClips, spearToSpearVolume, spearToSpearPitchRange);
	}

	public void PlayDeath()
	{
		ForceStopLoopOnly();
		PlayOneShotFromList(deathClips, deathVolume, deathPitchRange);
	}

	public void MarkHarponOut()
	{
		harponIsOutAndCanCollide = true;
	}

	public void MarkHarponNotOut()
	{
		harponIsOutAndCanCollide = false;
	}

	public bool CanPlayHarponOutDefaultCollision()
	{
		return harponIsOutAndCanCollide;
	}

	private void UpdateHarpoonLoop()
	{
		if (!harpoonShootActive || loopSource == null || selectedLoopClip == null)
		{
			return;
		}

		if (Time.time < loopStartTime)
		{
			return;
		}

		if (loopSource.clip == selectedLoopClip && loopSource.isPlaying)
		{
			return;
		}

		loopSource.Stop();
		loopSource.clip = selectedLoopClip;
		loopSource.loop = true;
		loopSource.volume = harpoonShootLoopVolume;
		loopSource.pitch = selectedLoopPitch;
		loopSource.Play();
	}

	private void ForceStopLoopOnly()
	{
		harpoonShootActive = false;
		selectedLoopClip = null;
		selectedLoopPitch = 1f;

		if (loopSource == null)
		{
			return;
		}

		loopSource.Stop();
		loopSource.clip = null;
		loopSource.loop = true;
		loopSource.volume = loopDefaultVolume;
		loopSource.pitch = loopDefaultPitch;
	}

	private void PlayOneShotFromList(List<AudioClip> clips, float volume, Vector2 pitchRange)
	{
		if (oneShotSource == null)
		{
			return;
		}

		if (!TryGetRandomClip(clips, out AudioClip clip))
		{
			return;
		}

		PlayOneShot(oneShotSource, clip, volume, pitchRange);
	}

	private void PlayOneShot(AudioSource source, AudioClip clip, float volume, Vector2 pitchRange)
	{
		if (source == null || clip == null)
		{
			return;
		}

		float previousPitch = source.pitch;

		source.pitch = GetRandomPitch(pitchRange);
		source.PlayOneShot(clip, volume);
		source.pitch = previousPitch;
	}

	private void SetupSource(AudioSource source, bool loop)
	{
		if (source == null)
		{
			return;
		}

		source.playOnAwake = false;
		source.loop = loop;
	}

	private bool TryGetRandomClip(List<AudioClip> clips, out AudioClip clip)
	{
		clip = null;

		if (clips == null || clips.Count == 0)
		{
			return false;
		}

		clip = clips[Random.Range(0, clips.Count)];

		return clip != null;
	}

	private float GetRandomPitch(Vector2 pitchRange)
	{
		float min = Mathf.Min(pitchRange.x, pitchRange.y);
		float max = Mathf.Max(pitchRange.x, pitchRange.y);

		return Random.Range(min, max);
	}

	private bool IsEndOfRoundPanelActive()
	{
		if (string.IsNullOrWhiteSpace(endOfRoundPanelObjectName))
		{
			return false;
		}

		GameObject panel = GameObject.Find(endOfRoundPanelObjectName);

		return panel != null && panel.activeInHierarchy;
	}
}