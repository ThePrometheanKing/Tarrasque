using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndOfRoundPlayerStat : MonoBehaviour
{
	[SerializeField]
	private Image playerEmblem;
	[SerializeField]
	private TextMeshProUGUI totalKillText;
	[SerializeField]
	private TextMeshProUGUI roundKillText;
	[SerializeField]
	private TextMeshProUGUI pointText;
	[SerializeField]
	private Image panelBG;
	[SerializeField]
	private GameObject winnerVFX;
	[HideInInspector]
	public PlayerData playerData;

	public void DisplayStats(PlayerData newData)
	{
		playerData = newData;

		playerEmblem.sprite = playerData.GetPlayerEmblem();
		roundKillText.text = "Round Kills " + playerData.GetPlayerRoundKills();
		totalKillText.text = "Total Kills " + playerData.GetPlayerTotalKills();
		pointText.text = "Points " + playerData.GetPlayerPoints() + "/" + RoundManager.Instance.GetMaxPoints();
		panelBG.color = playerData.GetPlayerPrimaryColor();

		DisableVFX();
	}

	public void EnableVFX()
	{
		winnerVFX.SetActive(true);
	}

	public void DisableVFX()
	{
		winnerVFX.SetActive(false);
	}
}