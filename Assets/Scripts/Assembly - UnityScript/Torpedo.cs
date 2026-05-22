using System;
using UnityEngine;

[Serializable]
public class Torpedo : MonoBehaviour
{
	public float rate;

	public float range;

	public bool shouldFly;

	public GameObject xwing;

	private Transform xwingTransform;

	public Torpedo()
	{
		rate = 200f;
		range = 1000f;
		shouldFly = false;
	}

	public void fireLaser()
	{
		xwingTransform = xwing.transform;
		shouldFly = true;
	}

	public void FixedUpdate()
	{
		if (shouldFly)
		{
			transform.Translate(0f, 0f, rate);
			Vector3 position = transform.position;
			float z = position.z;
			Vector3 position2 = xwingTransform.position;
			if (z - position2.z > range)
			{
				UnityEngine.Object.Destroy(gameObject);
			}
		}
	}

	public void Main()
	{
	}
}
