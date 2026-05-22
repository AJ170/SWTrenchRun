using System;
using UnityEngine;

[Serializable]
public class ChaseCamera : MonoBehaviour
{
	public GameObject xwing;

	public float chaseDistance;

	public float chaseHeight;

	public float lookEase;

	public float chaseEase;

	private Transform xwingTransform;

	private GameObject dummy;

	private Transform dummyTransform;

	public ChaseCamera()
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
		dummyTransform.position = xwingTransform.position;
		dummyTransform.rotation = xwingTransform.rotation;
		dummyTransform.Translate(0f, chaseHeight, chaseDistance * -1f);
		Vector3 position = dummyTransform.position;
		position.x *= lookEase;
		position.y *= lookEase;
		Vector3 position2 = dummyTransform.position;
		position.z = position2.z;
		transform.position = Vector3.Lerp(transform.position, position, chaseEase * Time.deltaTime);
	}

	public void Main()
	{
	}
}
