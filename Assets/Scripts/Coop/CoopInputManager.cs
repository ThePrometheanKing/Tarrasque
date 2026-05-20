using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;

public class CoopInputManager : MonoBehaviour
{
	[Header("Player")]
	[SerializeField] private GameObject playerPrefab;

	[Header("Player Identification")]
	[SerializeField]
	private List<PlayerIndentification> playerKingdoms = new();

	[Header("Spawn Positions")]
	[SerializeField]
	private List<Transform> spawnPositions = new();

	private readonly List<Gamepad> assignedGamepads = new();
	private readonly Dictionary<Gamepad, PlayerIndentification> playerKingdomMap = new();
	private readonly List<PlayerData> playerDataList = new();

	public bool hasGameStarted;

	private PlayerInputManager playerInputManager;
	private UIPlayerJoin playerJoin;
	private ArenaCamera arenaCamera;

	public static CoopInputManager Instance;

	private void Awake()
	{
		Instance = this;

		playerInputManager = GetComponent<PlayerInputManager>();

		QualitySettings.vSyncCount = 0;
		Application.targetFrameRate = 120;
	}

	private void Start()
	{
		playerJoin = UIPlayerJoin.Instance;
		arenaCamera = ArenaCamera.Instance;
	}

	private void Update()
	{
		if (hasGameStarted)
			return;

		HandlePlayerJoin();
		HandlePlayerLeave();
		HandleColorChange();
		HandleGameStart();
	}

	// =========================================================
	// JOIN
	// =========================================================

	private void HandlePlayerJoin()
	{
		foreach (var gamepad in Gamepad.all)
		{
			if (!gamepad.buttonSouth.wasPressedThisFrame)
				continue;

			if (assignedGamepads.Contains(gamepad))
				continue;

			if (assignedGamepads.Count >= playerInputManager.maxPlayerCount)
				return;

			PlayerIndentification kingdom = GetFirstAvailableKingdom();

			if (kingdom == null)
			{
				Debug.LogWarning("No available kingdoms.");
				return;
			}

			assignedGamepads.Add(gamepad);
			playerKingdomMap.Add(gamepad, kingdom);

			kingdom.isAssigned = true;

			string playerName = $"P{assignedGamepads.Count}";

			playerJoin.NewPlayerJoined(playerName, gamepad, kingdom);
		}
	}

	// =========================================================
	// LEAVE
	// =========================================================

	private void HandlePlayerLeave()
	{
		foreach (var gamepad in assignedGamepads.ToArray())
		{
			if (!gamepad.buttonEast.wasReleasedThisFrame)
				continue;

			if (!playerKingdomMap.ContainsKey(gamepad))
				continue;

			PlayerIndentification kingdom = playerKingdomMap[gamepad];

			kingdom.isAssigned = false;

			playerJoin.PlayerLeft(gamepad);

			assignedGamepads.Remove(gamepad);
			playerKingdomMap.Remove(gamepad);

			break;
		}
	}

	// =========================================================
	// COLOR CHANGE
	// =========================================================

	private void HandleColorChange()
	{
		foreach (var gamepad in assignedGamepads)
		{
			if (gamepad.rightShoulder.wasReleasedThisFrame ||
				gamepad.dpad.right.wasReleasedThisFrame)
			{
				ChangeColor(gamepad, 1);
			}

			if (gamepad.leftShoulder.wasReleasedThisFrame ||
				gamepad.dpad.left.wasReleasedThisFrame)
			{
				ChangeColor(gamepad, -1);
			}
		}
	}

	private void ChangeColor(Gamepad gamepad, int direction)
	{
		if (!playerKingdomMap.ContainsKey(gamepad))
			return;

		PlayerIndentification currentKingdom = playerKingdomMap[gamepad];

		PlayerIndentification newKingdom =
			GetNextAvailableKingdom(currentKingdom, direction);

		if (newKingdom == null)
			return;

		// Unassign old
		currentKingdom.isAssigned = false;

		// Assign new
		newKingdom.isAssigned = true;

		// Update map
		playerKingdomMap[gamepad] = newKingdom;

		// Update UI
		playerJoin.PlayerChangedKingdom(gamepad, newKingdom);
	}

