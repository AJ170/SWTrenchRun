using UnityEngine;

public class Controller : MonoBehaviour
{
	public float targetVelo = 300f;

	private void Start()
	{
	}

	private void FixedUpdate()
	{
		Rigidbody rigidbody = GetComponent<Rigidbody>();
		Vector3 force = new Vector3(0f, 0f, targetVelo);
		rigidbody.AddRelativeForce(force);
	}

	private void Update()
	{
	}
}
