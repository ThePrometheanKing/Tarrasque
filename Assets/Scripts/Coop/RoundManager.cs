using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using TMPro;
using DG.Tweening;

public class RoundManager : MonoBehaviour
{
	[Header("Canvas Root")]
	[SerializeField] private GameObject roundCanvas;

	[Header("Players")]
	[SerializeField] private List<PlayerData> playerList = new List<PlayerData>();

	[Header("Gameflow")]
	[SerializeField] private float endOfRoundWaitTime;

	[Header("UI")]
	[SerializeField] private TextMeshProUGUI roundText;
	[SerializeField] private TextMeshProUGUI countdownText;
	[SerializeField] private CanvasGroup countdownGroup;
	[SerializeField] private TextMeshProUGUI timerText;

	[Header("Rounds")]
	[SerializeField] private int pointGainPerWin;
	[SerializeField] private int maxPoints;
	[SerializeField] private float roundTime;

	[Header("Map Presets")]
	[SerializeField] private List<GameObject> mapPresets = new List<GameObject>();
	private GameObject currentPreset;

	[Header("Timer")]
	[SerializeField] private float hornTimeSFX;
	private float roundTimer;

	[Header("Ambiance")]
	[SerializeField] private List<GameObject> ambianceList = new List<GameObject>();
	private GameObject currentAmbiance;

	public static RoundManager Instance;

	private CoopInputManager _coopInputManager;
	public bool hasCountDownEnded;

	private bool isEndingRound;
	private bool isStartingRound;

	private Coroutine roundTimerRoutine;
	private Coroutine endRoundRoutine;
	private Coroutine startRoundRoutine;
	private Coroutine countdownRoutine;

	public bool CanPauseRound => hasCountDownEnded && !isEndingRound;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		_coopInputManager = CoopInputManager.Instance;

		roundCanvas.SetActive(false);
		roundText.gameObject.SetActive(false);
		timerText.gameObject.SetActive(false);

		if (countdownText != null)
			countdownText.gameObject.SetActive(false);

