using System;
using UnityEngine;

[Serializable]
public class HitData
{
	public float mua;

	public float mub;

	public Vector3 pa;

	public Vector3 pb;

	public Transform hitTarget;

	public Rigidbody rigidBody;

	public Renderer renderer;

	public bool hasHit;

	public Vector3 hitTarget2;

	public TieFighter tie;

	public float headRate;

	public HitData(TieFighter t1, float speed)
	{
		tie = t1;
		pa = default(Vector3);
		pb = default(Vector3);
		hitTarget = t1.gameObject.transform;
		rigidBody = t1.gameObject.GetComponent<Rigidbody>();
		renderer = t1.gameObject.GetComponent<Renderer>();
		hasHit = false;
	}

	public void update(double rate)
	{
		if ((bool)hitTarget)
		{
			hitTarget2 = hitTarget.forward * (float)rate + hitTarget.position;
		}
	}
}
