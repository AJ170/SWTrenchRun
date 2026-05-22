using Boo.Lang.Runtime;
using System;
using UnityEngine;

[Serializable]
public class ExhaustPortLevelSettings : TrenchRunLevelSettings
{
	private static ExhaustPortLevelSettings _instance;

	public float exhaustPortDistanceMultiplier;

	public Vector3 exhaustPortBoxColliderSize;

	public Vector3 exhaustPortBoxColliderPosition;

	public ExhaustPortLevelSettings()
	{
		exhaustPortBoxColliderSize = Vector3.zero;
		exhaustPortBoxColliderPosition = Vector3.zero;
		cameraFarPlane = 1000f;
	}

	public new static ExhaustPortLevelSettings getInstance()
	{
		if (RuntimeServices.EqualityOperator(_instance, null))
		{
			_instance = new ExhaustPortLevelSettings();
		}
		return _instance;
	}

	public override void Main()
	{
	}
}
