using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using System.Collections;

public class PauseMenu : MonoBehaviour
{
	public static PauseMenu Instance { get; private set; }

	[Header("UI")]
	[SerializeField] private GameObject optionsMenuUI;
	[SerializeField] private GameObject mainMenuUI;
	[SerializeField] private GameObject background;
	[SerializeField] private GameObject controlMenuUI;
	[SerializeField] private GameObject flagLeft;
	[SerializeField] private GameObject flagRight;

	[Header("Selection")]
	[SerializeField] private GameObject firstMainMenuSelection;
	[SerializeField] private GameObject firstOptionsSelection;
	[SerializeField] private GameObject firstControlsSelection;

	[Header("Optional Gameplay UI")]
	[SerializeField] private GameObject gameplayUIToHideOnPause;

	private CoopInputManager coopInputManager;
	private RoundManager roundManager;
	private Gamepad pausingGamepad;

	private bool isPaused;
	private bool isReturningToMainMenu;
	private float lastPauseTime;
	private const float PauseCooldown = 0.2f;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		coopInputManager = CoopInputManager.Instance;
		roundManager = RoundManager.Instance;

		ForceClosePause();
	}

	private void OnDestroy()
	{
		if (Instance == this)
			Instance = null;
	}

	private void Update()
	{
		if (isReturningToMainMenu)
			return;

		if (coopInputManager == null)
			coopInputManager = CoopInputManager.Instance;

		if (roundManager == null)
			roundManager = RoundManager.Instance;

		if (coopInputManager == null || roundManager == null)
			return;

		if (!roundManager.CanPauseRound)
			return;

		if (Time.unscaledTime - lastPauseTime < PauseCooldown)
			return;

		foreach (Gamepad gamepad in coopInputManager.GetAssignedGamepads())
		{
			if (gamepad == null || !gamepad.startButton.wasPressedThisFrame)
				continue;

			lastPauseTime = Time.unscaledTime;

			if (isPaused)
			{
				if (gamepad == pausingGamepad)
					Resume();
			}
			else
			{
				pausingGamepad = gamepad;
				PauseGame();
			}

			break;
		}
	}

	public void PauseGame()
	{
		if (isReturningToMainMenu)
			return;

		if (roundManager == null)
			roundManager = RoundManager.Instance;

		if (coopInputManager == null)
			coopInputManager = CoopInputManager.Instance;

		if (roundManager == null || coopInputManager == null)
			return;

		if (!roundManager.CanPauseRound)
			return;

		isPaused = true;

		SetPauseUI(true);

		if (gameplayUIToHideOnPause != null)
			gameplayUIToHideOnPause.SetActive(false);

		Time.timeScale = 0f;

		coopInputManager.DisablePlayerControllers(false);

		StartCoroutine(SelectNextFrame(firstMainMenuSelection));
	}

	public void Resume()
	{
		isPaused = false;
		pausingGamepad = null;

		Time.timeScale = 1f;

		SetPauseUI(false);

		if (gameplayUIToHideOnPause != null)
			gameplayUIToHideOnPause.SetActive(true);

		if (RoundManager.Instance != null && RoundManager.Instance.CanPauseRound && CoopInputManager.Instance != null)
			CoopInputManager.Instance.EnablePlayerControllers();
	}

	public void ForceClosePause()
	{
		isPaused = false;
		pausingGamepad = null;

		Time.timeScale = 1f;

		SetPauseUI(false);

		if (gameplayUIToHideOnPause != null)
			gameplayUIToHideOnPause.SetActive(true);

		ClearSelection();
	}

	public void Options()
	{
		ClearSelection();

		if (mainMenuUI != null)
			mainMenuUI.SetActive(false);

		if (optionsMenuUI != null)
			optionsMenuUI.SetActive(true);

		if (controlMenuUI != null)
			controlMenuUI.SetActive(false);

		StartCoroutine(SelectNextFrame(firstOptionsSelection));
	}

	public void Controls()
	{
		ClearSelection();

		if (mainMenuUI != null)
			mainMenuUI.SetActive(false);

		if (optionsMenuUI != null)
			optionsMenuUI.SetActive(false);

		if (controlMenuUI != null)
			controlMenuUI.SetActive(true);

		if (flagLeft != null)
			flagLeft.SetActive(false);

		if (flagRight != null)
			flagRight.SetActive(false);

		StartCoroutine(SelectNextFrame(firstControlsSelection));
	}

	public void Back()
	{
		ClearSelection();

		if (mainMenuUI != null)
			mainMenuUI.SetActive(true);

		if (optionsMenuUI != null)
			optionsMenuUI.SetActive(false);

		if (controlMenuUI != null)
			controlMenuUI.SetActive(false);

		if (flagLeft != null)
			flagLeft.SetActive(true);

		if (flagRight != null)
			flagRight.SetActive(true);

		StartCoroutine(SelectNextFrame(firstMainMenuSelection));
	}

	public void ReturnToMainMenu()
	{
		if (isReturningToMainMenu)
			return;

		isReturningToMainMenu = true;

		ForceClosePause();

		if (CoopInputManager.Instance != null)
			CoopInputManager.Instance.DisablePlayerControllers(false);

		SceneTransition.TryPlayTransitionToMainMenu();
	}

	public void Quit()
	{
		ReturnToMainMenu();
	}

	private void SetPauseUI(bool visible)
	{
		if (background != null)
			background.SetActive(visible);

		if (mainMenuUI != null)
			mainMenuUI.SetActive(visible);

		if (optionsMenuUI != null)
			optionsMenuUI.SetActive(false);

		if (controlMenuUI != null)
			controlMenuUI.SetActive(false);

		if (flagLeft != null)
			flagLeft.SetActive(visible);

		if (flagRight != null)
			flagRight.SetActive(visible);

		if (!visible)
			ClearSelection();
	}

	private void ClearSelection()
	{
		if (EventSystem.current != null)
			EventSystem.current.SetSelectedGameObject(null);
	}

	private IEnumerator SelectNextFrame(GameObject target)
	{
		yield return null;

		if (EventSystem.current != null && target != null)
			EventSystem.current.SetSelectedGameObject(target);
	}
}