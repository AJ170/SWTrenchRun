using Boo.Lang.Runtime;
using System;
using UnityEngine;

[Serializable]
public class DogFightArcadeSettings
{
	private static DogFightArcadeSettings _instance = null;

	public int startingDogFightArcadeSubLevel;

	private int currentDogFightArcadeSubLevel;

	public int score;

	public int tieFighterCount;

	public float maxLevelDuration;

	public float minLevelDuration;

	public int maxTieFighterCount;

	public int minTieFighterCount;

	public float minNextTieFighterTargetRangeX;

	public float minNextTieFighterTargetRangeY;

	public float maxTieFighterTargetingAngle;

	public float minTieFighterTargetingAngle;

	public float currentTieFighterTargetingAngle;

	public XWingSettings xWingSettings;

	public float startingXwingSpeed;

	public float currentXwingSpeed;

	public float tieFighterSpeed;

	public Vector2 nextTieFighterTargetRange;

	public float tieFighterSensitivity;

	public int tieFighterNumberOfHitsToKill;

	public int tieFighterTargetingAngle;

	public int tieFighterAggressiveness;

	public int tieFighterCountMultiplier;

	public float tieFighterSpeedMultiplier;

	public float nextTieFighterTargetRangeMultiplier;

	public float tieFighterSensitivityMultiplier;

	public float tieFighterTargetingAngleMultiplier;

	public float cameraFarPlane;

	public float dogFightTimeMultiplier;

	public int darthFrequency;

	public DogFightArcadeSettings()
	{
		startingDogFightArcadeSubLevel = 0;
		maxLevelDuration = 5f;
		minLevelDuration = 4f;
		maxTieFighterCount = 24;
		minTieFighterCount = 1;
		minNextTieFighterTargetRangeX = 0.1f;
		minNextTieFighterTargetRangeY = 1.5f;
		maxTieFighterTargetingAngle = 130f;
		minTieFighterTargetingAngle = 30f;
		darthFrequency = 3;
	}

	public static DogFightArcadeSettings getInstance()
	{
		if (RuntimeServices.EqualityOperator(_instance, null))
		{
			_instance = new DogFightArcadeSettings();
			_instance.initializeSettings();
		}
		return _instance;
	}

	private void initializeSettings()
	{
		xWingSettings = XWingSettings.getInstance();
		cameraFarPlane = 5000f;
		resetSubLevelCountToZero();
	}

	public void resetSubLevelCountToZero()
	{
		currentDogFightArcadeSubLevel = startingDogFightArcadeSubLevel;
	}

	public int getCurrentDogFightArcadeSubLevel()
	{
		return currentDogFightArcadeSubLevel;
	}

	public int getNextLevel()
	{
		checked
		{
			currentDogFightArcadeSubLevel++;
			UnityEngine.Debug.Log("GET NEXT SUB LEVEL: " + currentDogFightArcadeSubLevel);
			return currentDogFightArcadeSubLevel;
		}
	}

	public float getLevelDuration()
	{
		float value = maxLevelDuration - (float)currentDogFightArcadeSubLevel * dogFightTimeMultiplier;
		return Mathf.Clamp(value, minLevelDuration, maxLevelDuration);
	}

	public void Main()
	{
	}
}
