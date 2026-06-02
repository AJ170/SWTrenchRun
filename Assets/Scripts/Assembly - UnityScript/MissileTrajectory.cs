using Boo.Lang.Runtime;
using System;
using UnityEngine;

[Serializable]
public class MissileTrajectory : MonoBehaviour
{
	public GameObject explosion;

	public void FixedUpdate()
	{
		GetComponent<Rigidbody>().AddForce(transform.TransformDirection(Vector3.forward) * 200f);
	}

	public void OnCollisionEnter(Collision collision)
	{
		ContactPoint contactPoint = collision.contacts[0];
		UnityEngine.Object.Instantiate(explosion, contactPoint.point + contactPoint.normal * 5f, Quaternion.identity);
		if (RuntimeServices.EqualityOperator(RuntimeServices.GetProperty(collision.gameObject, "tag"), "enemy"))
		{
			UnityEngine.Object.Destroy((UnityEngine.Object)RuntimeServices.Coerce(collision.gameObject, typeof(UnityEngine.Object)));
		}
		UnityEngine.Object.Destroy(gameObject);
	}

	public void Main()
	{
	}
}
