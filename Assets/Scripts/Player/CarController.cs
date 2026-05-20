using UnityEngine;
using System.Collections.Generic;
using System;
using UnityEngine.InputSystem;

public class CarController : MonoBehaviour
{
	[SerializeField]
	private List<Transform> tireTransforms = new List<Transform>();

	[Header("Center of mass")]
	[SerializeField]
	private float centerOffset;

	[Header("Suspension")]
	[SerializeField]
	private float suspensionRestDir;
	[SerializeField]
	private float springStrength;
	[SerializeField]
	private float springDamper;

	[Header("Steering")]
	[SerializeField, Range(0, 1)]
	private float tireGripFactor;
	[SerializeField]
	private float tireMass;

	[Header("Acceleration")]
	[SerializeField]
	private float accelerationSpeed;
	[SerializeField]
	private float maxSpeed = 10f;
	[SerializeField]
	private float breakSpeed;
	[SerializeField]
	private float rotateSpeed;

	private Vector2 moveInput;
	private Vector3 moveInputDirection;

	private Rigidbody rb;

	private void Awake()
	{
		rb = GetComponent<Rigidbody>();
	}

	private void FixedUpdate()
	{
		transform.Rotate(0, moveInput.x * rotateSpeed * Time.fixedDeltaTime, 0);

		for (int i = 0; i < tireTransforms.Count; i++)
		{
			CalculateSuspension(tireTransforms[i]);

			if (i < 2)
			{
				//CalculateSteering(tireTransforms[i]);
			}

			Debug.DrawRay(tireTransforms[i].position, tireTransforms[i].forward * rb.GetPointVelocity(tireTransforms[i].position).magnitude, Color.blue);
		}

		rb.linearVelocity = Vector3.Lerp(rb.linearVelocity, Vector3.zero, breakSpeed * Time.fixedDeltaTime);
	}

	public void Move(InputAction.CallbackContext context)
	{
		moveInput = context.ReadValue<Vector2>();
		moveInputDirection = new Vector3(moveInput.x, 0, moveInput.y);
	}

	public void Accelerate(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			for (int i = 0; i < 2; i++)
			{
				CalculateAcceleration(tireTransforms[i]);
			}
		}
	}

	private void CalculateSuspension(Transform tire)
	{
		Vector3 rayPosition = new Vector3(tire.position.x, transform.position.y, tire.position.z);
		RaycastHit hit;

		if (Physics.Raycast(rayPosition, Vector3.down, out hit, suspensionRestDir))
		{
			Vector3 springDirection = tire.up;
			Vector3 tireWorldVelocity = rb.GetPointVelocity(tire.position);

			float offset = suspensionRestDir - hit.distance;

			float velocity = Vector3.Dot(springDirection, tireWorldVelocity);

			float force = (offset * springStrength) - (velocity * springDamper);

			rb.AddForceAtPosition(springDirection * force, tire.position);

			Debug.DrawRay(tire.position, springDirection * force, Color.green);
		}
	}

	private void CalculateSteering(Transform tire)
	{
		Vector3 steeringDirection = tire.right;

		Vector3 tireWorldVelocity = rb.GetPointVelocity(tire.position);

		float steeringVelocity = Vector3.Dot(steeringDirection, tireWorldVelocity);

		Debug.Log(steeringVelocity);

		float desiredVelocityChange = -steeringVelocity * tireGripFactor;

		float desiredAcceleration = desiredVelocityChange / Time.fixedDeltaTime;

		rb.AddForceAtPosition(-steeringDirection * tireMass * desiredAcceleration, tire.position);

		Debug.DrawRay(tire.position, -steeringDirection * tireMass * desiredAcceleration, Color.red);
	}

	private void CalculateAcceleration(Transform tire)
	{
		Vector3 accelerationDir = tire.forward;

		float carSpeed = Vector3.Dot(transform.forward, rb.linearVelocity);

		float normalizedSpeed = Mathf.Clamp01(Mathf.Abs(carSpeed) / maxSpeed);

		//Vector3 forewardWithRight = accelerationDir + (transform.right * moveInput.x);

		rb.AddForceAtPosition(accelerationDir * accelerationSpeed, tire.position);
	}

	private void OnDrawGizmos()
	{
		if (tireTransforms.Count > 0)
		{
			for (int i = 0; i < tireTransforms.Count; i++)
			{
				Transform t = tireTransforms[i];
				//Debug.DrawRay(t.position, t.up, Color.green);
				//Debug.DrawRay(t.position, t.forward, Color.blue);
				//Debug.DrawRay(t.position, t.right, Color.red);
			}
		}

		Gizmos.color = Color.magenta;
		Gizmos.DrawWireCube(transform.position + new Vector3(0, centerOffset, 0), new Vector3(1f, 0.1f, 1f));
	}
}