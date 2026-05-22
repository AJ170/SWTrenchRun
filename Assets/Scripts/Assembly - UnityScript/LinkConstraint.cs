using System;
using UnityEngine;

[Serializable]
public class LinkConstraint : MonoBehaviour
{
	public GameObject linkedParent;

	public bool constrainXPosition;

	public bool constrainYPosition;

	public bool constrainZPosition;

	public bool maintainLayers;

	private Vector3 tmpPosition;

	private Vector3 startingOffset;

	private XWingFlightControls xfc;

	public LinkConstraint()
	{
		maintainLayers = true;
	}

	public void Start()
	{
		xfc = XWingFlightControls.getInstance();
		startingOffset = transform.position - linkedParent.transform.position;
	}

	public void Update()
	{
		if (constrainXPosition)
		{
			Vector3 position = linkedParent.transform.position;
			float x = position.x + startingOffset.x;
			Vector3 position2 = transform.position;
			position2.x = x;
			Vector3 vector2 = transform.position = position2;
		}
		if (constrainYPosition)
		{
			Vector3 position3 = linkedParent.transform.position;
			float y = position3.y + startingOffset.y;
			Vector3 position4 = transform.position;
			position4.y = y;
			Vector3 vector4 = transform.position = position4;
		}
		if (constrainZPosition)
		{
			Vector3 position5 = linkedParent.transform.position;
			float z = position5.z + startingOffset.z;
			Vector3 position6 = transform.position;
			position6.z = z;
			Vector3 vector6 = transform.position = position6;
		}
		if (maintainLayers)
		{
			if (xfc.cockpitView)
			{
				gameObject.layer = 21;
			}
			else
			{
				gameObject.layer = 8;
			}
		}
	}

	public void Main()
	{
	}
}
