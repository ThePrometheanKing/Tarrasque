using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using TMPro;
using Unity.VisualScripting;

public class PlayerJoinDataUI : MonoBehaviour
{
	[Header("State")]
	public bool isAssigned;
	public Gamepad AssignedGamepad;

	[Header("UI")]
	[SerializeField] private Image buttonIcon;
	[SerializeField] private TextMeshProUGUI joinText;
	[SerializeField] private TextMeshProUGUI pressText;
	[SerializeField] private Image kingdomArtImage;
	[SerializeField] private Image emblemImage;

	[Header("Sprites")]
	[SerializeField] private Sprite emptyShield;

	[Header("Kingdom")]
	[SerializeField]
	private PlayerIndentification playerKingdom;

	private JoinEmblemShake joinShake;

	private Image backgroundShield;

	private void Awake()
	{
		backgroundShield = GetComponent<Image>();
		joinShake = GetComponent<JoinEmblemShake>();
	}

	private void Update()
	{
		if (isAssigned)
		{
			if (AssignedGamepad.buttonSouth.wasPressedThisFrame || AssignedGamepad.buttonEast.wasPressedThisFrame || AssignedGamepad.buttonWest.wasPressedThisFrame || AssignedGamepad.buttonNorth.wasPressedThisFrame)
			{
				//Vibrate
				joinShake.PlayShake();
			}
		}
	}

	public void SetPlayerData(string playerName, Gamepad newGamepad)
	{
		isAssigned = true;
		AssignedGamepad = newGamepad;

		backgroundShield.enabled = false;

		buttonIcon.gameObject.SetActive(false);
		joinText.gameObject.SetActive(false);
		pressText.gameObject.SetActive(false);
	}

	public void SetPlayerKingdom(PlayerIndentification newKingdom)
	{
		playerKingdom = newKingdom;

		if (kingdomArtImage != null)
		{
			kingdomArtImage.sprite = newKingdom.kingdomArt;
			kingdomArtImage.gameObject.SetActive(true);
		}

		if (emblemImage != null)
		{
			emblemImage.sprite = newKingdom.menuEmblem;
			emblemImage.gameObject.SetActive(true);
		}
	}

	public PlayerIndentification GetPlayerKingdom()
	{
		return playerKingdom;
	}

	public void PlayerLeft()
	{
		isAssigned = false;
		AssignedGamepad = null;

		backgroundShield.enabled = true;

		if (kingdomArtImage != null)
			kingdomArtImage.gameObject.SetActive(false);

		if (emblemImage != null)
		{
			emblemImage.sprite = emptyShield;
			emblemImage.gameObject.SetActive(false);
		}

		buttonIcon.gameObject.SetActive(true);
		joinText.gameObject.SetActive(true);
		pressText.gameObject.SetActive(true);
	}
}