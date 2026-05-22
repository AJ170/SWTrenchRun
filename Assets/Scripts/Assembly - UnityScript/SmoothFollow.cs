using System;
using UnityEngine;

[Serializable]
public class SmoothFollow : MonoBehaviour
{
	public Transform target;

	public float distance;

	public float height;

	public float heightDamping;

	public float rotationDamping;

	public SmoothFollow()
	{
		distance = 10f;
		height = 5f;
		heightDamping = 2f;
		rotationDamping = 3f;
	}

	public void LateUpdate()
	{
		if ((bool)target)
		{
			Vector3 eulerAngles = target.eulerAngles;
			float y = eulerAngles.y;
			Vector3 position = target.position;
			float to = position.y + height;
			Vector3 eulerAngles2 = transform.eulerAngles;
			float y2 = eulerAngles2.y;
			Vector3 position2 = transform.position;
			float y3 = position2.y;
			float deltaTime = Time.deltaTime;
			y2 = Mathf.LerpAngle(y2, y, rotationDamping * deltaTime);
			y3 = Mathf.Lerp(y3, to, heightDamping * deltaTime);
			Quaternion rotation = Quaternion.Euler(0f, y2, 0f);
			Vector3 position3 = target.position - rotation * Vector3.forward * distance;
			position3.y = y3;
			transform.position = position3;
			transform.LookAt(target);
		}
	}

	public void Main()
	{
	}
}
