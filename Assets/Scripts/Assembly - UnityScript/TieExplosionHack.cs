using Boo.Lang.Runtime;
using System;
using System.Collections;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class TieExplosionHack : MonoBehaviour
{
	public void Start()
	{
		Invoke("RemoveChildColliders", 0.2f);
	}

	public void RemoveChildColliders()
	{
		object componentsInChildren = GetComponentsInChildren(typeof(Collider));
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(componentsInChildren);
		while (enumerator.MoveNext())
		{
			Collider collider = (Collider)RuntimeServices.Coerce(enumerator.Current, typeof(Collider));
			UnityEngine.Object.Destroy(collider);
			UnityRuntimeServices.Update(enumerator, collider);
		}
	}

	public void Main()
	{
	}
}
