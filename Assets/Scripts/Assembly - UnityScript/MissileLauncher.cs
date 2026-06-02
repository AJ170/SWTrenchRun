using Boo.Lang.Runtime;
using System;
using UnityEngine;

[Serializable]
public class MissileLauncher : MonoBehaviour
{
	public GameObject missile;

	public void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			Vector3 position = new Vector3(0f, 0.2f * -1f, 1f) * 10f;
			position = transform.TransformPoint(position);
			GameObject gameObject = UnityEngine.Object.Instantiate(missile, position, transform.rotation) as GameObject;
			Physics.IgnoreCollision((Collider)RuntimeServices.Coerce(gameObject.GetComponent<Collider>(), typeof(Collider)), (Collider)RuntimeServices.Coerce(GetComponent<Collider>(), typeof(Collider)));
		}
	}

	public void Main()
	{
	}
}
