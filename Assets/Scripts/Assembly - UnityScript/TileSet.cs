using Boo.Lang.Runtime;
using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class TileSet
{
	public Transform left;

	public Transform right;

	public Transform bottom;

	public GameObject parent;

	public GameObject obstacle;

	public int id;

	public float distanceMultiplier;

	public int lastR;

	public UnityScript.Lang.Array directionList;

	public TileSet(Transform lft, Transform rgt, Transform bot, int i, Transform leftParent, Transform rightParent)
	{
		parent = new GameObject();
		distanceMultiplier = 1.5f;
		lastR = 0;
		directionList = new UnityScript.Lang.Array(0, 90, 180, 270);
		left = lft;
		right = rgt;
		bottom = bot;
		left.parent = leftParent;
		right.parent = rightParent;
		bottom.parent = leftParent;
		setIndex(i);
	}

	public Transform getTransform()
	{
		return parent.transform;
	}

	public void setObstacle(GameObject obs)
	{
		obstacle = obs;
		obstacle.transform.rotation = Quaternion.Euler(0f, 180f, 0f);
	}

	public void setIndex(int i)
	{
		id = i;
		Vector3 lossyScale = left.lossyScale;
		float z = lossyScale.x * distanceMultiplier * (float)id;
		Vector3 position = left.position;
		position.z = z;
		Vector3 vector2 = left.position = position;
		Vector3 lossyScale2 = bottom.lossyScale;
		float z2 = lossyScale2.x * distanceMultiplier * (float)id;
		Vector3 position2 = bottom.position;
		position2.z = z2;
		Vector3 vector4 = bottom.position = position2;
		Vector3 lossyScale3 = right.lossyScale;
		float z3 = lossyScale3.x * distanceMultiplier * (float)id;
		Vector3 position3 = right.position;
		position3.z = z3;
		Vector3 vector6 = right.position = position3;
		if ((bool)obstacle)
		{
			Vector3 localScale = obstacle.transform.localScale;
			float z4 = localScale.x * 0.9f * (float)id;
			Vector3 position4 = obstacle.transform.position;
			position4.z = z4;
			Vector3 vector8 = obstacle.transform.position = position4;
		}
		randomize();
	}

	public void randomize()
	{
		left.rotation = Quaternion.Euler(0f, 90f, 0f);
		int num;
		for (num = Mathf.RoundToInt(UnityEngine.Random.Range(0, 4)); num == lastR; num = Mathf.RoundToInt(UnityEngine.Random.Range(0, 4)))
		{
		}
		lastR = num;
		int num2 = RuntimeServices.UnboxInt32(directionList[num]);
		bottom.rotation = Quaternion.Euler(270f, num2, 0f);
		right.rotation = Quaternion.Euler(0f, -90f, 0f);
	}
}
