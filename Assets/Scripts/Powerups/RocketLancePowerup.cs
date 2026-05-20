using UnityEngine;

public class RocketLancePowerup : BasePowerup
{
	[Header("Movement")]
	[SerializeField]
	private float moveSpeed;
	[SerializeField]
	private int maxBounces;
	[SerializeField]
	private int currentBounces;

	[Header("Damage")]
	[SerializeField]
	private float damage;
	[SerializeField]
	private float explosionRadius;

	protected override void Update()
	{
		transform.position += transform.forward * moveSpeed * Time.deltaTime;
	}

	private void OnCollisionEnter(Collision collision)
	{
		if (collision.collider.CompareTag("Player"))
		{
			//Explode
			collision.collider.GetComponentInParent<HorseController>().TakeDamage(damage);
			Destroy(gameObject);
		}
		else
		{
			ReflectRocket(collision.contacts[0].normal);
		}
	}

	private void ReflectRocket(Vector3 collisionNormal)
	{
		if (currentBounces >= maxBounces)
		{
			//Explode

			Destroy(gameObject);
			return;
		}

		currentBounces++;

		transform.forward = Vector3.Reflect(transform.forward, collisionNormal);
	}
}