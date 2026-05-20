using System.Collections.Generic;
using System.Collections;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
	[Header("Player Identification")]
	[SerializeField]
	private int playerIndex;
	[SerializeField]
	private Color playerPrimaryColor;
	[SerializeField]
	private Color playerSecondaryColor;
	[SerializeField]
	private Sprite playerEmblem;
	[SerializeField]
	private Sprite playerScoreBox;
	[SerializeField]
	private Texture2D playerCrowdTexture;
	[SerializeField]
	private Sprite playerSprite;

	private PlayerIndentification playerKingdom;

	[Header("Regular Renderer")]
	[SerializeField]
	private MeshRenderer playerRegularRenderer;
	[SerializeField]
	private int regularPrimaryColorIndex;
	[SerializeField]
	private int regularSecondaryColorIndex;

	[Header("Helmet Renderer")]
	[SerializeField]
	private MeshRenderer helmetRenderer;
	[SerializeField]
	private int helmetPrimaryColorIndex;
	[SerializeField]
	private int helmetSecondaryColorIndex;

	[Header("Skinned Renderer")]
	[SerializeField]
	private SkinnedMeshRenderer playerSkinnedRenderer;
	[SerializeField]
	private int skinnedTeamColorMaterialIndex;

	[Header("Harpoon Renderer")]
	[SerializeField]
	private List<MeshRenderer> harpoonRenderers = new List<MeshRenderer>();
	[SerializeField]
	private Material lanceMaterial;

	[Header("Player Collider")]
	[SerializeField]
	private SphereCollider hitbox;
	private bool isDead;

	[Header("Player Points")]
	[SerializeField]
	private int playerPoints;

	[Header("Player Spawn")]
	[SerializeField]
	private Vector3 spawnPos;
	[SerializeField]
	private float spawnTime;
	[SerializeField]
	private float invincibilityTime;
	[SerializeField]
	private float blinkTime;
	[SerializeField]
	private bool isInvincible;

	[Header("Player Stats")]
	[SerializeField]
	private int playerTotalKills;
	[SerializeField]
	private int playerRoundKills;
	private bool wonRound;

	[Header("VFX")]
	[SerializeField]
	private GameObject deathVFX;

	private Rigidbody rb;
	private PartyHarpoon harpoon;
	private PartyController controller;
	private UIWorldPlayer worldUI;
	private UIManager uiManager;
	private RoundManager roundManager;
	private CrowdColourManager crowdManager;

	private void Awake()
	{
		rb = GetComponent<Rigidbody>();
		harpoon = GetComponentInChildren<PartyHarpoon>();
		harpoon.enabled = false;
		controller = GetComponent<PartyController>();
		controller.enabled = false;
		worldUI = GetComponentInChildren<UIWorldPlayer>();
	}

	private void Start()
	{
		worldUI.SetPlayerText(playerIndex.ToString(), playerPrimaryColor, playerEmblem);

		uiManager = UIManager.Instance;
		roundManager = RoundManager.Instance;
		roundManager.AddPlayer(this);

		crowdManager = CrowdColourManager.Instance;
		//crowdManager.AddNewPlayerData(this);

		hitbox.enabled = true;

		UpdateUI();
	}

	public void ReduceLives(int amount)
	{
		isDead = true;

		harpoon.PauseCollisions();

		StopAllCoroutines();

		HideMesh();

		ResetRigidBody();

		controller.DisableParticles();

		if (deathVFX != null)
		{
			Instantiate(deathVFX, transform.position, Quaternion.identity);
		}

		ResetRigidBody();

		hitbox.enabled = false;

		Invoke(nameof(RespawnPlayer), spawnTime);

		roundManager.UpdatePlayersUI();

		crowdManager.UpdateCrowdColorsWithVFX();
		crowdManager.CrowdCheer();

		UpdateUI();
	}

	public void RespawnPlayer()
	{
		isInvincible = true;

		hitbox.enabled = true;

		harpoon.ForceDestroyChain();
		harpoon.ForcedReleasePlayer();
		harpoon.HarpoonReturn();
		harpoon.AttachHarpoon();
		harpoon.PauseCollisions();

		ResetRigidBody();

		ShowMesh();

		StartCoroutine(PlayerFlash());

		controller.EnableParticles();

		isDead = false;
	}

	public void ResetPlayerLives()
	{
	}

	public void UpdateUI()
	{
		//uiManager.UpdatePlayerElementUI(playerIndex, playerRoundKills);
	}

	public void ResetRigidBody()
	{
		rb.isKinematic = false;
		rb.linearVelocity = Vector3.zero;
		rb.angularVelocity = Vector3.zero;
		rb.position = spawnPos;
		rb.useGravity = false;

		switch (playerIndex)
		{
			case 0:
				Debug.LogWarning("Player somehow has an index of 0");
				break;
			case 1:
				rb.rotation = Quaternion.identity;
				break;
			case 2:
				rb.rotation = Quaternion.identity;
				break;
			case 3:
				rb.rotation = Quaternion.Euler(new Vector3(0, 180, 0));
				break;
			case 4:
				rb.rotation = Quaternion.Euler(new Vector3(0, 180, 0));
				break;
		}
	}

	private void ShowMesh()
	{
		playerRegularRenderer.enabled = true;
		helmetRenderer.gameObject.SetActive(true);
		playerSkinnedRenderer.enabled = true;

		for (int i = 0; i < harpoonRenderers.Count; i++)
		{
			harpoonRenderers[i].enabled = true;
		}
	}

	private void HideMesh()
	{
		playerRegularRenderer.enabled = false;
		helmetRenderer.gameObject.SetActive(false);
		playerSkinnedRenderer.enabled = false;

		for (int i = 0; i < harpoonRenderers.Count; i++)
		{
			harpoonRenderers[i].enabled = false;
		}
	}

	private IEnumerator PlayerFlash()
	{
		rb.isKinematic = false;

		HideMesh();

		//harpoon.AttachHarpoon();
		harpoon.PauseCollisions();

		ResetRigidBody();

		float timer = 0f;

		while (timer < invincibilityTime)
		{
			HideMesh();
			yield return new WaitForSeconds(blinkTime);
			ShowMesh();
			yield return new WaitForSeconds(blinkTime);
			timer += blinkTime * 2;
		}

		ShowMesh();

		rb.isKinematic = false;

		harpoon.ResumeCollisions();

		isInvincible = false;
	}

	public void EnableController()
	{
		harpoon.enabled = true;
		controller.enabled = true;
	}

	public void DisableController(bool isEndOfRound)
	{
		harpoon.enabled = false;
		controller.enabled = false;

		rb.linearVelocity = Vector3.zero;
		rb.angularVelocity = Vector3.zero;

		if (isEndOfRound)
		{
			harpoon.ForcedReleasePlayer();
			harpoon.HarpoonReturn();
			harpoon.AttachHarpoon();

			harpoon.GetComponent<Rigidbody>().position = Vector3.zero;
			harpoon.GetComponent<Rigidbody>().rotation = Quaternion.identity;
		}
	}

	public void SetPlayerIndex(int newIndex)
	{
		playerIndex = newIndex;
	}

	public void SetPlayerColor(PlayerIndentification newKigndom)
	{
		playerKingdom = newKigndom;

		playerPrimaryColor = newKigndom.primaryColor;
		playerSecondaryColor = newKigndom.secondarycolor;
		lanceMaterial = newKigndom.lanceMaterial;

		playerSprite = newKigndom.playerSprite;

		playerRegularRenderer.materials[regularPrimaryColorIndex].color = playerPrimaryColor;
		playerRegularRenderer.materials[regularSecondaryColorIndex].color = playerSecondaryColor;

		helmetRenderer.materials[helmetPrimaryColorIndex].color = playerPrimaryColor;
		helmetRenderer.materials[helmetSecondaryColorIndex].color = playerSecondaryColor;

		playerSkinnedRenderer.materials[skinnedTeamColorMaterialIndex].color = playerPrimaryColor;

		playerCrowdTexture = playerKingdom.crowdTexture;

		foreach (MeshRenderer visual in harpoonRenderers)
		{
			visual.material = lanceMaterial;
		}
	}

	public void SetPlayerEmblem(Sprite newEmblem, Sprite newBox)
	{
		playerEmblem = newEmblem;
		playerScoreBox = newBox;
	}

	public void SetSpawnPos(Vector3 newSpawn)
	{
		spawnPos = newSpawn;
	}

	public void SetPlayerPoints(int newPoints)
	{
		playerPoints += newPoints;
	}

	public int GetPlayerIndex()
	{
		return playerIndex;
	}

	public Color GetPlayerPrimaryColor()
	{
		return playerPrimaryColor;
	}

	public Color GetPlayerSecondaryColor()
	{
		return playerSecondaryColor;
	}

	public Sprite GetPlayerEmblem()
	{
		return playerEmblem;
	}

	public Sprite GetPlayerScoreBox()
	{
		return playerScoreBox;
	}

	public Vector3 GetSpawnPos()
	{
		return spawnPos;
	}

	public int GetPlayerPoints()
	{
		return playerPoints;
	}

	public bool GetPlayerIsDead()
	{
		return isDead;
	}

	public Texture2D GetPlayerCrowdTexture()
	{
		return playerCrowdTexture;
	}

	public void IncreaseRoundKills()
	{
		playerRoundKills++;
	}

	public int GetPlayerRoundKills()
	{
		return playerRoundKills;
	}

	public void CalculateTotalKills()
	{
		playerTotalKills += playerRoundKills;

		Invoke(nameof(ResetRoundKills), 1f);
	}

	private void ResetRoundKills()
	{
		playerRoundKills = 0;
	}

	public int GetPlayerTotalKills()
	{
		return playerTotalKills;
	}

	public PartyHarpoon GetPartyHarpoon()
	{
		return harpoon;
	}

	public bool GetPlayerIsInvincible()
	{
		return isInvincible;
	}

	public PlayerIndentification GetKingdom()
	{
		return playerKingdom;
	}

	public bool GetWonRound()
	{
		return wonRound;
	}

	public void SetWonRound(bool value)
	{
		wonRound = value;
	}

	public SphereCollider GetPlayerHitbox()
	{
		return hitbox;
	}

	public PartyController GetPlayerController()
	{
		return controller;
	}

	public Sprite GetPlayerSprite()
	{
		return playerSprite;
	}
}