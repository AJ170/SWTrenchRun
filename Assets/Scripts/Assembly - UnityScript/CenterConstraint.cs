using System;
using UnityEngine;

[Serializable]
public class CenterConstraint : MonoBehaviour
{
	public GameObject linkedParent;

	public bool constrainXPosition;

	public bool constrainYPosition;

	public bool constrainZPosition;

	public bool constrainXRotation;

	public bool constrainYRotation;

	public bool constrainZRotation;

	public float positionSensitivity;

	private Transform thisTransform;

	private Transform thatTransform;

	private XWingFlightControls xfc;

	public CenterConstraint()
	{
		positionSensitivity = 0.35f;
	}

	public void Start()
	{
		xfc = XWingFlightControls.getInstance();
		thisTransform = transform;
		thatTransform = linkedParent.transform;
	}

	public void Update()
	{
		if (constrainXPosition)
		{
			Vector3 position = thisTransform.position;
			float x = position.x;
			Vector3 position2 = thatTransform.position;
			float x2 = Mathf.Lerp(x, position2.x, positionSensitivity);
			Vector3 position3 = thisTransform.position;
			position3.x = x2;
			Vector3 vector2 = thisTransform.position = position3;
		}
		if (constrainYPosition)
		{
			Vector3 position4 = thisTransform.position;
			float y = position4.y;
			Vector3 position5 = thatTransform.position;
			float y2 = Mathf.Lerp(y, position5.y, positionSensitivity);
			Vector3 position6 = thisTransform.position;
			position6.y = y2;
			Vector3 vector4 = thisTransform.position = position6;
		}
		if (constrainZPosition)
		{
			Vector3 position7 = thisTransform.position;
			float z = position7.z;
			Vector3 position8 = thatTransform.position;
			float z2 = Mathf.Lerp(z, position8.z, positionSensitivity);
			Vector3 position9 = thisTransform.position;
			position9.z = z2;
			Vector3 vector6 = thisTransform.position = position9;
		}
		if (constrainXRotation)
		{
			Vector3 eulerAngles = thatTransform.eulerAngles;
			float x3 = eulerAngles.x;
			Vector3 eulerAngles2 = thisTransform.eulerAngles;
			eulerAngles2.x = x3;
			Vector3 vector8 = thisTransform.eulerAngles = eulerAngles2;
		}
		if (constrainYRotation)
		{
			Vector3 eulerAngles3 = thatTransform.eulerAngles;
			float y3 = eulerAngles3.y;
			Vector3 eulerAngles4 = thisTransform.eulerAngles;
			eulerAngles4.y = y3;
			Vector3 vector10 = thisTransform.eulerAngles = eulerAngles4;
		}
		if (constrainZRotation)
		{
			Vector3 eulerAngles5 = thatTransform.eulerAngles;
			float z3 = eulerAngles5.z;
			Vector3 eulerAngles6 = thisTransform.eulerAngles;
			eulerAngles6.z = z3;
			Vector3 vector12 = thisTransform.eulerAngles = eulerAngles6;
		}
		if (xfc.cockpitView)
		{
			gameObject.layer = 21;
		}
		else
		{
			gameObject.layer = 8;
		}
	}

	public void Main()
	{
	}
}
