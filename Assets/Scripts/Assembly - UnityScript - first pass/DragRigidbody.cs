using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class DragRigidbody : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class DragObject_00241 : GenericGenerator<object>
	{
		internal float _0024distance8;

		internal DragRigidbody _0024self_9;

		public DragObject_00241(float distance, DragRigidbody self_)
		{
			_0024distance8 = distance;
			_0024self_9 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024distance8, _0024self_9);
		}
	}

	public float spring;

	public float damper;

	public float drag;

	public float angularDrag;

	public float distance;

	public bool attachToCenterOfMass;

	private SpringJoint springJoint;

	public DragRigidbody()
	{
		spring = 50f;
		damper = 5f;
		drag = 10f;
		angularDrag = 5f;
		distance = 0.2f;
		attachToCenterOfMass = false;
	}

	public void Update()
	{
		if (!Input.GetMouseButtonDown(0))
		{
			return;
		}
		Camera camera = FindCamera();
		RaycastHit hitInfo = default(RaycastHit);
		if (Physics.Raycast(camera.ScreenPointToRay(UnityEngine.Input.mousePosition), out hitInfo, 100f) && (bool)hitInfo.rigidbody && !hitInfo.rigidbody.isKinematic)
		{
			if (!springJoint)
			{
				GameObject gameObject = new GameObject("Rigidbody dragger");
				object obj = gameObject.AddComponent(typeof(Rigidbody));
				springJoint = (SpringJoint)gameObject.AddComponent(typeof(SpringJoint));
			}
			springJoint.transform.position = hitInfo.point;
			if (attachToCenterOfMass)
			{
				Vector3 position = transform.TransformDirection(hitInfo.rigidbody.centerOfMass) + hitInfo.rigidbody.transform.position;
				position = springJoint.transform.InverseTransformPoint(position);
				springJoint.anchor = position;
			}
			else
			{
				springJoint.anchor = Vector3.zero;
			}
			springJoint.spring = spring;
			springJoint.damper = damper;
			springJoint.maxDistance = distance;
			springJoint.connectedBody = hitInfo.rigidbody;
			StartCoroutine("DragObject", hitInfo.distance);
		}
	}

	public IEnumerator DragObject(float distance)
	{
		return new DragObject_00241(distance, this).GetEnumerator();
	}

	public Camera FindCamera()
	{
		if ((bool)GetComponent<Camera>())
		{
			return GetComponent<Camera>();
		}
		return Camera.main;
		IL_001c:
		Camera result;
		return result;
	}

	public void Main()
	{
	}
}
