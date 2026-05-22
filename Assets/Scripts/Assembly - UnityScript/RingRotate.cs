using System;
using UnityEngine;

[Serializable]
public class RingRotate : MonoBehaviour
{
	public float rotateSpeed;

	public RingRotate()
	{
		rotateSpeed = 5f;
	}

	public void Update()
	{
		transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime);
	}

	public void Main()
	{
	}
}
