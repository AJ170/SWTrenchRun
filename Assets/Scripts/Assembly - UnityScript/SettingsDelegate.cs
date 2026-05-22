using System;
using UnityEngine;

[Serializable]
public class SettingsDelegate
{
	public static int gameLevel = GameLevels.EXHAUST_PORT;

	public static int difficulty = DifficultySettings.HARD;

	public static bool demoMode = true;

	public static bool lite_version = false;

	public static bool invert_pitch = false;

	public static float screenWidth = 810f;

	public static float screenHeight = 540f;

	public bool getPrefs()
	{
		if (lite_version)
		{
			gameLevel = GameLevels.CANNONS;
		}
		UnityEngine.Debug.Log("Settings Delegate: Getting Prefs: " + gameLevel);
		if (Application.isEditor || demoMode)
		{
			SettingsService.getInstance().setupDemo(difficulty, gameLevel);
			return SettingsService.getInstance().loadDemoPlayerPrefs();
		}
		return SettingsService.getInstance().loadPlayerPrefs();
		IL_0065:
		bool result;
		return result;
	}

	public void setGameOver(bool didQuit)
	{
		SettingsService.getInstance().setValues(didQuit);
	}

	public void Main()
	{
	}
}
