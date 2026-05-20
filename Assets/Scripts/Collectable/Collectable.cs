using UnityEngine;

public class Collectable : MonoBehaviour
{
	[SerializeField]
	private GameObject powerup;

	public GameObject PowerupCollected()
	{
		return powerup;
	}

	public void SetPowerUp(GameObject newPowerup)
	{
		powerup = newPowerup;
	}
}