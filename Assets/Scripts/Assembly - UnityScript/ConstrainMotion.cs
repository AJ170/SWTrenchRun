using System;
using UnityEngine;

[Serializable]
[AddComponentMenu("Physics/Constrain Motion")]
public class ConstrainMotion : MonoBehaviour
{
	public bool xMotion;

	public bool yMotion;

	public bool zMotion;

	public ConstrainMotion()
	{
		xMotion = true;
		yMotion = true;
		zMotion = true;
	}

	public void FixedUpdate()
	{
		Vector3 a = transform.InverseTransformDirection(GetComponent<Rigidbody>().velocity);
		if (!xMotion)
		{
			a.x = 0f;
		}
		if (!yMotion)
		{
			a.y = 0f;
		}
		if (!zMotion)
		{
			a.z = 0f;
		}
		GetComponent<Rigidbody>().AddRelativeForce(-a, ForceMode.VelocityChange);
	}

	public void Main()
	{
	}
}
