using UnityEngine;

public class HitData
{
	public float mua;

	public float mub;

	public Vector3 pa;

	public Vector3 pb;

	public Transform hitTarget;

	public Vector3 hitTarget2;

	public HitData(Transform t1)
	{
		pa = default(Vector3);
		pb = default(Vector3);
		hitTarget = t1;
	}
}