		if (countdownGroup != null)
			countdownGroup.alpha = 0f;
	}

	public void AddPlayer(PlayerData player)
	{
		playerList.Add(player);
	}

	public void BeginRound()
	{
		if (startRoundRoutine != null)
			StopCoroutine(startRoundRoutine);

		startRoundRoutine = StartCoroutine(BeginRoundRoutine(false));
	}

	public void StartNewRound()
	{
		if (isStartingRound)
			return;

		if (startRoundRoutine != null)
			StopCoroutine(startRoundRoutine);

		startRoundRoutine = StartCoroutine(BeginRoundRoutine(true));
	}

	private IEnumerator BeginRoundRoutine(bool fromEndPanel)
	{
		isStartingRound = true;

		if (fromEndPanel)
		{
			foreach (PlayerData player in playerList)
			{
				player.SetWonRound(false);
				player.ResetPlayerLives();
				player.RespawnPlayer();
			}

			roundText.gameObject.SetActive(false);
		}

		PrepareRound();

		if (fromEndPanel && EndOfRoundManager.Instance != null)
			yield return EndOfRoundManager.Instance.FadeOutAndDisable();

		if (countdownRoutine != null)
			StopCoroutine(countdownRoutine);

		countdownRoutine = StartCoroutine(StartCountdown());
		yield return countdownRoutine;

		countdownRoutine = null;
		startRoundRoutine = null;
		isStartingRound = false;
	}

	private void PrepareRound()
	{
		isEndingRound = false;
		hasCountDownEnded = false;

		PauseMenu.Instance?.ForceClosePause();

		if (endRoundRoutine != null)
		{
			StopCoroutine(endRoundRoutine);
			endRoundRoutine = null;
		}

		if (roundTimerRoutine != null)
		{
			StopCoroutine(roundTimerRoutine);
			roundTimerRoutine = null;
		}

		if (countdownRoutine != null)
		{
			StopCoroutine(countdownRoutine);
			countdownRoutine = null;
		}

		CancelInvoke(nameof(LowTimeFeedback));

		timerText.gameObject.SetActive(false);
		timerText.transform.DOKill();
		timerText.transform.localScale = Vector3.one;

		if (countdownText != null)
			countdownText.gameObject.SetActive(false);

		if (countdownGroup != null)
		{
			countdownGroup.DOKill();
			countdownGroup.alpha = 0f;
		}

		roundCanvas.SetActive(true);

		if (currentPreset != null)
			Destroy(currentPreset);

		if (currentAmbiance != null)
			Destroy(currentAmbiance);

		currentPreset = null;
		currentAmbiance = null;

		if (mapPresets.Count > 0)
		{
			int randPreset = Random.Range(0, mapPresets.Count);
			currentPreset = Instantiate(mapPresets[randPreset], Vector3.zero, Quaternion.identity);
		}

		if (ambianceList.Count > 0)
		{
			int randAmbiance = Random.Range(0, ambianceList.Count);
			currentAmbiance = Instantiate(ambianceList[randAmbiance], Vector3.zero, Quaternion.identity);
		}

		CoopInputManager.Instance.DisablePlayerControllers(true);
	}

	public void EndRound()
	{
		if (isEndingRound)
			return;

		isEndingRound = true;
		hasCountDownEnded = false;
		isStartingRound = false;

		PauseMenu.Instance?.ForceClosePause();

		timerText.gameObject.SetActive(false);
		timerText.transform.DOKill();

		if (countdownText != null)
			countdownText.gameObject.SetActive(false);

		if (countdownGroup != null)
		{
			countdownGroup.DOKill();
			countdownGroup.alpha = 0f;
		}

		CancelInvoke(nameof(LowTimeFeedback));

		if (roundTimerRoutine != null)
		{
			StopCoroutine(roundTimerRoutine);
			roundTimerRoutine = null;
		}

		if (countdownRoutine != null)
		{
			StopCoroutine(countdownRoutine);
			countdownRoutine = null;
		}

		if (startRoundRoutine != null)
		{
			StopCoroutine(startRoundRoutine);
			startRoundRoutine = null;
		}

		if (endRoundRoutine != null)
			StopCoroutine(endRoundRoutine);

		endRoundRoutine = StartCoroutine(EndRoundRoutine());
	}

	private IEnumerator EndRoundRoutine()
	{
		yield return new WaitForSecondsRealtime(endOfRoundWaitTime);

		PointCalculation();

		if (currentPreset != null)
		{
			Destroy(currentPreset);
			currentPreset = null;
		}

		if (currentAmbiance != null)
		{
			Destroy(currentAmbiance);
			currentAmbiance = null;
		}

		foreach (PlayerData player in playerList)
		{
			player.SetWonRound(false);
			player.ResetPlayerLives();
			player.RespawnPlayer();
			player.GetPartyHarpoon().ForcedReleasePlayer();
			player.GetPartyHarpoon().HarpoonReturn();
			player.GetPartyHarpoon().AttachHarpoon();
		}

		CoopInputManager.Instance.DisablePlayerControllers(true);

		roundCanvas.SetActive(false);
		endRoundRoutine = null;

		CrowdColourManager.Instance.ResetFlags();
	}

	private void PointCalculation()
	{
		EndOfRoundManager.Instance.EnablePanel();

		foreach (PlayerData player in playerList)
			player.CalculateTotalKills();

		var sortedPlayers = CalculateKills();

		bool isGameOver = false;

		foreach (PlayerData player in sortedPlayers)
		{
			if (player.GetPlayerPoints() == maxPoints)
				isGameOver = true;
		}

		for (int i = 0; i < sortedPlayers.Count; i++)
		{
			EndOfRoundManager.Instance.SpawnPlayerStatPanel(sortedPlayers[i], isGameOver, i);

			if (sortedPlayers[i].GetPlayerPoints() == maxPoints)
			{
				EndOfRoundManager.Instance.PlayerWon(sortedPlayers[i]);
				roundText.gameObject.SetActive(false);

				EndOfRoundManager.Instance.SetWinnerImage(sortedPlayers[i]);
			}
		}

		for (int i = 0; i < sortedPlayers.Count; i++)
		{
			if (sortedPlayers[i].GetWonRound())
				EndOfRoundManager.Instance.EnableLeadVFX(i);
		}
	}

	public List<PlayerData> CalculateKills()
	{
		var sortedPlayers = new List<PlayerData>(playerList);
		sortedPlayers.Sort((a, b) => b.GetPlayerRoundKills().CompareTo(a.GetPlayerRoundKills()));

		int maxKills = sortedPlayers[0].GetPlayerRoundKills();
		int playerWithMaxKills = 0;

		foreach (var player in sortedPlayers)
		{
			if (player.GetPlayerRoundKills() == maxKills)
				playerWithMaxKills++;

			//	Debug.Log(player.GetPlayerIndex() + " | " + player.GetPlayerRoundKills());
			//	Debug.Log(player.GetPlayerIndex() + " | " + player.GetPlayerRoundKills());
		}

		if (playerWithMaxKills > 1)
		{
			var sortedPlayersByTotalKills = new List<PlayerData>(sortedPlayers);
			sortedPlayersByTotalKills.Sort((a, b) => b.GetPlayerTotalKills().CompareTo(a.GetPlayerTotalKills()));

			var mostKills = sortedPlayersByTotalKills[0].GetPlayerTotalKills();

			foreach (var player in sortedPlayersByTotalKills)
			{
				if (player.GetPlayerTotalKills() == mostKills)
				{
					player.SetPlayerPoints(pointGainPerWin);
					player.SetWonRound(true);
				}
			}
		}
		else
		{
			if (sortedPlayers[0].GetPlayerRoundKills() > 0)
			{
				sortedPlayers[0].SetPlayerPoints(pointGainPerWin);
				sortedPlayers[0].SetWonRound(true);
			}
			else
			{
				Debug.LogWarning("Somehow no one got a kill so no point is given this round");
			}
		}

		return sortedPlayers;
	}

	private IEnumerator RoundTimeCountdown()
	{
		timerText.gameObject.SetActive(true);

		roundTimer = roundTime;
		timerText.color = Color.white;
		timerText.transform.DOKill();
		timerText.transform.localScale = Vector3.one;

		int lastHornSecond = -1;

		while (roundTimer > 0 && !isEndingRound)
		{
			roundTimer -= Time.deltaTime;

			if (roundTimer <= hornTimeSFX)
			{
				int hornSecond = Mathf.Max(0, Mathf.CeilToInt(roundTimer));

				if (hornSecond != lastHornSecond)
				{
					lastHornSecond = hornSecond;
					RoundHaptics.PlayHornSecond(hornSecond);
				}
			}

			if (roundTimer <= 10)
			{
				timerText.color = Color.red;
				timerText.text = roundTimer.ToString("F1");
			}
			else
			{
				timerText.text = roundTimer.ToString("F0");
			}

			yield return null;
		}

		if (!isEndingRound)
		{
			RoundHaptics.PlayHornSecond(0);
			EndRound();
		}
	}

	private void LowTimeFeedback()
	{
		if (!CanPauseRound)
			return;

		timerText.transform.DOScale(Vector3.one * 1.5f, 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
	}

	private IEnumerator StartCountdown()
	{
		UpdatePlayersUI();

		countdownText.gameObject.SetActive(true);

		yield return ShowNumber("3");
		yield return ShowNumber("2");
		yield return ShowNumber("1");
		yield return ShowNumber("GO!", true);

		countdownText.gameObject.SetActive(false);

		hasCountDownEnded = true;
		isEndingRound = false;

		_coopInputManager.hasGameStarted = true;
		CoopInputManager.Instance.EnablePlayerControllers();

		if (roundTimerRoutine != null)
			StopCoroutine(roundTimerRoutine);

		roundTimerRoutine = StartCoroutine(RoundTimeCountdown());

		CancelInvoke(nameof(LowTimeFeedback));
		Invoke(nameof(LowTimeFeedback), roundTime - hornTimeSFX);
	}

	private IEnumerator ShowNumber(string text, bool isGo = false)
	{
		RoundHaptics.PlayCountdownStep(text);

		countdownText.text = text;

		countdownGroup.alpha = 0f;
		countdownText.transform.localScale = Vector3.one * 0.5f;

		float scaleTarget = isGo ? 1.8f : 1.4f;

		countdownText.transform.DOKill();
		countdownGroup.DOKill();

		Sequence seq = DOTween.Sequence();

		seq.Append(countdownGroup.DOFade(1f, 0.15f));
		seq.Join(countdownText.transform.DOScale(scaleTarget, 0.25f).SetEase(Ease.OutBack));

		seq.AppendInterval(0.3f);

		seq.Append(countdownGroup.DOFade(0f, 0.2f));
		seq.Join(countdownText.transform.DOScale(0.8f, 0.2f));

		yield return seq.WaitForCompletion();
	}

	public void UpdatePlayersUI()
	{
		foreach (PlayerData player in playerList)
			player.UpdateUI();
	}

	public int GetMaxPoints()
	{
		return maxPoints;
	}
}