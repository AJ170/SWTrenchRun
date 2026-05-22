using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class DogFightGameManager : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class playStartingDogFightGameAudio_0024273 : GenericGenerator<WaitForSeconds>
	{
		internal DogFightGameManager _0024self_1088;

		public playStartingDogFightGameAudio_0024273(DogFightGameManager self_)
		{
			_0024self_1088 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1088);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class handleEscapeMissionComplete_0024275 : GenericGenerator<WaitForSeconds>
	{
		internal int _0024level1090;

		public handleEscapeMissionComplete_0024275(int level)
		{
			_0024level1090 = level;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024level1090);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class handleDogFightMissionComplete_0024276 : GenericGenerator<WaitForSeconds>
	{
		internal int _0024level1092;

		public handleDogFightMissionComplete_0024276(int level)
		{
			_0024level1092 = level;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024level1092);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class switchArcadeLevels_0024277 : GenericGenerator<WaitForSeconds>
	{
		internal DogFightGameManager _0024self_1097;

		public switchArcadeLevels_0024277(DogFightGameManager self_)
		{
			_0024self_1097 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1097);
		}
	}

	private static DogFightGameManager _instance = null;

	public float dogFightTotalTime;

	public bool isTimeUp;

	public bool isDarthInScene;

	private float dogFightStartTime;

	private SettingsManager sm;

	private TieFlightManager tfm;

	private ScoreManager scoreManager;

	private float targetTime;

	private GameOverDisplay gameOverDisplay;

	public float testTime;

	public string timeToShow;

	public string seconds;

	public int secs;

	public string minutes;

	public DogFightGameManager()
	{
		isTimeUp = false;
		isDarthInScene = false;
	}

	public static DogFightGameManager getInstance()
	{
		if (!_instance)
		{
			_instance = (DogFightGameManager)UnityEngine.Object.FindObjectOfType(typeof(DogFightGameManager));
			if (!_instance)
			{
				UnityEngine.Debug.LogWarning("There needs to be one active DogFightGameManager script on a GameObject in your scene.");
			}
		}
		return _instance;
	}

	public void initializeSettings()
	{
		sm = SettingsManager.getInstance();
		tfm = TieFlightManager.getInstance();
		scoreManager = ScoreManager.getInstance();
		if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			targetTime = sm.dogFightLevelSettings.levelDuration * 60f;
			tfm.StartTieFlightManager();
			finalizeLeadDetection();
		}
		else if (GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			targetTime = sm.dogFightArcadeSettings.getLevelDuration() * 60f;
			sm.dogFightArcadeSettings.resetSubLevelCountToZero();
			if (sm.dogFightArcadeSettings.startingDogFightArcadeSubLevel % sm.dogFightArcadeSettings.darthFrequency == 0)
			{
				isDarthInScene = true;
			}
			else
			{
				isDarthInScene = false;
			}
			updateMultipliersInArcadeLevel();
			tfm.StartTieFlightManager();
			finalizeLeadDetection();
			UnityEngine.Debug.Log("CURRENT DF LEVEL: " + sm.dogFightArcadeSettings.getCurrentDogFightArcadeSubLevel() + ", " + sm.dogFightArcadeSettings.startingDogFightArcadeSubLevel);
		}
	}

	private void finalizeLeadDetection()
	{
		LeadDetection.instance.StartCoroutine_Auto(LeadDetection.instance.updateTieSpeed());
	}

	public void startDogFightTimer()
	{
		dogFightStartTime = Time.time;
		timeToShow = "0:00";
		isTimeUp = false;
	}

	public IEnumerator playStartingDogFightGameAudio()
	{
		return new playStartingDogFightGameAudio_0024273(this).GetEnumerator();
	}

	public float getTimePercentage()
	{
		return 100f - Mathf.Floor((Time.time - dogFightStartTime) / targetTime * 100f);
	}

	public void levelComplete(int level)
	{
		if (GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			UnityEngine.Debug.Log("***************** ESCAPE LEVEL COMPLETE");
			SettingsService.getInstance().updateLevelAndScore(isSubLevelUpdate: true, didQuit: false);
			DataManager.updateMissionlevelComplete(GameLevels.ESCAPE);
			StartCoroutine_Auto(handleEscapeMissionComplete(level));
		}
		else if (GameLevels.currentLevel == GameLevels.DOG_FIGHT)
		{
			SettingsService.getInstance().updateLevelAndScore(isSubLevelUpdate: true, didQuit: false);
			DataManager.updateMissionlevelComplete(GameLevels.DOG_FIGHT);
			StartCoroutine_Auto(handleDogFightMissionComplete(level));
		}
		if (GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			StartCoroutine_Auto(switchArcadeLevels());
		}
	}

	private IEnumerator handleEscapeMissionComplete(int level)
	{
		return new handleEscapeMissionComplete_0024275(level).GetEnumerator();
	}

	private IEnumerator handleDogFightMissionComplete(int level)
	{
		return new handleDogFightMissionComplete_0024276(level).GetEnumerator();
	}

	private IEnumerator switchArcadeLevels()
	{
		return new switchArcadeLevels_0024277(this).GetEnumerator();
	}

	public void updateXwingSpeed()
	{
		sm.xwingSettings.setSpeed(sm.dogFightArcadeSettings.startingXwingSpeed + (float)sm.dogFightArcadeSettings.getCurrentDogFightArcadeSubLevel() * sm.dogFightArcadeSettings.tieFighterSpeedMultiplier);
		sm.dogFightArcadeSettings.currentXwingSpeed = sm.xwingSettings.maxSpeed;
		XWingFlightControls.getInstance().forwardVelocity = sm.dogFightArcadeSettings.currentXwingSpeed;
		XWingFlightControls.getInstance().brakeVelocity = sm.xwingSettings.minSpeed;
		sm.dogFightLevelSettings.tieFighterSpeed = sm.dogFightArcadeSettings.currentXwingSpeed;
		sm.xwingSettings.updateChaseCamSettings();
		XWingFlightControls.getInstance().cameraFollowDistance = sm.xwingSettings.cameraChaseDistance;
		XWingFlightControls.getInstance().cockpitChaseDistance = sm.xwingSettings.cockpitChaseDistance;
		XWingFlightControls.getInstance().darthVaderDistance = sm.xwingSettings.darthChaseDistance;
		LeadDetection.instance.StartCoroutine_Auto(LeadDetection.instance.updateTieSpeed());
	}

	public void updateMultipliersInArcadeLevel()
	{
		if (sm.dogFightArcadeSettings.startingDogFightArcadeSubLevel <= sm.dogFightArcadeSettings.getCurrentDogFightArcadeSubLevel() || sm.dogFightArcadeSettings.startingDogFightArcadeSubLevel > 1)
		{
			targetTime = sm.dogFightArcadeSettings.getLevelDuration() * 60f;
		}
		checked
		{
			sm.dogFightArcadeSettings.tieFighterCount = sm.dogFightArcadeSettings.getCurrentDogFightArcadeSubLevel() * sm.dogFightArcadeSettings.tieFighterCountMultiplier;
			sm.dogFightArcadeSettings.tieFighterCount = ((sm.dogFightArcadeSettings.tieFighterCount >= sm.dogFightArcadeSettings.maxTieFighterCount) ? sm.dogFightArcadeSettings.maxTieFighterCount : sm.dogFightArcadeSettings.tieFighterCount);
			tfm.totalTiesToShoot = sm.dogFightArcadeSettings.tieFighterCount;
			if (sm.dogFightArcadeSettings.getLevelDuration() == sm.dogFightArcadeSettings.minLevelDuration)
			{
				sm.dogFightArcadeSettings.maxTieFighterCount = sm.dogFightArcadeSettings.maxTieFighterCount + 1;
				sm.dogFightArcadeSettings.tieFighterCount = sm.dogFightArcadeSettings.maxTieFighterCount;
				tfm.totalTiesToShoot = sm.dogFightArcadeSettings.tieFighterCount;
			}
		}
		sm.dogFightLevelSettings.tieFighterSensitivity = sm.dogFightArcadeSettings.tieFighterSensitivity + (float)sm.dogFightArcadeSettings.getCurrentDogFightArcadeSubLevel() * sm.dogFightArcadeSettings.tieFighterSensitivityMultiplier;
		sm.dogFightLevelSettings.tieFighterSensitivity = Mathf.Clamp(sm.dogFightLevelSettings.tieFighterSensitivity, 0.1f, 0.4f);
		updateXwingSpeed();
		float num = (float)sm.dogFightArcadeSettings.getCurrentDogFightArcadeSubLevel() * sm.dogFightArcadeSettings.nextTieFighterTargetRangeMultiplier;
		num = Mathf.Max(sm.dogFightArcadeSettings.nextTieFighterTargetRange.x - num, sm.dogFightArcadeSettings.minNextTieFighterTargetRangeX);
		float num2 = (float)sm.dogFightArcadeSettings.getCurrentDogFightArcadeSubLevel() * sm.dogFightArcadeSettings.nextTieFighterTargetRangeMultiplier;
		num2 = Mathf.Max(sm.dogFightArcadeSettings.nextTieFighterTargetRange.y - num2, sm.dogFightArcadeSettings.minNextTieFighterTargetRangeY);
		sm.dogFightLevelSettings.nextTieFighterTargetRange = new Vector2(num, num2);
		checked
		{
			if (isDarthInScene)
			{
				sm.dogFightArcadeSettings.tieFighterCount = sm.dogFightArcadeSettings.tieFighterCount + 1;
				tfm.hasAddedDarth = false;
				tfm.darthStillAlive = false;
			}
			sm.dogFightLevelSettings.tieFighterTargetingAngle = (int)Mathf.Clamp(unchecked((float)sm.dogFightArcadeSettings.getCurrentDogFightArcadeSubLevel() * sm.dogFightArcadeSettings.tieFighterTargetingAngleMultiplier), 45f, 120f);
			sm.dogFightLevelSettings.tieFiringAngle = sm.dogFightArcadeSettings.getCurrentDogFightArcadeSubLevel() * 2;
			sm.dogFightLevelSettings.tieFiringAngle = Mathf.Clamp(sm.dogFightLevelSettings.tieFiringAngle, 5f, 50f);
			UnityEngine.Debug.Log("MULTIPLIERS: xwingSpeed: " + sm.dogFightArcadeSettings.currentXwingSpeed + ", Ties to shoot: " + tfm.totalTiesToShoot + ", targetRange: " + sm.dogFightLevelSettings.nextTieFighterTargetRange.ToString() + ", level Time: " + targetTime + ", TARGETING ANGLE: " + sm.dogFightLevelSettings.tieFighterTargetingAngle + ", TIE FIRING ANGLE: " + sm.dogFightLevelSettings.tieFiringAngle);
			if (sm.dogFightArcadeSettings.startingDogFightArcadeSubLevel == sm.dogFightArcadeSettings.getCurrentDogFightArcadeSubLevel())
			{
				XwingManager.getInstance().xwingLives = sm.xwingSettings.livesCount;
			}
			else
			{
				XwingManager.getInstance().xwingLives = Mathf.Clamp(XwingManager.getInstance().xwingLives + 1, 1, 5);
			}
			XwingManager.getInstance().shieldHits = sm.xwingSettings.shieldHitCount;
			ShieldsDisplay.getInstance().updateDisplay();
		}
	}

	public void checkDogFightTimer()
	{
		dogFightTotalTime = Time.time - dogFightStartTime;
		testTime = Mathf.Floor(targetTime - dogFightTotalTime);
		minutes = Mathf.Floor(testTime / 60f).ToString() + ":";
		checked
		{
			secs = (int)unchecked(testTime % 60f);
			seconds = ((secs >= 10) ? secs.ToString() : ("0" + secs.ToString()));
			timeToShow = minutes + seconds;
			if (!(dogFightTotalTime < targetTime) && GameEngine.GAME_STATE == GameEngine.GAME_STATE_IS_PLAYING)
			{
				if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.ESCAPE)
				{
					GameEngine.GAME_STATE = GameEngine.GAME_STATE_SWITCHING_SCENES;
					isTimeUp = true;
					UnityEngine.Debug.Log("GameOver for dog fight");
					GameEngine.getInstance().StartCoroutine_Auto(GameEngine.getInstance().handleMissionGameOver(didHitExhaustPort: false));
				}
				else if (GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
				{
					GameEngine.GAME_STATE = GameEngine.GAME_STATE_SWITCHING_SCENES;
					isTimeUp = true;
					UnityEngine.Debug.Log("GameOver for dog fight arcade");
					GameEngine.getInstance().StartCoroutine_Auto(GameEngine.getInstance().handleMissionGameOver(didHitExhaustPort: false));
				}
			}
		}
	}

	public void Main()
	{
	}
}
