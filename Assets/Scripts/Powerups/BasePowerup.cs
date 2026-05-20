using UnityEngine;

public class BasePowerup : MonoBehaviour
{
	[SerializeField]
	protected GameObject playerCaster;

	protected virtual void Awake()
	{
	}

	protected virtual void Start()
	{
	}

	protected virtual void Update()
	{
	}

	public void AssignPlayer(GameObject newCaster)
	{
		playerCaster = newCaster;
	}
}