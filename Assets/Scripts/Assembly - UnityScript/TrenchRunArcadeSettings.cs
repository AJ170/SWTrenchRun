using Boo.Lang.Runtime;
using System;
using UnityEngine;

[Serializable]
public class TrenchRunArcadeSettings
{
	private static TrenchRunArcadeSettings _instance;

	public int startingTrenchRunArcadeSubLevel;

	private int currentTrenchRunArcadeSubLevel;

	public int score;

	public XWingSettings xWingSettings;

	public float startingXwingSpeed;

	public float currentXwingSpeed;

	public int xWingSpeedMultiplier;

	public int minXWingSpeedMultiplier;

	public int startingTrenchSectionCount;

	public int currentTrenchSectionCount;

	public int trenchSectionMultiplier;

	public int levelTransitionDistance;

	public int rollInDistance;

	public int cannonCount;

	public int cannonObstacleCount;

	public int obstacleCount;

	public int darthFrequency;

	public float darthTargetLockTime;

	public float darthTargetLockArea;

	public float cameraFarPlane;

	public TrenchRunArcadeSettings()
	{
		xWingSpeedMultiplier = 50;
		minXWingSpeedMultiplier = 5;
		startingTrenchSectionCount = 4;
		currentTrenchSectionCount = 4;
		trenchSectionMultiplier = 1;
		darthFrequency = 3;
		darthTargetLockTime = 0.5f;
		darthTargetLockArea = 100f;
		cameraFarPlane = 500f;
	}

	public static TrenchRunArcadeSettings getInstance()
	{
		if (RuntimeServices.EqualityOperator(_instance, null))
		{
			_instance = new TrenchRunArcadeSettings();
			_instance.initializeSettings();
		}
		return _instance;
	}

	public void initializeSettings()
	{
		xWingSettings = XWingSettings.getInstance();
		resetSubLevelCountToZero();
	}

	public void resetSubLevelCountToZero()
	{
		currentTrenchRunArcadeSubLevel = startingTrenchRunArcadeSubLevel;
	}

	public int getCurrentTrenchRunArcadeSubLevel()
	{
		return currentTrenchRunArcadeSubLevel;
	}

	public int getNextLevel()
	{
		checked
		{
			currentTrenchRunArcadeSubLevel++;
			UnityEngine.Debug.Log("GET NEXT SUB LEVEL: " + currentTrenchRunArcadeSubLevel);
			return currentTrenchRunArcadeSubLevel;
		}
	}

	public void setLevelDuration()
	{
		currentTrenchSectionCount = checked(startingTrenchSectionCount + trenchSectionMultiplier * (currentTrenchRunArcadeSubLevel - 1));
	}

	public float getCannonDistance()
	{
		return Mathf.Floor((float)currentTrenchSectionCount * 0.5f);
	}

	public float getObstacleDistance()
	{
		return Mathf.Ceil((float)currentTrenchSectionCount * 0.5f);
	}

	public void Main()
	{
	}
}
