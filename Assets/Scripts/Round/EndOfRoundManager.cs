using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class EndOfRoundManager : MonoBehaviour
{
	[Header("UI Root")]
	[SerializeField] private GameObject endOfRoundPanel;
	[SerializeField] private CanvasGroup canvasGroup;
	[SerializeField] private GameObject buttonIcon;

	[Header("Stats")]
	[SerializeField] private Transform statContainer;
	[SerializeField] private GameObject endOfRoundUI;
	[SerializeField] private GameObject gameOverUI;

	[Header("Fade")]
	[SerializeField] private float fadeInDuration = 0.25f;
	[SerializeField] private float fadeOutDuration = 0.25f;

	[Header("Countdown")]
	[SerializeField] private TextMeshProUGUI countdownText;
	[SerializeField] private float maxDelay;
	[SerializeField] private float waitDelay;

	[Header("Winner")]
	[SerializeField]
	private Image winnerImage;
	[SerializeField]
	private TextMeshProUGUI winnerText;

	private float currentDelay;
	private bool hasPlayerWon;
	private bool canContinue;
	private bool isFading;

	private Coroutine countdownRoutine;
	private Coroutine fadeRoutine;

	private readonly List<GameObject> statPanels = new();
	private RoundManager roundManager;

	public static EndOfRoundManager Instance;

	private void Awake()
	{
		Instance = this;

		if (!canvasGroup && endOfRoundPanel)
			canvasGroup = endOfRoundPanel.GetComponent<CanvasGroup>();
	}

	private void Start()
	{
		roundManager = RoundManager.Instance;
		HidePanelImmediate();
	}

	private void Update()
	{
		if (endOfRoundPanel == null || !endOfRoundPanel.activeSelf)
			return;

		if (Input.GetKeyDown(KeyCode.Alpha0))
		{
			SceneTransition.TryPlayTransitionToCredits();
			return;
		}

		if (!canContinue || isFading)
			return;

		if (Gamepad.current != null && Gamepad.current.startButton.wasReleasedThisFrame)
			Continue();
	}

	public void EnablePanel()
	{
		ClosePauseForEndRound();

		currentDelay = 0f;
		canContinue = false;
		hasPlayerWon = false;
		isFading = false;

		if (endOfRoundPanel != null)
			endOfRoundPanel.SetActive(true);

		if (canvasGroup != null)
		{
			canvasGroup.alpha = 0f;
			canvasGroup.interactable = true;
			canvasGroup.blocksRaycasts = true;
		}

		if (buttonIcon != null)
			buttonIcon.SetActive(false);

		StartFade(1f, fadeInDuration);

		if (countdownRoutine != null)
			StopCoroutine(countdownRoutine);

		countdownRoutine = StartCoroutine(EndOfRoundCountdown());
	}

	public void DisablePanel()
	{
		HidePanelImmediate();
	}

	public IEnumerator FadeOutAndDisable()
	{
		canContinue = false;

		if (buttonIcon != null)
			buttonIcon.SetActive(false);

		if (countdownRoutine != null)
		{
			StopCoroutine(countdownRoutine);
			countdownRoutine = null;
		}

		yield return StartFadeAndWait(0f, fadeOutDuration);

		HidePanelImmediate();
	}

	private void Continue()
	{
		if (isFading)
			return;

		if (hasPlayerWon)
		{
			SceneTransition.TryPlayTransitionToCredits();
			return;
		}

		if (roundManager == null)
			roundManager = RoundManager.Instance;

		canContinue = false;

		if (buttonIcon != null)
			buttonIcon.SetActive(false);

		roundManager.StartNewRound();
	}

	private void ClosePauseForEndRound()
	{
		PauseMenu.Instance?.ForceClosePause();
	}

	public void SpawnPlayerStatPanel(PlayerData playerData, bool isGameOver, int position)
	{
		GridLayoutGroup grid = statContainer.GetComponent<GridLayoutGroup>();

		if (isGameOver)
		{
			grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
			grid.startAxis = GridLayoutGroup.Axis.Horizontal;
			grid.childAlignment = TextAnchor.MiddleCenter;
			grid.constraint = GridLayoutGroup.Constraint.Flexible;
			grid.cellSize = new Vector2(450, 100);
			grid.spacing = new Vector2(30, 0);
			grid.padding.top = 0;

			WinnerPanelStat temp = Instantiate(gameOverUI, statContainer).GetComponent<WinnerPanelStat>();
			temp.DisplayStats(playerData, position);
			statPanels.Add(temp.gameObject);
		}
		else
		{
			grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
			grid.startAxis = GridLayoutGroup.Axis.Vertical;
			grid.childAlignment = TextAnchor.MiddleCenter;
			grid.constraint = GridLayoutGroup.Constraint.Flexible;
			grid.cellSize = new Vector2(450, 250);
			grid.padding.top = 40;
			grid.spacing = new Vector2(0, 0);

			EndOfRoundPlayerStat temp = Instantiate(endOfRoundUI, statContainer).GetComponent<EndOfRoundPlayerStat>();
			temp.DisplayStats(playerData);
			statPanels.Add(temp.gameObject);
		}
	}

	public void SetWinnerImage(PlayerData playerData)
	{
		winnerImage.enabled = true;
		winnerImage.sprite = playerData.GetPlayerSprite();
	}

	private IEnumerator EndOfRoundCountdown()
	{
		if (winnerText.text != "")
		{
			countdownText.text = "";
		}
		else
		{
			countdownText.text = "Continue in " + Mathf.CeilToInt(maxDelay);
		}

		while (currentDelay < maxDelay)
		{
			yield return new WaitForSecondsRealtime(waitDelay);

			currentDelay += waitDelay;

			int remaining = Mathf.Max(0, Mathf.CeilToInt(maxDelay - currentDelay));

			if (winnerText.text != "")
			{
				countdownText.text = "";
			}
			else
			{
				countdownText.text = "Continue in " + remaining;
			}
		}

		canContinue = true;

		if (buttonIcon != null)
			buttonIcon.SetActive(false);

		if (!hasPlayerWon)
		{
			countdownText.text = hasPlayerWon
			? "Press Start To Return To Main Menu"
			: "Press Start To Continue";
		}

		if (winnerText.text != "")
		{
			countdownText.text = "";
		}

		countdownRoutine = null;
	}

	public void PlayerWon(PlayerData winningData)
	{
		hasPlayerWon = true;

		foreach (GameObject player in statPanels)
		{
			if (player != null && player.TryGetComponent(out EndOfRoundPlayerStat statPanel))
			{
				if (statPanel.playerData == winningData)
				{
					statPanel.EnableVFX();
				}
			}
		}
	}

	public void EnableLeadVFX(int index)
	{
		if (index < 0 || index >= statPanels.Count)
			return;

		if (statPanels[index] != null && statPanels[index].TryGetComponent(out EndOfRoundPlayerStat stat))
			stat.EnableVFX();
	}

	private void StartFade(float targetAlpha, float duration)
	{
		if (fadeRoutine != null)
			StopCoroutine(fadeRoutine);

		fadeRoutine = StartCoroutine(FadePanel(targetAlpha, duration));
	}

	private IEnumerator StartFadeAndWait(float targetAlpha, float duration)
	{
		if (fadeRoutine != null)
			StopCoroutine(fadeRoutine);

		fadeRoutine = StartCoroutine(FadePanel(targetAlpha, duration));
		yield return fadeRoutine;
	}

	private IEnumerator FadePanel(float targetAlpha, float duration)
	{
		isFading = true;

		if (canvasGroup == null)
		{
			isFading = false;
			fadeRoutine = null;
			yield break;
		}

		float startAlpha = canvasGroup.alpha;
		float timer = 0f;
		duration = Mathf.Max(0.01f, duration);

		while (timer < duration)
		{
			timer += Time.unscaledDeltaTime;
			canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, timer / duration);
			yield return null;
		}

		canvasGroup.alpha = targetAlpha;
		isFading = false;
		fadeRoutine = null;
	}

	private void HidePanelImmediate()
	{
		StopRunningCoroutines();
		ClearStats();

		currentDelay = 0f;
		canContinue = false;
		hasPlayerWon = false;
		isFading = false;

		if (canvasGroup != null)
		{
			canvasGroup.alpha = 0f;
			canvasGroup.interactable = false;
			canvasGroup.blocksRaycasts = false;
		}

		if (endOfRoundPanel != null)
			endOfRoundPanel.SetActive(false);

		if (buttonIcon != null)
			buttonIcon.SetActive(true);

		winnerImage.enabled = false;
		winnerText.text = "";
	}

	private void StopRunningCoroutines()
	{
		if (countdownRoutine != null)
		{
			StopCoroutine(countdownRoutine);
			countdownRoutine = null;
		}

		if (fadeRoutine != null)
		{
			StopCoroutine(fadeRoutine);
			fadeRoutine = null;
		}
	}

	private void ClearStats()
	{
		foreach (GameObject panel in statPanels)
		{
			if (panel != null)
				Destroy(panel);
		}

		statPanels.Clear();
	}
}