using Boo.Lang.Runtime;
using System;
using UnityEngine;

[Serializable]
public class XWingSettings
{
	private static XWingSettings _instance;

	public float maxSpeed;

	public float minSpeed;

	public float cameraChaseDistance;

	public float cockpitChaseDistance;

	public float darthChaseDistance;

	public float trenchSensitivity;

	public float freeFlightSensitivity;

	public int livesCount;

	public int shieldHitCount;

	public XWingSettings()
	{
		maxSpeed = 1500f;
		minSpeed = 1100f;
		livesCount = 3;
		shieldHitCount = 5;
	}

	public static XWingSettings getInstance()
	{
		if (RuntimeServices.EqualityOperator(_instance, null))
		{
			_instance = new XWingSettings();
		}
		return _instance;
	}

	public float getFieldOfView()
	{
		if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE || GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			return 40f;
		}
		return 55f;
		IL_003b:
		float result;
		return result;
	}

	public void setSpeed(float speed)
	{
		maxSpeed = speed;
		if (Time.fixedDeltaTime == 0.04f)
		{
			maxSpeed *= 0.7f;
		}
		if (SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT || SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT_ARCADE || GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			maxSpeed *= 0.825f;
		}
		minSpeed = maxSpeed * 0.5f;
	}

	public void updateChaseCamSettings()
	{
		cameraChaseDistance = maxSpeed * 0.001f * -1f * 1.5f;
		cockpitChaseDistance = maxSpeed * 0.001f;
		darthChaseDistance = cameraChaseDistance;
		UnityEngine.Debug.Log("================== update chase cam: " + cameraChaseDistance + ", " + cockpitChaseDistance);
	}

	public void Main()
	{
	}
}
