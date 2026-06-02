using Boo.Lang.Runtime;
using System;
using System.Collections;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class ObstacleContainer
{
	public string name;

	public UnityScript.Lang.Array obstacles;

	public GameObject parent;

	public GameObject obstaclesParent;

	public GameObject cannonsParent;

	public GameObject nonShootablesContainer;

	public GameObject shootablesContainer;

	public TrenchContainer assignedTrenchContainer;

	private float trenchContainerLength;

	private UnityScript.Lang.Array shootablesList;

	public UnityScript.Lang.Array cannonsList;

	private GameObject floorCannon;

	private int totalObstacleCount;

	private int instanceID;

	public UnityScript.Lang.Array distanceFactors;

	public UnityScript.Lang.Array cannonCounts;

	public ObstacleContainer(string p_name, int p_totalObstacleCount, GameObject p_floorCannon)
	{
		distanceFactors = new UnityScript.Lang.Array(0, 0.5f, 0.4f, 0.33f);
		cannonCounts = new UnityScript.Lang.Array(0, 1, 1, 1);
		name = p_name;
		floorCannon = p_floorCannon;
		totalObstacleCount = p_totalObstacleCount;
		trenchContainerLength = TrenchManager.getInstance().trenchContainerLength;
		shootablesList = new UnityScript.Lang.Array();
		cannonsList = new UnityScript.Lang.Array();
	}

	public void init()
	{
		obstacles = new UnityScript.Lang.Array();
		parent = new GameObject();
		parent.name = name + "Parent";
		instanceID = Mathf.Abs(parent.GetInstanceID());
		obstaclesParent = new GameObject();
		obstaclesParent.name = name + "ObstaclesParent";
		obstaclesParent.transform.parent = parent.transform;
		cannonsParent = new GameObject();
		cannonsParent.name = name + "CannonsParent";
		cannonsParent.transform.parent = parent.transform;
		nonShootablesContainer = new GameObject();
		nonShootablesContainer.name = name + "nonShootablesContainer";
		shootablesContainer = new GameObject();
		shootablesContainer.name = name + "shootablesContainer";
	}

	public void addObstacle(GameObject o)
	{
		Obstacle obstacle = (Obstacle)o.GetComponent("Obstacle");
		obstacles.Push(obstacle);
		o.layer = 12;
		if (obstacle != null && obstacle.shootable)
		{
			o.transform.parent = shootablesContainer.transform;
			shootablesList.Push(obstacle);
		}
		else
		{
			o.transform.parent = nonShootablesContainer.transform;
		}
		float num = RuntimeServices.UnboxSingle(distanceFactors[totalObstacleCount]);
		float num2 = trenchContainerLength * num;
		float num3 = (float)obstacles.length * num2;
		float z = (totalObstacleCount != 1) ? (num3 - num2 * 0.5f) : num3;
		o.transform.Translate(0f, 0f, z);
	}

	public void startCannons()
	{
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(cannonsList);
		while (enumerator.MoveNext())
		{
			Cannon cannon = (Cannon)RuntimeServices.Coerce(enumerator.Current, typeof(Cannon));
		}
	}

	public void stopCannons()
	{
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(cannonsList);
		while (enumerator.MoveNext())
		{
			Cannon cannon = (Cannon)RuntimeServices.Coerce(enumerator.Current, typeof(Cannon));
		}
	}

	public void resetShootables()
	{
		int num = 0;
		Vector3 position = obstaclesParent.transform.position;
		position.x = num;
		Vector3 vector2 = obstaclesParent.transform.position = position;
		UnityEngine.Debug.Log("\t\t**************** DOM handleTrenchSectionMove - resetShootables called - " + cannonsList.length);
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(cannonsList);
		while (enumerator.MoveNext())
		{
			Cannon cannon = (Cannon)RuntimeServices.Coerce(enumerator.Current, typeof(Cannon));
			if ((bool)cannon)
			{
				UnityEngine.Debug.Log("\t\t\t**************** DOM handleTrenchSectionMove - cannon exists, call reset");
				cannon.resetCannon();
				UnityRuntimeServices.Update(enumerator, cannon);
			}
		}
		IEnumerator enumerator2 = UnityRuntimeServices.GetEnumerator(obstacles);
		while (enumerator2.MoveNext())
		{
			Obstacle obstacle = (Obstacle)RuntimeServices.Coerce(enumerator2.Current, typeof(Obstacle));
			obstacle.enableColliders();
			UnityRuntimeServices.Update(enumerator2, obstacle);
		}
		IEnumerator enumerator3 = UnityRuntimeServices.GetEnumerator(obstacles);
		while (enumerator3.MoveNext())
		{
			Obstacle obstacle2 = (Obstacle)RuntimeServices.Coerce(enumerator3.Current, typeof(Obstacle));
			obstacle2.resetObstacle();
			UnityRuntimeServices.Update(enumerator3, obstacle2);
		}
	}

	public void setupLevel()
	{
		int currentLevel = GameLevels.currentLevel;
		if (currentLevel == GameLevels.DOG_FIGHT)
		{
			return;
		}
		if (currentLevel == GameLevels.CANNONS)
		{
			int num = -50;
			Vector3 position = obstaclesParent.transform.position;
			position.x = num;
			Vector3 vector2 = obstaclesParent.transform.position = position;
			IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(cannonsList);
			while (enumerator.MoveNext())
			{
				Cannon cannon = (Cannon)RuntimeServices.Coerce(enumerator.Current, typeof(Cannon));
				cannon.hideCannon();
				UnityRuntimeServices.Update(enumerator, cannon);
			}
		}
		else if (currentLevel == GameLevels.OBSTACLES)
		{
			int num2 = 0;
			Vector3 position2 = obstaclesParent.transform.position;
			position2.x = num2;
			Vector3 vector4 = obstaclesParent.transform.position = position2;
			IEnumerator enumerator2 = UnityRuntimeServices.GetEnumerator(cannonsList);
			while (enumerator2.MoveNext())
			{
				Cannon cannon2 = (Cannon)RuntimeServices.Coerce(enumerator2.Current, typeof(Cannon));
				cannon2.showCannon();
				UnityRuntimeServices.Update(enumerator2, cannon2);
			}
		}
		else if (currentLevel != GameLevels.DARTH_VADER_CHASE && currentLevel != GameLevels.EXHAUST_PORT)
		{
		}
	}

	public void resetForRollIn()
	{
		int num = -2000;
		Vector3 position = parent.transform.position;
		position.z = num;
		Vector3 vector2 = parent.transform.position = position;
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(obstacles);
		while (enumerator.MoveNext())
		{
			Obstacle obstacle = (Obstacle)RuntimeServices.Coerce(enumerator.Current, typeof(Obstacle));
			obstacle.disableColliders();
			UnityRuntimeServices.Update(enumerator, obstacle);
		}
	}

	public void finalizeContainer()
	{
		nonShootablesContainer.AddComponent<CombineChildren>();
		createCannons();
		nonShootablesContainer.transform.parent = obstaclesParent.transform;
		shootablesContainer.transform.parent = obstaclesParent.transform;
		nonShootablesContainer.layer = 12;
		shootablesContainer.layer = 12;
		parent.layer = 12;
		setupLevel();
		resetForRollIn();
	}

	public void createCannons()
	{
		if (totalObstacleCount < 0)
		{
			return;
		}
		float num = RuntimeServices.UnboxSingle(cannonCounts[totalObstacleCount]);
		int num2 = default(int);
		for (int i = 0; (float)i < num; i = checked(i + 1))
		{
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(floorCannon, new Vector3(0f, -13f, 0f), Quaternion.identity);
			gameObject.transform.parent = cannonsParent.transform;
			gameObject.layer = 17;
			Cannon cannon = (Cannon)gameObject.GetComponentInChildren(typeof(Cannon));
			cannonsList.Push(cannon);
			num2 = UnityEngine.Random.Range(0, 6);
			num2 = ((UnityEngine.Random.Range(0, 2) != 0) ? num2 : checked(num2 * -1));
			float num3 = num;
			if (num3 == 1f)
			{
				gameObject.transform.Translate(num2, 0f, 0f);
			}
			else if (num3 == 2f)
			{
				switch (i)
				{
				case 0:
					gameObject.transform.Translate(num2 * -1, 0f, trenchContainerLength * 0.25f);
					break;
				case 1:
					gameObject.transform.Translate(num2, 0f, trenchContainerLength * 0.75f);
					break;
				}
			}
			else if (num3 == 3f)
			{
				switch (i)
				{
				case 0:
					gameObject.transform.Translate(num2 * -1, 0f, trenchContainerLength * 0.25f);
					break;
				case 1:
					gameObject.transform.Translate(num2, 0f, trenchContainerLength * 0.5f - 20f);
					break;
				default:
					gameObject.transform.Translate(num2, 0f, trenchContainerLength * 0.75f);
					break;
				}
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
