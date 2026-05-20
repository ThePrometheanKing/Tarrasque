using System.Collections.Generic;
using UnityEngine;

public class UIManager : MonoBehaviour
{
	[SerializeField] private GameObject playerObjectUI;
	[SerializeField] private GameObject playerObjectContainer;

	public static UIManager Instance;

	private List<UIPlayer> playerListUI = new List<UIPlayer>();

	private void Awake()
	{
		Instance = this;
	}

	public void AddPlayerElementUI(PlayerData newPlayerData, int index)
	{
		var temp = Instantiate(playerObjectUI, playerObjectContainer.transform).GetComponent<UIPlayer>();

		temp.SetPlayerData(newPlayerData);

		playerListUI.Add(temp);
	}

	public void UpdatePlayerElementUI(int playerIndex, int value)
	{
		foreach (UIPlayer ui in playerListUI)
		{
			if (ui.GetPlayerIndex() == playerIndex)
			{
				ui.UpdateKillsText(value);
			}
		}
	}
}