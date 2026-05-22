using System;
using UnityEngine;

[Serializable]
public class ChaseCam : MonoBehaviour
{
	public GameObject xwing;

	public float chaseDistance;

	public float chaseHeight;

	public float lookEase;

	public float chaseEase;

	private Transform xwingTransform;

	private GameObject dummy;

	private Transform dummyTransform;

	public ChaseCam()
	{
		chaseDistance = 350f;
		chaseHeight = 1f;
		lookEase = 10f;
		chaseEase = 100f;
	}

	public void Start()
	{
		xwingTransform = xwing.transform;
		dummy = new GameObject();
		dummyTransform = dummy.transform;
	}

	public void FixedUpdate()
	{
		Vector3 position = xwingTransform.position;
		transform.position = Vector3.Lerp(transform.position, position, chaseEase * Time.deltaTime);
		Vector3 position2 = xwing.transform.position;
		float z = position2.z - chaseDistance;
		Vector3 position3 = transform.position;
		position3.z = z;
		Vector3 vector2 = transform.position = position3;
		Vector3 forward = xwing.transform.position - transform.position;
		forward.x /= lookEase;
		forward.y /= lookEase;
		transform.rotation = Quaternion.LookRotation(forward);
	}

	public void Main()
	{
	}
}
