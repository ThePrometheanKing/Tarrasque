using System.Collections.Generic;
using UnityEngine;
using UnityEngine.VFX;
using UnityEngine.VFX.Utility;

public class CrowdColourManager : MonoBehaviour
{
	[Header("Crowd")]
	//[SerializeField]
	//private List<MeshRenderer> crowdRenderers = new List<MeshRenderer>();
	[SerializeField]
	private float crowdCheerDuration;
	[SerializeField]
	private float minCheerValue;
	[SerializeField]
	private float maxCheerValue;

	[Header("VFX")]
	[SerializeField]
	private List<VisualEffect> crowdVFXList = new List<VisualEffect>();

	[Header("Flags")]
	[SerializeField]
	private List<GameObject> flagList = new List<GameObject>();
	[SerializeField]
	private List<GameObject> flagCanvasList = new List<GameObject>();

	private List<PlayerData> playerDataList = new List<PlayerData>();

	public static CrowdColourManager Instance;

	private void Awake()
	{
		Instance = this;
	}

	private void Start()
	{
		foreach (GameObject flagCanvas in flagCanvasList)
		{
			flagCanvas.SetActive(false);
		}

		foreach (GameObject flag in flagList)
		{
			flag.SetActive(false);
		}
	}

	public void AddNewPlayerData(PlayerData newData)
	{
		playerDataList.Add(newData);
	}

	public void AssignRandomColors()
	{
		//for (int i = 0; i < crowdRenderers.Count; i++)
		//{
		//	var randColor = Random.Range(0, playerDataList.Count);
		//	crowdRenderers[i].materials[0].color = playerDataList[randColor].GetPlayerPrimaryColor();
		//	crowdRenderers[i].materials[1].color = playerDataList[randColor].GetPlayerSecondaryColor();
		//}

		SetDefaultVFXPercentage();

		for (int i = 0; i < playerDataList.Count; i++)
		{
			flagCanvasList[i].SetActive(true);
			flagList[i].SetActive(true);
			flagList[i].GetComponent<MeshRenderer>().materials[1].SetColor("_Color", playerDataList[i].GetPlayerPrimaryColor());
			flagList[i].transform.parent.GetComponentInChildren<UIPlayer>().SetPlayerData(playerDataList[i]);
		}

		ResetCrowdCheer();
	}

	private void SetDefaultVFXPercentage()
	{
		var basePercentage = 1 / playerDataList.Count;

		foreach (VisualEffect crowd in crowdVFXList)
		{
			crowd.SetFloat("Percent PLAYER 1", 0);
			crowd.SetFloat("Percent PLAYER 2", 0);
			crowd.SetFloat("Percent PLAYER 3", 0);
			crowd.SetFloat("Percent PLAYER 4", 0);
		}

		for (int i = 0; i < playerDataList.Count; i++)
		{
			string playerName = "Percent PLAYER " + (i + 1).ToString();
			string colorName = "Color Player " + (i + 1).ToString();
			string textureName = "Texture Player " + (i + 1).ToString();

			foreach (VisualEffect crowd in crowdVFXList)
			{
				crowd.SetFloat(playerName, basePercentage);
				crowd.SetVector4(colorName, playerDataList[i].GetPlayerPrimaryColor());
				crowd.SetTexture(textureName, playerDataList[i].GetPlayerCrowdTexture());
			}
		}
	}

	//public void UpdateCrowdColorsWithRenderer()
	//{
	//	int totalKills = 0;
	//	int assignedRenderers = 0;

	//	foreach (PlayerData playerData in playerDataList)
	//	{
	//		totalKills += playerData.GetPlayerRoundKills();
	//	}

	//	for (int i = 0; i < playerDataList.Count; i++)
	//	{
	//		float proportion = (float)playerDataList[i].GetPlayerRoundKills() / totalKills;
	//		int renderersBelongingToPlayer = Mathf.RoundToInt(crowdRenderers.Count * proportion);

	//		if (i == playerDataList.Count - 1)
	//		{
	//			//Last player should gain any remaining renderers
	//			renderersBelongingToPlayer = crowdRenderers.Count - assignedRenderers;
	//		}
	//		else
	//		{
	//			renderersBelongingToPlayer = Mathf.Min(renderersBelongingToPlayer, crowdRenderers.Count - assignedRenderers);
	//		}

	//		for (int j = 0; j < renderersBelongingToPlayer; j++)
	//		{
	//			int index = assignedRenderers + j;
	//			crowdRenderers[index].material.color = playerDataList[i].GetPlayerPrimaryColor();
	//		}

	//		assignedRenderers += renderersBelongingToPlayer;
	//	}
	//}

	public void UpdateCrowdColorsWithVFX()
	{
		int totalKills = 0;

		foreach (PlayerData playerData in playerDataList)
		{
			totalKills += playerData.GetPlayerRoundKills();
		}

		for (int i = 0; i < playerDataList.Count; i++)
		{
			if (totalKills == 0)
			{
				return;
			}

			float proportion = (float)playerDataList[i].GetPlayerRoundKills() / totalKills;

			foreach (VisualEffect crowd in crowdVFXList)
			{
				string currentName = "Percent PLAYER " + (i + 1).ToString();
				crowd.SetFloat(currentName, proportion);
			}
		}
	}

	public void CrowdCheer()
	{
		foreach (VisualEffect crowd in crowdVFXList)
		{
			crowd.SetFloat("Condition Goal", maxCheerValue);
		}

		for (int i = 0; i < playerDataList.Count; i++)
		{
			flagCanvasList[i].GetComponent<UIPlayer>().UpdateKillsText(playerDataList[i].GetPlayerRoundKills());
		}

		Invoke(nameof(ResetCrowdCheer), crowdCheerDuration);
	}

	private void ResetCrowdCheer()
	{
		foreach (VisualEffect crowd in crowdVFXList)
		{
			var randCheer = Random.Range(0.1f, minCheerValue);
			crowd.SetFloat("Condition Goal", randCheer);
		}
	}

	public void ResetFlags()
	{
		foreach (var canvas in flagCanvasList)
		{
			canvas.GetComponent<UIPlayer>().ResetText();
		}
	}
}