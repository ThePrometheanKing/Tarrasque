using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIWorldPlayer : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI playerText;
	[SerializeField]
	private Image playerEmblem;
	[SerializeField]
	private float textInitialActiveTime;

	private Transform cameraTransform;

	private void Awake()
	{
		cameraTransform = Camera.main.transform;
	}

	private void Update()
	{
		transform.LookAt(cameraTransform);
	}

	public void SetPlayerText(string textIndex, Color playerColor, Sprite emblem)
	{
		//playerText.text = "P" + textIndex;
		//playerText.color = playerColor;
		playerEmblem.sprite = emblem;
		playerEmblem.enabled = true;

		Invoke(nameof(DeactivatePlayerText), textInitialActiveTime);
	}

	public void EnableBreakoutText()
	{
		playerText.text = "TAP A";
	}

	public void DisableBreakoutText()
	{
		DeactivatePlayerText();
	}

	private void DeactivatePlayerText()
	{
		//playerText.text = "";
		playerEmblem.enabled = false;
	}
}