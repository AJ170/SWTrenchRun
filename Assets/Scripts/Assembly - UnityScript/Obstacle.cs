using Boo.Lang.Runtime;
using System;
using System.Collections;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class Obstacle : MonoBehaviour
{
	public float difficulty;

	public bool shootable;

	public int hitsToDestroy;

	public float originalX;

	public GameObject colliders;

	public float median;

	public bool lowerIsMore;

	public Transform thisTransform;

	public bool hasBeenCheckedForXwing;

	public bool doubleScore;

	private int hitCount;

	private GameObject explosion_0;

	private GameObject explosion_1;

	private UnityScript.Lang.Array cols;

	public Obstacle()
	{
		difficulty = 0f;
		shootable = false;
		hitsToDestroy = 4;
		hasBeenCheckedForXwing = false;
		doubleScore = false;
		hitCount = 0;
	}

	public void Start()
	{
		GameObject explosionLarge = ExplosionManager.getInstance().explosionLarge;
		turnOffTriggers();
		thisTransform = transform;
	}

	private void turnOffTriggers()
	{
		if (!colliders)
		{
			return;
		}
		colliders.layer = 12;
		cols = gameObject.GetComponentsInChildren(typeof(Collider));
		if (cols.length != 0)
		{
			IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(cols);
			while (enumerator.MoveNext())
			{
				Collider collider = (Collider)RuntimeServices.Coerce(enumerator.Current, typeof(Collider));
				collider.isTrigger = true;
				UnityRuntimeServices.Update(enumerator, collider);
				collider.gameObject.layer = 12;
				UnityRuntimeServices.Update(enumerator, collider);
			}
		}
	}

	public void enableColliders()
	{
		if ((bool)colliders)
		{
			colliders.active = true;
			colliders.SetActiveRecursively(state: true);
		}
	}

	public void disableColliders()
	{
		if ((bool)colliders)
		{
			colliders.SetActiveRecursively(state: false);
		}
	}

	public void resetObstacle()
	{
		resetHitCount();
		showObstacle();
		hasBeenCheckedForXwing = false;
	}

	public void resetHitCount()
	{
		hitCount = 0;
	}

	public void showObstacle()
	{
		float x = originalX;
		Vector3 localPosition = transform.localPosition;
		localPosition.x = x;
		Vector3 vector2 = transform.localPosition = localPosition;
	}

	public void hideObstacle()
	{
		Vector3 localPosition = transform.localPosition;
		originalX = localPosition.x;
		float x = originalX - 50f;
		Vector3 localPosition2 = transform.localPosition;
		localPosition2.x = x;
		Vector3 vector2 = transform.localPosition = localPosition2;
		if ((bool)colliders)
		{
			colliders.SetActiveRecursively(state: false);
		}
	}

	public void increaseHitCount()
	{
		checked
		{
			hitCount++;
			if (hitCount >= hitsToDestroy)
			{
				explosion_0 = ExplosionManager.getInstance().getDetonator(0.75f);
				explosion_0.transform.position = transform.position;
				hideObstacle();
			}
		}
	}

	public void OnParticleCollision(GameObject obj)
	{
		increaseHitCount();
	}

	public void OnTriggerEnter(Collider collider)
	{
		UnityEngine.Debug.Log("OBSTACLE HIT: " + collider.gameObject.name);
		if (collider.gameObject.name == "Xwing")
		{
			hideObstacle();
		}
	}

	public void Main()
	{
	}
}
