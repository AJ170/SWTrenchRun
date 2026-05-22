using Boo.Lang.Runtime;
using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class Panel
{
	public UnityScript.Lang.Array panelList;

	public GameObject parent;

	public UnityScript.Lang.Array panelArray;

	public int panelSide;

	public int lastR;

	public Panel(int side)
	{
		panelList = new UnityScript.Lang.Array();
		parent = new GameObject();
		panelArray = new UnityScript.Lang.Array();
		panelSide = 0;
		lastR = 0;
		panelSide = side;
		switch (side)
		{
		case 0:
			panelArray = TrenchManager_original.getInstance().bottomAry;
			break;
		case 1:
			panelArray = TrenchManager_original.getInstance().leftAry;
			break;
		case 2:
			panelArray = TrenchManager_original.getInstance().rightAry;
			break;
		}
		createChildPanels();
	}

	public void createChildPanels()
	{
		int num;
		for (num = Mathf.RoundToInt(UnityEngine.Random.Range(0, panelArray.length)); num == lastR; num = Mathf.RoundToInt(UnityEngine.Random.Range(0, panelArray.length)))
		{
		}
		lastR = num;
		GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate((UnityEngine.Object)RuntimeServices.Coerce(panelArray[num], typeof(UnityEngine.Object)), new Vector3(0f, 0f, 0f), Quaternion.identity);
		panelList.push(gameObject);
		setScale(gameObject.transform);
		gameObject.transform.parent = parent.transform;
	}

	public Transform getTransform()
	{
		return parent.transform;
	}

	public void setScale(Transform obj)
	{
		double num = 1.0;
		float x = (panelSide != 0) ? 1.5f : 2.3f;
		Vector3 localScale = obj.localScale;
		localScale.x = x;
		Vector3 vector2 = obj.localScale = localScale;
		float y = (panelSide != 0) ? 1.5f : 2.3f;
		Vector3 localScale2 = obj.localScale;
		localScale2.y = y;
		Vector3 vector4 = obj.localScale = localScale2;
		double num2 = (panelSide != 0) ? num : 2.4000000953674316;
		Vector3 localScale3 = obj.localScale;
		localScale3.z = (float)num2;
		Vector3 vector6 = obj.localScale = localScale3;
	}
}
