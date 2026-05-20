using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class RandomAudioStartTime : MonoBehaviour
{
	[Header("References")]
	[SerializeField] private AudioSource audioSource;

	[Header("Random Start")]
	[SerializeField] private bool playOnAwake = true;

	[Tooltip("Randomizes the start position between 0 and clip length.")]
	[SerializeField] private bool randomizeStartTime = true;

	[Tooltip("Keeps the random start away from the very end of the clip.")]
	[SerializeField, Min(0f)] private float endSafetyTime = 0.05f;

	private void Awake()
	{
		if (audioSource == null)
		{
			audioSource = GetComponent<AudioSource>();
		}

		if (playOnAwake)
		{
			PlayRandomized();
		}
	}

	public void PlayRandomized()
	{
		if (audioSource == null || audioSource.clip == null)
		{
			return;
		}

		audioSource.Stop();

		if (randomizeStartTime)
		{
			float maxStartTime = Mathf.Max(0f, audioSource.clip.length - endSafetyTime);
			audioSource.time = Random.Range(0f, maxStartTime);
		}
		else
		{
			audioSource.time = 0f;
		}

		audioSource.Play();
	}
}