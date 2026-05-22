using Boo.Lang.Runtime;
using System;
using UnityEngine;

[Serializable]
public class DogFightLevelSettings
{
	private static DogFightLevelSettings _instance;

	public int tieFighterCount;

	public float levelDuration;

	public XWingSettings xWingSettings;

	public float tieFighterSpeed;

	public Vector2 nextTieFighterTargetRange;

	public float tieFighterSensitivity;

	public int tieFighterNumberOfHitsToKill;

	public int tieFighterTargetingAngle;

	public float tieFiringAngle;

	public float tieFighterAggressiveness;

	public float cameraFarPlane;

	public DogFightLevelSettings()
	{
		xWingSettings = XWingSettings.getInstance();
		cameraFarPlane = 8500f;
	}

	public static DogFightLevelSettings getInstance()
	{
		if (RuntimeServices.EqualityOperator(_instance, null))
		{
			_instance = new DogFightLevelSettings();
		}
		return _instance;
	}

	public void Main()
	{
	}
}
