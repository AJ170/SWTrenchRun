using Boo.Lang.Runtime;
using System;
using System.Collections;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class CannonContainer
{
	public GameObject parent;

	public string name;

	public TrenchContainer assignedTrenchContainer;

	public ParticleEmitter emitter;

	public bool isFiring;

	public Transform emitterTransform;

	public UnityScript.Lang.Array cannonsList;

	public UnityScript.Lang.Array obstaclesList;

	private float trenchContainerLength;

	private int instanceID;

	public int totalObstacleCount;

	private UnityScript.Lang.Array distanceFactors;

	public CannonContainer()
	{
		isFiring = false;
		totalObstacleCount = 2;
		distanceFactors = new UnityScript.Lang.Array(0, 0.5f, 0.4f, 0.33f);
	}

	public void init(string p_name)
	{
		cannonsList = new UnityScript.Lang.Array();
		obstaclesList = new UnityScript.Lang.Array();
		trenchContainerLength = TrenchManager.getInstance().trenchContainerLength;
		name = p_name;
		parent = new GameObject();
		parent.name = name + "Parent";
		instanceID = Mathf.Abs(parent.GetInstanceID());
		emitter = SurfaceCannonEmitterController.getInstance().emitter;
		emitterTransform = emitter.transform;
	}

	public void addCannon(GameObject o)
	{
		o.layer = 17;
		o.transform.localScale = o.transform.localScale * 1.2f;
		Cannon value = (Cannon)o.GetComponentInChildren(typeof(Cannon));
		cannonsList.Push(value);
		o.transform.parent = parent.transform;
	}

	public void addObstacle(GameObject o)
	{
		o.layer = 12;
		Obstacle value = (Obstacle)o.GetComponent("Obstacle");
		obstaclesList.Push(value);
		o.transform.parent = parent.transform;
		float num = RuntimeServices.UnboxSingle(distanceFactors[totalObstacleCount]);
		float num2 = trenchContainerLength * num;
		float num3 = (float)obstaclesList.length * num2;
		float z = (totalObstacleCount != 1) ? (num3 - num2 * 0.5f) : num3;
		o.transform.Translate(0f, 0f, z);
	}

	public void finalizeContainer()
	{
		parent.layer = 17;
		setCannonPositions();
		resetForRollIn();
	}

	public void resetShootables(int state)
	{
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(cannonsList);
		while (enumerator.MoveNext())
		{
			Cannon cannon = (Cannon)RuntimeServices.Coerce(enumerator.Current, typeof(Cannon));
			if ((bool)cannon)
			{
				cannon.resetCannon();
				UnityRuntimeServices.Update(enumerator, cannon);
			}
		}
		IEnumerator enumerator2 = UnityRuntimeServices.GetEnumerator(obstaclesList);
		while (enumerator2.MoveNext())
		{
			Obstacle obstacle = (Obstacle)RuntimeServices.Coerce(enumerator2.Current, typeof(Obstacle));
			obstacle.enableColliders();
			UnityRuntimeServices.Update(enumerator2, obstacle);
			obstacle.resetObstacle();
			UnityRuntimeServices.Update(enumerator2, obstacle);
		}
	}

	public void resetForRollIn()
	{
		int num = -2000;
		Vector3 position = parent.transform.position;
		position.z = num;
		Vector3 vector2 = parent.transform.position = position;
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(obstaclesList);
		while (enumerator.MoveNext())
		{
			Obstacle obstacle = (Obstacle)RuntimeServices.Coerce(enumerator.Current, typeof(Obstacle));
			obstacle.disableColliders();
			UnityRuntimeServices.Update(enumerator, obstacle);
		}
	}

	private void setCannonPositions()
	{
		float num = default(float);
		int length = cannonsList.length;
		for (int i = 0; i < length; i = checked(i + 1))
		{
			Cannon cannon = (Cannon)RuntimeServices.Coerce(cannonsList[i], typeof(Cannon));
			num = UnityEngine.Random.Range(0, 6);
			float num2 = UnityEngine.Random.Range(0, 1);
			num = ((num2 != 0f) ? num : (num * -1f));
			switch (length)
			{
			case 1:
				cannon.transform.parent.transform.Translate(num * -1f, 0f, 0f);
				break;
			case 2:
				switch (i)
				{
				case 0:
					cannon.transform.parent.transform.Translate(num * -1f, 0f, trenchContainerLength * 0.4f);
					break;
				case 1:
					cannon.transform.parent.transform.Translate(num, 0f, trenchContainerLength * 0.75f);
					break;
				}
				break;
			case 3:
				switch (i)
				{
				case 0:
					cannon.transform.parent.transform.Translate(num * -1f, 0f, trenchContainerLength * 0.4f);
					break;
				case 1:
					cannon.transform.parent.transform.Translate(num, 0f, trenchContainerLength * 0.5f - 20f);
					break;
				default:
					cannon.transform.parent.transform.Translate(num, 0f, trenchContainerLength * 0.75f);
					break;
				}
				break;
			case 4:
				switch (i)
				{
				case 0:
					cannon.transform.parent.transform.Translate(num * -1f, 0f, trenchContainerLength * 0.25f);
					break;
				case 1:
					cannon.transform.parent.transform.Translate(num, 0f, trenchContainerLength * 0.5f - 20f);
					break;
				case 2:
					cannon.transform.parent.transform.Translate(num, 0f, trenchContainerLength * 0.5f);
					break;
				default:
					cannon.transform.parent.transform.Translate(num, 0f, trenchContainerLength * 0.75f);
					break;
				}
				break;
			}
			Cannon cannon2 = cannon;
			Vector3 localPosition = cannon.transform.localPosition;
			cannon2.originalX = localPosition.x;
		}
	}

	public void Main()
	{
	}
}
