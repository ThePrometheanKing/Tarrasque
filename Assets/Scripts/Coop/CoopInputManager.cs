using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class CoopInputManager : MonoBehaviour
{
	[Header("Player")]
	[SerializeField] private GameObject playerPrefab;

	[Header("Player Indentification")]
	[SerializeField]
	private List<PlayerIndentification> playerKingdoms = new List<PlayerIndentification>();

	[Header("Spawn Positions")]
	[SerializeField] private List<Transform> spawnPositions = new List<Transform>();

	private List<Gamepad> assignedGamepads = new List<Gamepad>();
	private List<PlayerData> playerDataList = new List<PlayerData>();

	public bool hasGameStarted;

	private PlayerInputManager playerInputManager;
	private UIManager uiManager;
	private ArenaCamera arenaCamera;
	private UIPlayerJoin playerJoin;

	public static CoopInputManager Instance;

	private void Awake()
	{
		Instance = this;
		playerInputManager = GetComponent<PlayerInputManager>();
	}

	private void Start()
	{
		uiManager = UIManager.Instance;
		arenaCamera = ArenaCamera.Instance;
		playerJoin = UIPlayerJoin.Instance;
	}

	private void Update()
	{
		if (hasGameStarted)
		{
			return;
		}

		if (playerInputManager.playerCount == playerInputManager.maxPlayerCount)
		{
			return;
		}

		PlayerAttempsToJoin();

		AttemptToStartGame();

		PlayerAttemptsToLeave();

		if (assignedGamepads.Count < 4)
		{
			PlayerAttemptsToChangeColor();
		}
	}

	private void PlayerAttempsToJoin()
	{
		if (Gamepad.current != null && Gamepad.current.buttonSouth.wasPressedThisFrame)
		{
			var current = Gamepad.current;

			if (assignedGamepads.Contains(current))
				return;

			assignedGamepads.Add(current);

			int index = assignedGamepads.Count - 1;
			string playerName = "P" + assignedGamepads.Count;

			var kingdom = GetNextUnassignedPlayerKingdom(playerKingdoms[0]);
			kingdom.isAssigned = true;

			playerJoin.NewPlayerJoined(playerName, current, kingdom);
		}
	}

	public List<Gamepad> GetAssignedGamepads()
	{
		return assignedGamepads;
	}

	private void AttemptToStartGame()
	{
		if (Gamepad.current != null && Gamepad.current.startButton.wasReleasedThisFrame && assignedGamepads.Count > 0 && assignedGamepads.Contains(Gamepad.current))
		{
			if (!Application.isEditor && assignedGamepads.Count < 2 && !GameDebug.AllowSinglePlayerStart)
			{
				return;
			}

			hasGameStarted = true;

			List<PlayerIndentification> kingdomsToSpawn = new List<PlayerIndentification>();

			foreach (var kingdom in playerKingdoms)
			{
				if (kingdom.isAssigned)
				{
					kingdomsToSpawn.Add(kingdom);
				}
			}

			for (int i = 0; i < assignedGamepads.Count; i++)
			{
				SpawnPlayer(assignedGamepads[i], kingdomsToSpawn[i]);
			}

			CrowdColourManager.Instance.AssignRandomColors();

			playerJoin.DeactivateJoinPanel();
		}
	}

	private void PlayerAttemptsToLeave()
	{
		if (Gamepad.current != null && Gamepad.current.buttonEast.wasReleasedThisFrame && assignedGamepads.Count > 0 && assignedGamepads.Contains(Gamepad.current))
		{
			playerJoin.PlayerLeft(Gamepad.current).isAssigned = false;
			assignedGamepads.Remove(Gamepad.current);
		}
	}

	private void PlayerAttemptsToChangeColor()
	{
		if (Gamepad.current != null && (Gamepad.current.leftShoulder.wasReleasedThisFrame || Gamepad.current.dpad.left.wasReleasedThisFrame) && assignedGamepads.Count > 0 && assignedGamepads.Contains(Gamepad.current))
		{
			PlayerIndentification currentKingdom = playerJoin.GetPlayerByGamepad(Gamepad.current).GetPlayerKingdom();

			PlayerIndentification newKingdom = GetPreviousUnassignedPlayerKingdom(currentKingdom);

			if (newKingdom != null)
			{
				currentKingdom.isAssigned = false;

				playerJoin.PlayerChangedKingdom(Gamepad.current, newKingdom);

				newKingdom.isAssigned = true;
			}
			else
			{
				PlayerIndentification newKingdomFromZero = GetPreviousUnassignedPlayerKingdom(playerKingdoms[playerKingdoms.Count - 1]);

				currentKingdom.isAssigned = false;

				playerJoin.PlayerChangedKingdom(Gamepad.current, newKingdomFromZero);

				newKingdomFromZero.isAssigned = true;
			}
		}

		if (Gamepad.current != null && (Gamepad.current.rightShoulder.wasReleasedThisFrame || Gamepad.current.dpad.right.wasReleasedThisFrame) && assignedGamepads.Count > 0 && assignedGamepads.Contains(Gamepad.current))
		{
			PlayerIndentification currentKingdom = playerJoin.GetPlayerByGamepad(Gamepad.current).GetPlayerKingdom();

			PlayerIndentification newKingdom = GetNextUnassignedPlayerKingdom(currentKingdom);

			if (newKingdom != null)
			{
				currentKingdom.isAssigned = false;

				playerJoin.PlayerChangedKingdom(Gamepad.current, newKingdom);

				newKingdom.isAssigned = true;
			}
			else
			{
				PlayerIndentification newKingdomFromZero = GetNextUnassignedPlayerKingdom(playerKingdoms[0]);

				currentKingdom.isAssigned = false;

				playerJoin.PlayerChangedKingdom(Gamepad.current, newKingdomFromZero);

				newKingdomFromZero.isAssigned = true;
			}
		}
	}

	private PlayerIndentification GetNextUnassignedPlayerKingdom(PlayerIndentification currentKingdom)
	{
		int startingIndex = 0;

		if (playerKingdoms.IndexOf(currentKingdom) == playerKingdoms.Count - 1)
		{
			startingIndex = 0;
		}
		else
		{
			startingIndex = playerKingdoms.IndexOf(currentKingdom);
		}

		for (int i = startingIndex; i < playerKingdoms.Count; i++)
		{
			if (!playerKingdoms[i].isAssigned)
			{
				return playerKingdoms[i];
			}
		}

		return null;
	}

	private PlayerIndentification GetPreviousUnassignedPlayerKingdom(PlayerIndentification currentKingdom)
	{
		int startingIndex = 0;

		if (playerKingdoms.IndexOf(currentKingdom) == 0)
		{
			startingIndex = playerKingdoms.Count - 1;
		}
		else
		{
			startingIndex = playerKingdoms.IndexOf(currentKingdom);
		}

		for (int i = startingIndex; i >= 0; i--)
		{
			if (!playerKingdoms[i].isAssigned)
			{
				return playerKingdoms[i];
			}
		}

		return null;
	}

	private void SpawnPlayer(Gamepad current, PlayerIndentification newKingdom)
	{
		var player = PlayerInput.Instantiate(playerPrefab, controlScheme: "Gamepad", pairWithDevice: current);
		int index = assignedGamepads.IndexOf(current);

		var rb = player.GetComponent<Rigidbody>();
		rb.position = spawnPositions[index].position;
		player.gameObject.name = "Player" + (index + 1);

		var data = player.GetComponent<PlayerData>();

		data.SetPlayerIndex(index + 1);
		data.SetPlayerColor(newKingdom);
		data.SetSpawnPos(spawnPositions[index].position);
		data.SetPlayerEmblem(newKingdom.inGameEmblem, newKingdom.inGameBox);

		playerDataList.Add(data);

		//uiManager.AddPlayerElementUI(data, index);

		arenaCamera.AddActivePlayer(player.transform);

		CrowdColourManager.Instance.AddNewPlayerData(data);
	}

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