	// =========================================================
	// START GAME
	// =========================================================

	private void HandleGameStart()
	{
		foreach (var gamepad in assignedGamepads)
		{
			if (!gamepad.startButton.wasReleasedThisFrame)
				continue;

			StartGame();
			break;
		}
	}

	private void StartGame()
	{
		if (assignedGamepads.Count <= 1)
			return;

		hasGameStarted = true;

		for (int i = 0; i < assignedGamepads.Count; i++)
		{
			Gamepad gamepad = assignedGamepads[i];

			PlayerIndentification kingdom = playerKingdomMap[gamepad];

			SpawnPlayer(gamepad, kingdom, i);
		}

		CrowdColourManager.Instance.AssignRandomColors();

		playerJoin.DeactivateJoinPanel();
	}

	// =========================================================
	// SPAWN
	// =========================================================

	private void SpawnPlayer(
		Gamepad gamepad,
		PlayerIndentification kingdom,
		int playerIndex)
	{
		var player = PlayerInput.Instantiate(
			playerPrefab,
			controlScheme: "Gamepad",
			pairWithDevice: gamepad);

		player.name = $"Player{playerIndex + 1}";

		Rigidbody rb = player.GetComponent<Rigidbody>();

		rb.position = spawnPositions[playerIndex].position;

		PlayerData data = player.GetComponent<PlayerData>();

		data.SetPlayerIndex(playerIndex + 1);

		data.SetPlayerColor(kingdom);

		data.SetSpawnPos(spawnPositions[playerIndex].position);

		data.SetPlayerEmblem(
			kingdom.inGameEmblem,
			kingdom.inGameBox);

		playerDataList.Add(data);

		arenaCamera.AddActivePlayer(player.transform);

		CrowdColourManager.Instance.AddNewPlayerData(data);
	}

	// =========================================================
	// KINGDOM HELPERS
	// =========================================================

	private PlayerIndentification GetFirstAvailableKingdom()
	{
		foreach (var kingdom in playerKingdoms)
		{
			if (!kingdom.isAssigned)
				return kingdom;
		}

		return null;
	}

	private PlayerIndentification GetNextAvailableKingdom(
		PlayerIndentification current,
		int direction)
	{
		int currentIndex = playerKingdoms.IndexOf(current);

		for (int i = 1; i < playerKingdoms.Count; i++)
		{
			int index =
				(currentIndex + (i * direction) + playerKingdoms.Count)
				% playerKingdoms.Count;

			PlayerIndentification kingdom = playerKingdoms[index];

			if (!kingdom.isAssigned)
			{
				return kingdom;
			}
		}

		return null;
	}

	// =========================================================
	// PLAYER CONTROL
	// =========================================================

	public void EnablePlayerControllers()
	{
		foreach (var player in playerDataList)
		{
			player.EnableController();
		}
	}

	public void DisablePlayerControllers(bool isEndOfRound)
	{
		foreach (var player in playerDataList)
		{
			player.DisableController(isEndOfRound);
		}
	}

	public void GameHasEnded()
	{
		hasGameStarted = false;
	}

	public List<Gamepad> GetAssignedGamepads()
	{
		return assignedGamepads;
	}
}

[Serializable]
public class PlayerIndentification
{
	public Color primaryColor;
	public Color secondarycolor;
	public Material lanceMaterial;
	public Material stunMaterial;
	public Sprite menuEmblem;
	public Sprite kingdomArt;
	public Sprite inGameEmblem;
	public Sprite inGameBox;
	public Texture2D crowdTexture;
	public Sprite playerSprite;
	public bool isAssigned;
}