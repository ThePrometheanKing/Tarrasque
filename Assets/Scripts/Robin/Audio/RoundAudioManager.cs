using System.Reflection;
using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public class RoundAudioManager : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private RoundManager roundManager;
	[SerializeField] private AudioSource oneShotAudioSource;

	[Header("Horn SFX")]
	[SerializeField] private AudioClip hornClip;
	[SerializeField, Range(0f, 1f)] private float hornVolume = 1f;
	[SerializeField] private bool duckMusicOnRoundStartHorn = true;

	[Header("Crowd Final Countdown SFX")]
	[SerializeField] private AudioClip crowdFinalCountdownClip;
	[SerializeField, Range(0f, 1f)] private float crowdFinalCountdownVolume = 1f;

	[Header("Final End Round SFX")]
	[SerializeField] private AudioClip finalEndRoundClip;
	[SerializeField, Range(0f, 1f)] private float finalEndRoundVolume = 1f;
	[SerializeField] private bool duckMusicOnFinalEndRound = true;

	[Header("Round Start Cue")]
	[SerializeField] private string roundStartCountdownCueText = "GO!";

	private FieldInfo roundTimerField;
	private FieldInfo hornTimeSFXField;
	private FieldInfo countdownTextField;

	private bool hasPlayedRoundStartHorn;
	private bool hasPlayedFinalEndRoundSFX;
	private bool wasRoundTimerRunning;

	private int lastCrowdCountdownSecond = -1;

	private void Reset()
	{
		oneShotAudioSource = GetComponent<AudioSource>();
		roundManager = FindFirstObjectByType<RoundManager>();
	}

	private void Awake()
	{
		if (oneShotAudioSource == null)
			oneShotAudioSource = GetComponent<AudioSource>();

		if (roundManager == null)
			roundManager = RoundManager.Instance;

		if (roundManager == null)
			roundManager = FindFirstObjectByType<RoundManager>();

		CacheRoundManagerFields();
	}

	private void Update()
	{
		if (roundManager == null)
			return;

		ResetCueFlagsWhenRoundIsInactive();
		UpdateRoundStartHornAtCountdownCue();
		UpdateCrowdFinalCountdownSFX();
		UpdateFinalEndRoundSFX();
	}

	private void ResetCueFlagsWhenRoundIsInactive()
	{
		if (IsRoundActive())
			return;

		hasPlayedRoundStartHorn = false;
		hasPlayedFinalEndRoundSFX = false;
		wasRoundTimerRunning = false;
		lastCrowdCountdownSecond = -1;
	}

	private void UpdateRoundStartHornAtCountdownCue()
	{
		if (hasPlayedRoundStartHorn || countdownTextField == null)
			return;

		TextMeshProUGUI countdownText = countdownTextField.GetValue(roundManager) as TextMeshProUGUI;

		if (countdownText == null || !countdownText.gameObject.activeInHierarchy)
			return;

		if (countdownText.text != roundStartCountdownCueText)
			return;

		hasPlayedRoundStartHorn = true;

		if (duckMusicOnRoundStartHorn && hornClip != null && SoundManager.Instance != null)
			SoundManager.Instance.DuckMusicFor(hornClip.length);

		PlayOneShot(hornClip, hornVolume);
	}

	private void UpdateCrowdFinalCountdownSFX()
	{
		if (!roundManager.hasCountDownEnded)
			return;

		if (roundTimerField == null || hornTimeSFXField == null)
			return;

		float roundTimer = (float)roundTimerField.GetValue(roundManager);
		float hornTimeSFX = (float)hornTimeSFXField.GetValue(roundManager);

		if (roundTimer <= 0f || roundTimer > hornTimeSFX)
			return;

		int displayedSecond = Mathf.CeilToInt(roundTimer);

		if (displayedSecond == lastCrowdCountdownSecond)
			return;

		lastCrowdCountdownSecond = displayedSecond;
		PlayOneShot(crowdFinalCountdownClip, crowdFinalCountdownVolume);
	}

	private void UpdateFinalEndRoundSFX()
	{
		if (!roundManager.hasCountDownEnded || roundTimerField == null)
			return;

		float roundTimer = (float)roundTimerField.GetValue(roundManager);

		if (roundTimer > 0f)
		{
			wasRoundTimerRunning = true;
			return;
		}

		if (!wasRoundTimerRunning || hasPlayedFinalEndRoundSFX)
			return;

		hasPlayedFinalEndRoundSFX = true;
		wasRoundTimerRunning = false;

		if (duckMusicOnFinalEndRound && finalEndRoundClip != null && SoundManager.Instance != null)
			SoundManager.Instance.DuckMusicFor(finalEndRoundClip.length);

		PlayOneShot(finalEndRoundClip, finalEndRoundVolume);
	}

	private bool IsRoundActive()
	{
		if (countdownTextField != null)
		{
			TextMeshProUGUI countdownText = countdownTextField.GetValue(roundManager) as TextMeshProUGUI;

			if (countdownText != null && countdownText.gameObject.activeInHierarchy)
				return true;
		}

		return roundManager.hasCountDownEnded;
	}

	private void CacheRoundManagerFields()
	{
		roundTimerField = typeof(RoundManager).GetField("roundTimer", BindingFlags.Instance | BindingFlags.NonPublic);
		hornTimeSFXField = typeof(RoundManager).GetField("hornTimeSFX", BindingFlags.Instance | BindingFlags.NonPublic);
		countdownTextField = typeof(RoundManager).GetField("countdownText", BindingFlags.Instance | BindingFlags.NonPublic);
	}

	private void PlayOneShot(AudioClip clip, float volume)
	{
		if (oneShotAudioSource == null || clip == null)
			return;

		oneShotAudioSource.PlayOneShot(clip, volume);
	}
}