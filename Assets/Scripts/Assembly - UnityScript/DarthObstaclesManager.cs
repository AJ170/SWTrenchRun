using Boo.Lang.Runtime;
using System;
using System.Collections;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class DarthObstaclesManager : MonoBehaviour
{
	private static DarthObstaclesManager instance;

	public GameObject xwing;

	public GameObject explosion;

	public GameObject floorCannon;

	public GameObject obs0;

	public GameObject obs1;

	public GameObject obs2;

	public GameObject obs3;

	public GameObject obs4;

	public GameObject obs5;

	public GameObject obs6;

	public GameObject obs7;

	public GameObject obs8;

	public GameObject obs9;

	public GameObject obs10;

	public GameObject obs11;

	public GameObject obs12;

	public GameObject obs13;

	public GameObject obs14;

	public GameObject obs15;

	private UnityScript.Lang.Array obstacleList;

	private UnityScript.Lang.Array oContainerList;

	private float trenchContainerLength;

	private int lastR;

	private ObstacleContainer currentContainer;

	public DarthObstaclesManager()
	{
		lastR = 0;
	}

	public static DarthObstaclesManager getInstance()
	{
		if (!instance)
		{
			instance = (DarthObstaclesManager)UnityEngine.Object.FindObjectOfType(typeof(DarthObstaclesManager));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active DarthObstaclesManager script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void createObstacles()
	{
		trenchContainerLength = TrenchManager.getInstance().trenchContainerLength;
		obstacleList = new UnityScript.Lang.Array();
		obstacleList.Push(obs0);
		obstacleList.Push(obs1);
		obstacleList.Push(obs6);
		obstacleList.Push(obs7);
		obstacleList.Push(obs10);
		obstacleList.Push(obs13);
		oContainerList = new UnityScript.Lang.Array();
		int obstacleCount = SettingsManager.getInstance().obstacleLevelSettings.obstacleCount;
		checked
		{
			int num = (obstacleCount == 1) ? 1 : (obstacleCount - 1);
			int num2 = obstacleCount;
			int num3 = num2;
			for (int i = 0; i < 8; i++)
			{
				ObstacleContainer container = new ObstacleContainer("obstacleContainer_" + i.ToString(), num3, floorCannon);
				createObstaclesCache(container, num3);
				num3 = ((num3 != num2) ? num2 : num);
			}
		}
	}

	public void deleteAllObjects()
	{
		if (oContainerList == null || oContainerList.length == 0)
		{
			return;
		}
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(oContainerList);
		while (enumerator.MoveNext())
		{
			ObstacleContainer obstacleContainer = (ObstacleContainer)RuntimeServices.Coerce(enumerator.Current, typeof(ObstacleContainer));
			if (obstacleContainer.cannonsList.length > 0)
			{
				IEnumerator enumerator2 = UnityRuntimeServices.GetEnumerator(obstacleContainer.cannonsList);
				UnityRuntimeServices.Update(enumerator, obstacleContainer);
				while (enumerator2.MoveNext())
				{
					Cannon cannon = (Cannon)RuntimeServices.Coerce(enumerator2.Current, typeof(Cannon));
					UnityEngine.Object.Destroy(cannon);
					UnityRuntimeServices.Update(enumerator2, cannon);
				}
			}
			if (obstacleContainer.obstacles.length > 0)
			{
				IEnumerator enumerator3 = UnityRuntimeServices.GetEnumerator(obstacleContainer.obstacles);
				UnityRuntimeServices.Update(enumerator, obstacleContainer);
				while (enumerator3.MoveNext())
				{
					Obstacle obstacle = (Obstacle)RuntimeServices.Coerce(enumerator3.Current, typeof(Obstacle));
					UnityEngine.Object.Destroy(obstacle);
					UnityRuntimeServices.Update(enumerator3, obstacle);
				}
			}
		}
	}

	public void createObstaclesCache(ObstacleContainer container, int obstacleCount)
	{
		container.init();
		for (int i = 0; i < obstacleCount; i = checked(i + 1))
		{
			int num;
			for (num = Mathf.RoundToInt(UnityEngine.Random.Range(0, obstacleList.length)); num == lastR; num = Mathf.RoundToInt(UnityEngine.Random.Range(0, obstacleList.length)))
			{
			}
			lastR = num;
			GameObject o = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)RuntimeServices.Coerce(obstacleList[num], typeof(UnityEngine.Object)), new Vector3(0f, 0f, 0f), Quaternion.identity);
			container.addObstacle(o);
		}
		container.finalizeContainer();
		oContainerList.Push(container);
	}

	public void resetForRollIn()
	{
		if (oContainerList == null || oContainerList.length == 0)
		{
			return;
		}
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(oContainerList);
		while (enumerator.MoveNext())
		{
			ObstacleContainer obstacleContainer = (ObstacleContainer)RuntimeServices.Coerce(enumerator.Current, typeof(ObstacleContainer));
			if ((bool)TrenchManager.getInstance().currentTrenchContainer)
			{
				Vector3 position = obstacleContainer.parent.transform.position;
				float z = position.z;
				Vector3 position2 = TrenchManager.getInstance().currentTrenchContainer.transform.position;
				if (z < position2.z)
				{
					obstacleContainer.resetForRollIn();
					UnityRuntimeServices.Update(enumerator, obstacleContainer);
				}
			}
		}
	}

	public void doUpdate()
	{
		if (currentContainer != null)
		{
			currentContainer.stopCannons();
			currentContainer = null;
		}
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(oContainerList);
		while (enumerator.MoveNext())
		{
			ObstacleContainer obstacleContainer = (ObstacleContainer)RuntimeServices.Coerce(enumerator.Current, typeof(ObstacleContainer));
			if (!(obstacleContainer.assignedTrenchContainer == null) && obstacleContainer.assignedTrenchContainer == TrenchManager.getInstance().currentTrenchContainer)
			{
				obstacleContainer.startCannons();
				UnityRuntimeServices.Update(enumerator, obstacleContainer);
				currentContainer = obstacleContainer;
				UnityRuntimeServices.Update(enumerator, obstacleContainer);
			}
		}
	}

	public void handleTrenchSectionMove(TrenchSectionMoveEvent e)
	{
		UnityEngine.Debug.Log("**************** DOM handleTrenchSectionMove - oContainerList null? " + RuntimeServices.EqualityOperator(oContainerList, null));
		if (oContainerList == null)
		{
			UnityEngine.Debug.Log("**************** DOM handleTrenchSectionMove - oContainerList.length: " + oContainerList.length);
		}
		if (oContainerList != null && oContainerList.length != 0)
		{
			int num = Mathf.RoundToInt(UnityEngine.Random.Range(0, oContainerList.length));
			ObstacleContainer obstacleContainer = (ObstacleContainer)RuntimeServices.Coerce(oContainerList[num], typeof(ObstacleContainer));
			Vector3 position = obstacleContainer.parent.transform.position;
			float z = position.z;
			Vector3 position2 = xwing.transform.position;
			bool flag = z < position2.z - trenchContainerLength;
			while (num == lastR || !flag)
			{
				num = Mathf.RoundToInt(UnityEngine.Random.Range(0, oContainerList.length));
				obstacleContainer = (ObstacleContainer)RuntimeServices.Coerce(oContainerList[num], typeof(ObstacleContainer));
				Vector3 position3 = obstacleContainer.parent.transform.position;
				float z2 = position3.z;
				Vector3 position4 = xwing.transform.position;
				flag = (z2 < position4.z - trenchContainerLength);
			}
			lastR = num;
			e.trenchContainer.currentObstacleContainer = obstacleContainer;
			obstacleContainer.assignedTrenchContainer = e.trenchContainer;
			Vector3 position5 = e.trench.transform.position;
			float z3 = position5.z;
			Vector3 position6 = obstacleContainer.parent.transform.position;
			position6.z = z3;
			Vector3 vector2 = obstacleContainer.parent.transform.position = position6;
			UnityEngine.Debug.Log("\t**************** DOM handleTrenchSectionMove - should call resetShootables");
			obstacleContainer.resetShootables();
			doUpdate();
		}
	}

	public void Main()
	{
	}
}
