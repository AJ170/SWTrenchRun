using System;
using UnityEngine;

[Serializable]
public class DataManager : MonoBehaviour
{
	public static bool initialized = false;

	public static float version = 11f;

	public static void initialize()
	{
		if (!initialized)
		{
			initialized = true;
			if (PlayerPrefs.GetInt("FirstTimePlayer") == 0 || (float)PlayerPrefs.GetInt("FirstTimePlayer") < version)
			{
				PlayerPrefs.DeleteAll();
				SettingsDelegate.difficulty = DifficultySettings.EASY;
				string key = "MISSION_LEVEL_" + DifficultySettings.EASY.ToString();
				PlayerPrefs.SetInt(key, -1);
				SettingsDelegate.difficulty = DifficultySettings.MEDIUM;
				key = "MISSION_LEVEL_" + DifficultySettings.MEDIUM.ToString();
				PlayerPrefs.SetInt(key, -1);
				SettingsDelegate.difficulty = DifficultySettings.HARD;
				key = "MISSION_LEVEL_" + DifficultySettings.HARD.ToString();
				PlayerPrefs.SetInt(key, -1);
				SettingsDelegate.difficulty = DifficultySettings.JEDI;
				key = "MISSION_LEVEL_" + DifficultySettings.JEDI.ToString();
				PlayerPrefs.SetInt(key, -1);
				PlayerPrefs.SetInt("FirstTimePlayer", checked((int)version));
			}
			SettingsDelegate.difficulty = PlayerPrefs.GetInt("difficulty");
			SettingsDelegate.gameLevel = PlayerPrefs.GetInt("startingLevel");
		}
	}

	public static void setTRAScore(int level, int score)
	{
		UnityEngine.Debug.Log("setTRAScore - level: " + level + ", score: " + score);
		string key = "TRA_" + level.ToString();
		int num = default(int);
		if (PlayerPrefs.HasKey(key))
		{
			num = PlayerPrefs.GetInt(key);
			UnityEngine.Debug.Log("New high score for TRA? current high score: " + num + ", new score: " + score);
			if (num < score)
			{
				PlayerPrefs.SetInt(key, score);
			}
		}
		else
		{
			UnityEngine.Debug.Log("Did not find key for TRA Score");
			PlayerPrefs.SetInt(key, score);
		}
	}

	public static void setHSAScore(int level, int score)
	{
		UnityEngine.Debug.Log("setHSAScore - level: " + level + ", score: " + score);
		string key = "HSA_" + level.ToString();
		int num = default(int);
		if (PlayerPrefs.HasKey(key))
		{
			num = PlayerPrefs.GetInt(key);
			UnityEngine.Debug.Log("New high score for HSA? current high score: " + num + ", new score: " + score);
			if (num < score)
			{
				PlayerPrefs.SetInt(key, score);
			}
		}
		else
		{
			UnityEngine.Debug.Log("Did not find key for HSA Score");
			PlayerPrefs.SetInt(key, score);
		}
	}

	public static void setDFAScore(int level, int score)
	{
		string key = "DFA_" + level.ToString();
		int num = default(int);
		if (PlayerPrefs.HasKey(key))
		{
			num = PlayerPrefs.GetInt(key);
			if (num < score)
			{
				PlayerPrefs.SetInt(key, score);
			}
		}
		else
		{
			PlayerPrefs.SetInt(key, score);
		}
	}

	public static void setMissionScore(int level, int score)
	{
		UnityEngine.Debug.Log("++++++++++++++++++++++++++ SET MISSION SCORE: level: " + level + ", score: " + score);
		string key = "MISSION_SCORE_" + SettingsDelegate.difficulty.ToString() + "_" + level.ToString();
		int num = default(int);
		if (PlayerPrefs.HasKey(key))
		{
			num = PlayerPrefs.GetInt(key);
			if (num < score)
			{
				PlayerPrefs.SetInt(key, score);
			}
		}
		else
		{
			PlayerPrefs.SetInt(key, score);
		}
	}

	public static void setDifficulty(int value)
	{
		PlayerPrefs.SetInt("difficulty", value);
		SettingsDelegate.difficulty = value;
	}

	public static void setStartingLevel(int value)
	{
		UnityEngine.Debug.Log("___________________________ SET STARTING LEVEL | level: " + value);
		PlayerPrefs.SetInt("startingLevel", value);
		if (value == 0)
		{
			PlayerPrefs.SetInt("score", 0);
		}
		else
		{
			int missionScore = getMissionScore(checked(value - 1));
			PlayerPrefs.SetInt("score", missionScore);
		}
		SettingsDelegate.gameLevel = value;
	}

