using Boo.Lang.Runtime;
using System;
using UnityEngine;

[Serializable]
public class DarthVaderChaseLevelSettings : TrenchRunLevelSettings
{
	private static DarthVaderChaseLevelSettings _instance;

	public Vector3 darthPositionSensitivity;

	public float darthTargetLockTime;

	public float darthTargetLockArea;

	public DarthVaderChaseLevelSettings()
	{
		darthPositionSensitivity = Vector3.zero;
		darthTargetLockTime = 0.5f;
		darthTargetLockArea = 100f;
		cameraFarPlane = 500f;
	}

	public new static DarthVaderChaseLevelSettings getInstance()
	{
		if (RuntimeServices.EqualityOperator(_instance, null))
		{
			_instance = new DarthVaderChaseLevelSettings();
		}
		return _instance;
	}

	public override void Main()
	{
	}
}
