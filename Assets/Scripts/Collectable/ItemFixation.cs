using UnityEngine;

public class ItemFixation : MonoBehaviour
{
	[SerializeField]
	private GameObject itemIcon;
	[SerializeField]
	private LayerMask whatIsGround;

	private void LateUpdate()
	{
		transform.LookAt(Camera.main.transform);
	}
}