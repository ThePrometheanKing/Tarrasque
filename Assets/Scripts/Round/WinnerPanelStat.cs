using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WinnerPanelStat : MonoBehaviour
{
	[SerializeField]
	private Image playerEmblem;
	[SerializeField]
	private Image bgImage;
	[SerializeField]
	private TextMeshProUGUI totalKillText;

	[SerializeField]
	private List<Sprite> possibleBG = new List<Sprite>();

	[HideInInspector]
	public PlayerData playerData;

	public void DisplayStats(PlayerData newData, int position)
	{
		playerData = newData;

		playerEmblem.sprite = playerData.GetPlayerEmblem();

		bgImage.sprite = possibleBG[position];

		totalKillText.text = "Total Kills " + playerData.GetPlayerTotalKills();
	}
}