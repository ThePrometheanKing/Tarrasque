using System.Collections;
using UnityEngine;

public class DestroyAfterEnable : MonoBehaviour
{
	[SerializeField]
	private float destroyDelay = 5f;

	public void StartDelayedDestroy()
	{
		StartCoroutine(DestroyAfterDelay());
	}

	private IEnumerator DestroyAfterDelay()
	{
		yield return new WaitForSeconds(destroyDelay);

		Destroy(gameObject);
	}
}