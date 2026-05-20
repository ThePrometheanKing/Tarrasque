using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIPlayer : MonoBehaviour
{
	[SerializeField] private TextMeshProUGUI killsText;
	[SerializeField] private Image emblemImage;

	private PlayerData playerData;

	public void SetPlayerData(PlayerData newData)
	{
		playerData = newData;

		emblemImage.sprite = playerData.GetPlayerEmblem();

		killsText.color = playerData.GetPlayerSecondaryColor();
		killsText.text = playerData.GetPlayerRoundKills().ToString("F0");
	}

	public void UpdateKillsText(int value)
	{
		killsText.text = value.ToString();
	}

	public void ResetText()
	{
		killsText.text = "0";
	}

	public int GetPlayerIndex()
	{
		return playerData.GetPlayerIndex();
	}
}