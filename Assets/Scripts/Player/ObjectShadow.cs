using UnityEngine;

public class ObjectShadow : MonoBehaviour
{
	[SerializeField]
	private GameObject shawdowQuad;
	[SerializeField]
	private LayerMask whatIsGround;
	[SerializeField]
	private float offset = 0.1f;

	private void Update()
	{
		RaycastHit hit;
		Physics.Raycast(transform.position, Vector3.down, out hit, Mathf.Infinity, whatIsGround);
		{
			shawdowQuad.transform.position = hit.point + new Vector3(0, offset, 0);
			shawdowQuad.transform.rotation = Quaternion.Euler(new Vector3(90f, 0f, 0f));
		}
	}
}