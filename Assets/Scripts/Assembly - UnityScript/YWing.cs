using System;
using UnityEngine;

[Serializable]
public class YWing : MonoBehaviour
{
	public int hitsToDestroy;

	public int hitCount;

	public bool isDead;

	private GameObject explosion;

	private Transform thisTransform;

	private XwingManager xm;

	public YWing()
	{
		hitsToDestroy = 3;
		hitCount = 0;
		isDead = false;
	}

	public void Start()
	{
		thisTransform = transform;
		if ((bool)YWingManager.getInstance())
		{
			YWingManager.getInstance().addYwing(this);
		}
		isDead = false;
		xm = XwingManager.getInstance();
	}

	public void updateHitCount()
	{
		checked
		{
			if (!xm.debugMode)
			{
				UnityEngine.Debug.Log("Y-WING HIT");
				hitCount++;
				if (hitCount == hitsToDestroy)
				{
					die();
					return;
				}
				explosion = ExplosionManager.getInstance().getDetonator(0.7f);
				explosion.transform.position = thisTransform.position;
			}
		}
	}

	private void die()
	{
		isDead = true;
		explosion = ExplosionManager.getInstance().getDetonator(0.7f);
		explosion.transform.position = thisTransform.position;
		YWingManager.getInstance().removeYWing(this);
		GetComponent<Renderer>().enabled = false;
	}

	public void Main()
	{
	}
}
