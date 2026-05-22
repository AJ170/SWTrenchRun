using System;
using UnityEngine;

[Serializable]
public class SkyboxFollow : MonoBehaviour
{
	public GameObject skyBoxTarget;

	private Transform skbTransform;

	private Transform thisTransform;

	public void Start()
	{
		thisTransform = transform;
		skbTransform = skyBoxTarget.transform;
	}

	public void LateUpdate()
	{
		updateRotation();
	}

	public void updateRotation()
	{
		thisTransform.position = skbTransform.position;
	}

	public void Main()
	{
	}
}
