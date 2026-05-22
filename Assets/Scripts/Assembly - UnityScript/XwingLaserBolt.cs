using System;
using UnityEngine;

[Serializable]
public class XwingLaserBolt : MonoBehaviour
{
	private GameObject xwing;

	public void Start()
	{
		xwing = XWingFlightControls.getInstance().transform.gameObject;
	}

	public void Main()
	{
	}
}
