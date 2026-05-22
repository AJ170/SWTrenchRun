using System;
using UnityEngine;

[Serializable]
public class OnDisableExplosion : MonoBehaviour
{
	public GameObject explosion;

	public void OnDisable()
	{
		UnityEngine.Object.Instantiate(explosion, transform.position, transform.rotation);
	}

	public void Main()
	{
	}
}