	public static void setstartingDogFightArcadeSubLevel(int value)
	{
		PlayerPrefs.SetInt("startingDogFightArcadeSubLevel", value);
		if (value == 1)
		{
			PlayerPrefs.SetInt("score", 0);
		}
		else
		{
			PlayerPrefs.SetInt("score", getDFAScore(value));
		}
	}

	public static void setStartingTrenchRunArcadeSubLevel(int value)
	{
		PlayerPrefs.SetInt("startingTrenchRunArcadeSubLevel", value);
		if (value == 1)
		{
			PlayerPrefs.SetInt("score", 0);
		}
		else
		{
			PlayerPrefs.SetInt("score", getTRAScore(value));
		}
	}

	public static void setStartingHanSoloArcadeSubLevel(int value)
	{
		PlayerPrefs.SetInt("startingHanSoloArcadeSubLevel", value);
		if (value == 1)
		{
			PlayerPrefs.SetInt("score", 0);
		}
		else
		{
			PlayerPrefs.SetInt("score", getHSAScore(value));
		}
	}

	public static void updateMissionlevelComplete(int value)
	{
		if (getHighestMissionlevelComplete() <= value)
		{
			string key = "MISSION_LEVEL_" + SettingsDelegate.difficulty.ToString();
			PlayerPrefs.SetInt(key, value);
		}
	}

	public static void updateHighestDogFightSubLevel(int value)
	{
		int @int = PlayerPrefs.GetInt("highestDogFightSubLevel");
		if (value > @int)
		{
			PlayerPrefs.SetInt("highestDogFightSubLevel", value);
		}
	}

	public static void updateHighestHanSoloSubLevel(int value)
	{
		int @int = PlayerPrefs.GetInt("highestHanSoloSubLevel");
		if (value > @int)
		{
			PlayerPrefs.SetInt("highestHanSoloSubLevel", value);
		}
	}

	public static void updateHighestTrenchRunSubLevel(int value)
	{
		int @int = PlayerPrefs.GetInt("highestTrenchRunSubLevel");
		if (value > @int)
		{
			PlayerPrefs.SetInt("highestTrenchRunSubLevel", value);
		}
	}

	public static int getTRAScore(int level)
	{
		string key = "TRA_" + level.ToString();
		if (PlayerPrefs.HasKey(key))
		{
			return PlayerPrefs.GetInt(key);
		}
		return 0;
		IL_002d:
		int result;
		return result;
	}

	public static int getHSAScore(int level)
	{
		string key = "HSA_" + level.ToString();
		if (PlayerPrefs.HasKey(key))
		{
			return PlayerPrefs.GetInt(key);
		}
		return 0;
		IL_002d:
		int result;
		return result;
	}

	public static int getDFAScore(int level)
	{
		string key = "DFA_" + level.ToString();
		if (PlayerPrefs.HasKey(key))
		{
			return PlayerPrefs.GetInt(key);
		}
		return 0;
		IL_002d:
		int result;
		return result;
	}

	public static int getMissionScore(int level)
	{
		string key = "MISSION_SCORE_" + SettingsDelegate.difficulty.ToString() + "_" + level.ToString();
		if (PlayerPrefs.HasKey(key))
		{
			return PlayerPrefs.GetInt(key);
		}
		return 0;
		IL_0046:
		int result;
		return result;
	}

	public static int getHighestDogFightSubLevel()
	{
		int @int = PlayerPrefs.GetInt("highestDogFightSubLevel");
		return (@int == 0) ? 1 : @int;
	}

	public static int getHighestHanSoloSubLevel()
	{
		int @int = PlayerPrefs.GetInt("highestHanSoloSubLevel");
		return (@int == 0) ? 1 : @int;
	}

	public static int getHighestTrenchRunSubLevel()
	{
		int @int = PlayerPrefs.GetInt("highestTrenchRunSubLevel");
		return (@int == 0) ? 1 : @int;
	}

	public static int getHighestMissionlevelComplete()
	{
		string key = "MISSION_LEVEL_" + SettingsDelegate.difficulty.ToString();
		return PlayerPrefs.GetInt(key);
	}

	public void Main()
	{
	}
}
