using Boo.Lang.Runtime;
using System;
using System.Collections;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class CannonsManager : MonoBehaviour
{
	private static CannonsManager instance;

	public GameObject xwing;

	public GameObject floorCannon;

	public GameObject obstacle_0;

	public GameObject obstacle_1;

	public GameObject obstacle_2;

	public GameObject obstacle_3;

	public GameObject obstacle_4;

	public GameObject obstacle_5;

	public GameObject obstacle_6;

	private UnityScript.Lang.Array containersList;

	private UnityScript.Lang.Array typesList;

	private UnityScript.Lang.Array obstaclesList;

	private float trenchContainerLength;

	private Transform xwingTransform;

	private Transform containerParentTransform;

	private SettingsManager settingsManager;

	private int lastR;

	private CannonContainer currentContainer;

	private int randomIndex;

	private int lastRandomIndex;

	private CannonContainer cannonContainer;

	private Transform cannonContainerTransform;

	private bool canUseContainer;

	public CannonsManager()
	{
		lastR = 0;
		randomIndex = 0;
		lastRandomIndex = 0;
		canUseContainer = true;
	}

	public static CannonsManager getInstance()
	{
		if (!instance)
		{
			instance = (CannonsManager)UnityEngine.Object.FindObjectOfType(typeof(CannonsManager));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active CannonsManager script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void createCannons()
	{
		settingsManager = SettingsManager.getInstance();
		trenchContainerLength = TrenchManager.getInstance().trenchContainerLength;
		xwingTransform = xwing.transform;
		containersList = new UnityScript.Lang.Array();
		typesList = new UnityScript.Lang.Array();
		obstaclesList = new UnityScript.Lang.Array();
		obstaclesList.Push(obstacle_0);
		obstaclesList.Push(obstacle_1);
		obstaclesList.Push(obstacle_4);
		obstaclesList.Push(obstacle_5);
		obstaclesList.Push(obstacle_6);
		typesList.Push(floorCannon);
		checked
		{
			int num = (settingsManager.cannonsLevelSettings.cannonCount == 1) ? 1 : (settingsManager.cannonsLevelSettings.cannonCount - 1);
			int cannonCount = settingsManager.cannonsLevelSettings.cannonCount;
			int num2 = cannonCount;
			for (int i = 0; i < 8; i++)
			{
				CannonContainer cannonContainer = new CannonContainer();
				cannonContainer.init("CannonContainer" + i.ToString());
				createCannonsCache(cannonContainer, num2);
				num2 = ((num2 != cannonCount) ? cannonCount : num);
			}
		}
	}

	public void deleteAllObjects()
	{
		if (containersList == null || containersList.length == 0)
		{
			return;
		}
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(containersList);
		while (enumerator.MoveNext())
		{
			CannonContainer cannonContainer = (CannonContainer)RuntimeServices.Coerce(enumerator.Current, typeof(CannonContainer));
			if (cannonContainer.cannonsList.length > 0)
			{
				IEnumerator enumerator2 = UnityRuntimeServices.GetEnumerator(cannonContainer.cannonsList);
				UnityRuntimeServices.Update(enumerator, cannonContainer);
				while (enumerator2.MoveNext())
				{
					Cannon cannon = (Cannon)RuntimeServices.Coerce(enumerator2.Current, typeof(Cannon));
					UnityEngine.Object.Destroy(cannon);
					UnityRuntimeServices.Update(enumerator2, cannon);
				}
			}
			if (cannonContainer.obstaclesList.length > 0)
			{
				IEnumerator enumerator3 = UnityRuntimeServices.GetEnumerator(cannonContainer.obstaclesList);
				UnityRuntimeServices.Update(enumerator, cannonContainer);
				while (enumerator3.MoveNext())
				{
					Obstacle obstacle = (Obstacle)RuntimeServices.Coerce(enumerator3.Current, typeof(Obstacle));
					UnityEngine.Object.Destroy(obstacle);
					UnityRuntimeServices.Update(enumerator3, obstacle);
				}
			}
		}
	}

	private void createCannonsCache(CannonContainer container, int cannonCount)
	{
		GameObject gameObject = null;
		checked
		{
			for (int i = 0; i < cannonCount; i++)
			{
				int num = 0;
				if (typesList.length > 1)
				{
					for (num = Mathf.RoundToInt(UnityEngine.Random.Range(0, typesList.length)); num == lastR; num = Mathf.RoundToInt(UnityEngine.Random.Range(0, typesList.length)))
					{
					}
					lastR = num;
				}
				gameObject = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)RuntimeServices.Coerce(typesList[num], typeof(UnityEngine.Object)), new Vector3(0f, -13f, 0f), Quaternion.identity);
				container.addCannon(gameObject);
			}
			for (int i = 0; i < 2; i++)
			{
				int num = 0;
				if (obstaclesList.length > 1)
				{
					for (num = Mathf.RoundToInt(UnityEngine.Random.Range(0, obstaclesList.length)); num == lastR; num = Mathf.RoundToInt(UnityEngine.Random.Range(0, obstaclesList.length)))
					{
					}
					lastR = num;
				}
				gameObject = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)RuntimeServices.Coerce(obstaclesList[num], typeof(UnityEngine.Object)), new Vector3(0f, 0f, 0f), Quaternion.identity);
				container.addObstacle(gameObject);
			}
			container.finalizeContainer();
			containersList.Push(container);
		}
	}

	public void doUpdate()
	{
		if (currentContainer != null)
		{
			currentContainer.isFiring = false;
			currentContainer = null;
		}
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(containersList);
		while (enumerator.MoveNext())
		{
			CannonContainer cannonContainer = (CannonContainer)RuntimeServices.Coerce(enumerator.Current, typeof(CannonContainer));
			if (!(cannonContainer.assignedTrenchContainer == null) && cannonContainer.assignedTrenchContainer == TrenchManager.getInstance().currentTrenchContainer)
			{
				currentContainer = cannonContainer;
				UnityRuntimeServices.Update(enumerator, cannonContainer);
			}
		}
	}

	public void resetForRollIn()
	{
		if (containersList == null || containersList.length == 0)
		{
			return;
		}
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(containersList);
		while (enumerator.MoveNext())
		{
			CannonContainer cannonContainer = (CannonContainer)RuntimeServices.Coerce(enumerator.Current, typeof(CannonContainer));
			if ((bool)TrenchManager.getInstance().currentTrenchContainer)
			{
				Vector3 position = cannonContainer.parent.transform.position;
				float z = position.z;
				Vector3 position2 = TrenchManager.getInstance().currentTrenchContainer.transform.position;
				if (z < position2.z)
				{
					cannonContainer.resetForRollIn();
					UnityRuntimeServices.Update(enumerator, cannonContainer);
				}
			}
		}
	}

	public void handleTrenchSectionMove(TrenchSectionMoveEvent e)
	{
		if (containersList != null && containersList.length != 0)
		{
			randomIndex = Mathf.RoundToInt(UnityEngine.Random.Range(0, containersList.length));
			cannonContainer = (CannonContainer)RuntimeServices.Coerce(containersList[randomIndex], typeof(CannonContainer));
			cannonContainerTransform = cannonContainer.parent.transform;
			Vector3 position = cannonContainerTransform.position;
			float z = position.z;
			Vector3 position2 = xwingTransform.position;
			canUseContainer = (z < position2.z - trenchContainerLength);
			while (randomIndex == lastRandomIndex || !canUseContainer)
			{
				randomIndex = Mathf.RoundToInt(UnityEngine.Random.Range(0, containersList.length));
				cannonContainer = (CannonContainer)RuntimeServices.Coerce(containersList[randomIndex], typeof(CannonContainer));
				cannonContainerTransform = cannonContainer.parent.transform;
				Vector3 position3 = cannonContainerTransform.position;
				float z2 = position3.z;
				Vector3 position4 = xwingTransform.position;
				canUseContainer = (z2 < position4.z - trenchContainerLength);
			}
			lastRandomIndex = randomIndex;
			e.trenchContainer.currentCannonContainer = cannonContainer;
			cannonContainer.assignedTrenchContainer = e.trenchContainer;
			Vector3 position5 = e.trench.transform.position;
			float z3 = position5.z;
			Vector3 position6 = cannonContainerTransform.position;
			position6.z = z3;
			Vector3 vector2 = cannonContainerTransform.position = position6;
			cannonContainer.resetShootables(e.trenchContainer.assignedState);
			doUpdate();
		}
	}

	public void Main()
	{
	}
}
