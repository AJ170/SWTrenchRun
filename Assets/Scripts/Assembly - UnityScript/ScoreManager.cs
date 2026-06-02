using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class ScoreManager : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class setTargetTime_0024357 : GenericGenerator<WaitForSeconds>
	{
		internal ScoreManager _0024self_1147;

		public setTargetTime_0024357(ScoreManager self_)
		{
			_0024self_1147 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1147);
		}
	}

	private static ScoreManager instance;

	public static int currentScore = 0;

	private float cannonsScoreModifier;

	private float tiesScoreModifier;

	private float obstaclesScoreModifier;

	private float TimeLeftModifier;

	private XwingManager xm;

	public float cannonTotal;

	public float cannonsShot;

	private float shotsFired;

	private float shotsHit;

	public float obs;

	public float lastHanSoloArcadeScore;

	public float lastDogFightArcadeScore;

	public float lastTrenchRunArcadeScore;

	public float lastEscapeScore;

	public float lastDogFightScore;

	public float lastCannonsScore;

	public float lastObstaclesScore;

	public float lastHanSoloScore;

	public float lastDarthVaderChaseScore;

	public float lastExhaustPortScore;

	private bool isCannonsCalculated;

	private bool isObstaclesCalculated;

	private bool isHanSoloCalculated;

	private bool isDarthvaderCalculated;

	private bool isExhaustPortCalculated;

	private float returnMult;

	private float startTime;

	private float targetTime;

	private Rigidbody xfcRigidbody;

	public ScoreManager()
	{
		cannonsScoreModifier = 100f;
		tiesScoreModifier = 100f;
		obstaclesScoreModifier = 250f;
		TimeLeftModifier = 100f;
		cannonTotal = 0f;
		cannonsShot = 0f;
		isCannonsCalculated = false;
		isObstaclesCalculated = false;
		isHanSoloCalculated = false;
		isDarthvaderCalculated = false;
		isExhaustPortCalculated = false;
	}

	public static ScoreManager getInstance()
	{
		if (!instance)
		{
			instance = (ScoreManager)UnityEngine.Object.FindObjectOfType(typeof(ScoreManager));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active ScoreManager script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public float getShotsHit()
	{
		return shotsHit;
	}

	public float getShotsFired()
	{
		return shotsFired;
	}

	public void Start()
	{
		xm = XwingManager.getInstance();
		xfcRigidbody = XWingFlightControls.getInstance().gameObject.GetComponent<Rigidbody>();
		resetShots();
		resetLastScores();
	}

	private void resetLastScores()
	{
		isCannonsCalculated = false;
		isObstaclesCalculated = false;
		isHanSoloCalculated = false;
		isDarthvaderCalculated = false;
		isExhaustPortCalculated = false;
	}

	public void addCannonToTotal()
	{
		cannonTotal += 1f;
	}

	public void resetCannonTotal()
	{
		cannonTotal = 0f;
		cannonsShot = 0f;
	}

	public void updateCannonsDestroyed()
	{
		checked
		{
			if (xm.applyForcePower)
			{
				currentScore = (int)unchecked((float)currentScore + cannonsScoreModifier * 0.5f);
			}
			else
			{
				currentScore = (int)unchecked((float)currentScore + cannonsScoreModifier);
			}
		}
		cannonsShot += 1f;
	}

	public void updateTiesDestroyed()
	{
		checked
		{
			if (xm.applyForcePower)
			{
				currentScore = (int)unchecked((float)currentScore + tiesScoreModifier * 0.5f);
			}
			else
			{
				currentScore = (int)unchecked((float)currentScore + tiesScoreModifier);
			}
		}
	}

	public void updateObstaclesScore(bool fullScore, bool doubleScore)
	{
		if (doubleScore)
		{
			UnityEngine.Debug.Log("====================== DOUBLE SCORE GIVEN FOR OBSTACLE");
			obs = ((!fullScore) ? (obstaclesScoreModifier * 0.5f) : (obstaclesScoreModifier * 2f));
		}
		else
		{
			obs = ((!fullScore) ? (obstaclesScoreModifier * 0.5f) : obstaclesScoreModifier);
		}
		checked
		{
			if (xm.applyForcePower)
			{
				currentScore = (int)unchecked((float)currentScore + obs * 0.5f);
			}
			else
			{
				currentScore = (int)unchecked((float)currentScore + obs);
			}
		}
	}

	public void resetShots()
	{
		shotsFired = 0f;
		shotsHit = 0f;
		resetCannonTotal();
	}

	public void updateShotsHit()
	{
		shotsHit += 1f;
	}

	public void updateShotsFired()
	{
		shotsFired += 1f;
	}

	public int getShotPercentage()
	{
		if (shotsFired == 0f)
		{
			return 0;
		}
		checked
		{
			return (int)Mathf.Floor(unchecked(shotsHit / shotsFired * 100f));
		}
	}

	public int getCannonsPercentage()
	{
		if (cannonsShot == 0f)
		{
			return 0;
		}
		int result;
		checked
		{
			result = (int)Mathf.Floor(unchecked(cannonsShot / cannonTotal * 100f));
		}
		UnityEngine.Debug.Log("PERCENTAGE CANNONS: " + cannonsShot + " / " + cannonTotal + " = " + result.ToString() + " - " + cannonsShot / cannonTotal);
		return result;
	}

	public float getLastScore()
	{
		int gameLevel = SettingsDelegate.gameLevel;
		if (gameLevel == GameLevels.CANNONS)
		{
			return lastCannonsScore;
		}
		if (gameLevel == GameLevels.OBSTACLES)
		{
			return lastObstaclesScore;
		}
		if (gameLevel == GameLevels.HAN_SOLO)
		{
			return lastHanSoloScore;
		}
		if (gameLevel == GameLevels.DARTH_VADER_CHASE)
		{
			return lastDarthVaderChaseScore;
		}
		if (gameLevel == GameLevels.EXHAUST_PORT)
		{
			return lastExhaustPortScore;
		}
		if (gameLevel == GameLevels.ESCAPE)
		{
			return lastEscapeScore;
		}
		if (gameLevel == GameLevels.DOG_FIGHT)
		{
			return lastDogFightScore;
		}
		if (gameLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			return lastDogFightArcadeScore;
		}
		if (gameLevel == GameLevels.TRENCH_RUN_ARCADE)
		{
			return lastTrenchRunArcadeScore;
		}
		if (gameLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			return lastHanSoloArcadeScore;
		}
		float result = default(float);
		return result;
	}

	public void setStartingScore(int score)
	{
		currentScore = score;
		int gameLevel = SettingsDelegate.gameLevel;
		if (gameLevel == GameLevels.CANNONS)
		{
			lastCannonsScore = score;
		}
		else if (gameLevel == GameLevels.OBSTACLES)
		{
			lastObstaclesScore = score;
		}
		else if (gameLevel == GameLevels.HAN_SOLO)
		{
			lastHanSoloScore = score;
		}
		else if (gameLevel == GameLevels.DARTH_VADER_CHASE)
		{
			lastDarthVaderChaseScore = score;
		}
		else if (gameLevel == GameLevels.EXHAUST_PORT)
		{
			lastExhaustPortScore = score;
		}
		else if (gameLevel == GameLevels.ESCAPE)
		{
			lastEscapeScore = score;
		}
		else if (gameLevel == GameLevels.DOG_FIGHT)
		{
			lastDogFightScore = score;
		}
		else if (gameLevel == GameLevels.ESCAPE)
		{
			lastEscapeScore = score;
		}
		else if (gameLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			lastDogFightArcadeScore = score;
		}
		else if (gameLevel == GameLevels.TRENCH_RUN_ARCADE)
		{
			lastTrenchRunArcadeScore = score;
		}
		else if (gameLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			lastHanSoloArcadeScore = score;
		}
	}

	private float getDiffMultiplier()
	{
		int difficulty = SettingsDelegate.difficulty;
		if (difficulty == DifficultySettings.EASY)
		{
			returnMult = 1f;
		}
		else if (difficulty == DifficultySettings.MEDIUM)
		{
			returnMult = 1.15f;
		}
		else if (difficulty == DifficultySettings.HARD)
		{
			returnMult = 1.5f;
		}
		else if (difficulty == DifficultySettings.JEDI)
		{
			returnMult = 2f;
		}
		return returnMult;
	}

	public float tallyScore(int level)
	{
		float diffMultiplier = getDiffMultiplier();
		if (level == GameLevels.DOG_FIGHT_ARCADE)
		{
			lastDogFightArcadeScore = DogFightGameManager.getInstance().getTimePercentage() * 100f + (float)currentScore;
			lastDogFightArcadeScore += (float)getShotPercentage() * 0.1f * 1000f;
			lastDogFightArcadeScore += checked(DogFightArcadeSettings.getInstance().getCurrentDogFightArcadeSubLevel() * 250);
			currentScore = checked((int)lastDogFightArcadeScore);
			return lastDogFightArcadeScore;
		}
		if (level == GameLevels.TRENCH_RUN_ARCADE)
		{
			lastTrenchRunArcadeScore = currentScore;
			lastTrenchRunArcadeScore += (float)getShotPercentage() * 0.1f * 1000f;
			lastTrenchRunArcadeScore += checked(getCannonsPercentage() * 20);
			lastTrenchRunArcadeScore += checked(TrenchRunArcadeSettings.getInstance().getCurrentTrenchRunArcadeSubLevel() * 250);
			currentScore = checked((int)lastTrenchRunArcadeScore);
			return lastTrenchRunArcadeScore;
		}
		if (level == GameLevels.HAN_SOLO_ARCADE)
		{
			lastHanSoloArcadeScore = currentScore;
			lastHanSoloArcadeScore += (float)getShotPercentage() * 0.1f * 1000f;
			lastHanSoloArcadeScore += checked(getCannonsPercentage() * 20);
			lastHanSoloArcadeScore += checked(TrenchRunArcadeSettings.getInstance().getCurrentTrenchRunArcadeSubLevel() * 250);
			currentScore = checked((int)lastHanSoloArcadeScore);
			return lastHanSoloArcadeScore;
		}
		if (level == GameLevels.ESCAPE)
		{
			lastEscapeScore = DogFightGameManager.getInstance().getTimePercentage() * 100f + (float)currentScore;
			lastEscapeScore += (float)getShotPercentage() * 0.1f * 1000f;
			lastEscapeScore *= diffMultiplier;
			currentScore = checked((int)lastEscapeScore);
			return lastEscapeScore;
		}
		if (level == GameLevels.DOG_FIGHT)
		{
			lastDogFightScore = DogFightGameManager.getInstance().getTimePercentage() * 100f + (float)currentScore;
			lastDogFightScore += (float)getShotPercentage() * 0.1f * 1000f;
			lastDogFightScore *= diffMultiplier;
			currentScore = checked((int)lastDogFightScore);
			return lastDogFightScore;
		}
		if (level == GameLevels.CANNONS)
		{
			if (isCannonsCalculated)
			{
				return lastCannonsScore;
			}
			isCannonsCalculated = true;
			lastCannonsScore = currentScore;
			lastCannonsScore += (float)getShotPercentage() * 0.1f * 1000f;
			lastCannonsScore += checked(getCannonsPercentage() * 20);
			lastCannonsScore *= diffMultiplier;
			currentScore = checked((int)lastCannonsScore);
			return lastCannonsScore;
		}
		if (level == GameLevels.OBSTACLES)
		{
			if (isObstaclesCalculated)
			{
				return lastObstaclesScore;
			}
			isObstaclesCalculated = true;
			lastObstaclesScore = currentScore;
			lastObstaclesScore += (float)getShotPercentage() * 0.1f * 1000f;
			lastObstaclesScore += checked(getCannonsPercentage() * 20);
			lastObstaclesScore *= diffMultiplier;
			currentScore = checked((int)lastObstaclesScore);
			return lastObstaclesScore;
		}
		if (level == GameLevels.HAN_SOLO)
		{
			if (isHanSoloCalculated)
			{
				return lastHanSoloScore;
			}
			isHanSoloCalculated = true;
			lastHanSoloScore = currentScore;
			lastHanSoloScore += (float)getShotPercentage() * 0.1f * 1000f;
			lastHanSoloScore += checked(getCannonsPercentage() * 20);
			lastHanSoloScore *= diffMultiplier;
			currentScore = checked((int)lastHanSoloScore);
			return lastHanSoloScore;
		}
		if (level == GameLevels.DARTH_VADER_CHASE)
		{
			if (isDarthvaderCalculated)
			{
				return lastDarthVaderChaseScore;
			}
			isDarthvaderCalculated = true;
			lastDarthVaderChaseScore = currentScore;
			lastDarthVaderChaseScore += (float)getShotPercentage() * 0.1f * 1000f;
			lastDarthVaderChaseScore += checked(getCannonsPercentage() * 20);
			lastDarthVaderChaseScore *= diffMultiplier;
			currentScore = checked((int)lastDarthVaderChaseScore);
			return lastDarthVaderChaseScore;
		}
		if (level == GameLevels.EXHAUST_PORT)
		{
			if (!GameEngine.didWin)
			{
				return currentScore;
			}
			if (isExhaustPortCalculated)
			{
				return lastExhaustPortScore;
			}
			isExhaustPortCalculated = true;
			lastExhaustPortScore = LaserManager.exhaustPortBonus + (float)currentScore;
			lastExhaustPortScore *= diffMultiplier;
			currentScore = checked((int)lastExhaustPortScore);
			UnityEngine.Debug.Log("------------====================== DID CALCULATE EXHAUST PORT: " + currentScore);
			return lastExhaustPortScore;
		}
		float result = default(float);
		return result;
	}

	public void resetTimer()
	{
		startTime = Time.time;
		StartCoroutine(setTargetTime());
	}

	public float getTimeLeft()
	{
		UnityEngine.Debug.Log("\tGET TIME PERCENTAGE: " + Time.time + " - " + startTime + " - " + targetTime * 2f);
		return targetTime * 1.5f - (Time.time - startTime);
	}

	public IEnumerator setTargetTime()
	{
		return new setTargetTime_0024357(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
