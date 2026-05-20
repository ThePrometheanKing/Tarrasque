using UnityEngine;

public class PlayerLance : MonoBehaviour
{
	private PlayerData playerData;

	private void Awake()
	{
		playerData = GetComponentInParent<PlayerData>();
	}

	private void OnTriggerEnter(Collider other)
	{
		//if (other.gameObject.CompareTag("Player"))
		//{
		//    float damage = playerData.GetLanceCollisionDamage();
		//    Vector3 impactPoint = transform.parent.position;

		//    HorseController horseController = other.GetComponentInParent<HorseController>();
		//    if (horseController != null)
		//    {
		//        horseController.LanceToPlayerCollision(damage, impactPoint);
		//        return;
		//    }

		//    return;
		//}

		if (other.gameObject.CompareTag("Lance"))
		{
			Vector3 impactPoint = transform.parent.position;

			HorseController horseController = other.GetComponentInParent<HorseController>();
			if (horseController != null)
			{
				horseController.LanceToLanceCollision(impactPoint);
				return;
			}
		}
	}
}