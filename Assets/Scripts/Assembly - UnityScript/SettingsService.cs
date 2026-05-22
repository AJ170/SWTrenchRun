using Boo.Lang.Runtime;
using System;
using UnityEngine;

[Serializable]
public class SettingsService
{
	private static SettingsService _instance;

	private bool isAwaitingPrefs;

	private int demoDifficulty;

	private int demoGameLevel;

	private float scoreToSend;

	private int levelToSend;

	public SettingsService()
	{
		isAwaitingPrefs = false;
	}

	public static SettingsService getInstance()
	{
		if (RuntimeServices.EqualityOperator(_instance, null))
		{
			_instance = new SettingsService();
		}
		return _instance;
	}

	public void applyPlayerPrefs()
	{
		UnityEngine.Debug.Log("Applying player prefs: " + isAwaitingPrefs);
		if (isAwaitingPrefs)
		{
			isAwaitingPrefs = false;
			if (Application.isEditor || SettingsDelegate.demoMode)
			{
				applyDemoPlayerPrefs();
			}
			else
			{
				applyDistPlayerPrefs();
			}
		}
	}

	private void applyDemoPlayerPrefs()
	{
		UnityEngine.Debug.Log("setting demo player prefs");
		LevelManager.getInstance().setInitialLevel(demoGameLevel);
		setDemoValues();
	}

	private void applyDistPlayerPrefs()
	{
		UnityEngine.Debug.Log("Settings Delegate: Apply");
		bool mute = (PlayerPrefs.GetInt("soundEffects") != 1) ? true : false;
		bool musicMute = (PlayerPrefs.GetInt("music") != 1) ? true : false;
		SettingsDelegate.lite_version = ((PlayerPrefs.GetInt("lite_version") == 1) ? true : false);
		SettingsDelegate.invert_pitch = ((PlayerPrefs.GetInt("invert_pitch") == 1) ? true : false);
		SoundEngine.setMute(mute);
		SoundEngine.setMusicMute(musicMute);
		CannonsLevelSettings instance = CannonsLevelSettings.getInstance();
		ObstacleLevelSettings instance2 = ObstacleLevelSettings.getInstance();
		DarthVaderChaseLevelSettings instance3 = DarthVaderChaseLevelSettings.getInstance();
		ExhaustPortLevelSettings instance4 = ExhaustPortLevelSettings.getInstance();
		DogFightLevelSettings instance5 = DogFightLevelSettings.getInstance();
		DogFightArcadeSettings instance6 = DogFightArcadeSettings.getInstance();
		TrenchRunArcadeSettings instance7 = TrenchRunArcadeSettings.getInstance();
		XWingSettings instance8 = XWingSettings.getInstance();
		LevelManager.getInstance().setInitialLevel(SettingsDelegate.gameLevel);
		SettingsManager.getInstance().controlTips = ((PlayerPrefs.GetInt("controlTips") != 0) ? true : false);
		SettingsManager.getInstance().showDarthTip = SettingsManager.getInstance().controlTips;
		TrenchContainerSettings.zScale = PlayerPrefs.GetFloat("trenchContainerScaleZ");
		TrenchContainerSettings.trenchContainerLength = PlayerPrefs.GetFloat("trenchContainerLength");
		UnityEngine.Debug.Log("TRENCH CONTAINER SETTINGS: " + TrenchContainerSettings.zScale + ", " + TrenchContainerSettings.trenchContainerLength);
		ScoreManager.getInstance().setStartingScore(PlayerPrefs.GetInt("prevScore"));
		instance8.cameraChaseDistance = PlayerPrefs.GetFloat("cameraChaseDistance");
		instance8.setSpeed(PlayerPrefs.GetFloat("maxSpeed"));
		instance8.minSpeed = PlayerPrefs.GetFloat("minSpeed");
		instance8.trenchSensitivity = PlayerPrefs.GetFloat("trenchSensitivity");
		instance8.freeFlightSensitivity = PlayerPrefs.GetFloat("freeFlightSensitivity");
		XWingFlightControls instance9 = XWingFlightControls.getInstance();
		instance9.sensitivity = instance8.trenchSensitivity;
		instance9.freeFlight_sensitivity = instance8.freeFlightSensitivity;
		if (GameLevels.currentLevel > 4)
		{
			instance8.setSpeed(750f);
		}
		UnityEngine.Debug.Log("\t\tINCOMING XWING SETTINGS: " + instance8.maxSpeed + ", " + instance8.minSpeed + ", " + instance8.trenchSensitivity + ", " + instance8.freeFlightSensitivity);
		instance.rollInDistance = PlayerPrefs.GetInt("cannonsRollInDistance");
		instance.levelDistance = PlayerPrefs.GetInt("cannonsLevelDistance");
		instance.cannonCount = PlayerPrefs.GetInt("cannonsCannonCount");
		instance.obstacleCount = PlayerPrefs.GetInt("cannonsObstacleCount");
		UnityEngine.Debug.Log("\t\tINCOMING CANNON SETTINGS: " + instance.levelDistance + ", " + instance.cannonCount + ", " + instance.obstacleCount);
		instance2.obstacleCount = PlayerPrefs.GetInt("obstaclesObstacleCount");
		instance2.levelDistance = PlayerPrefs.GetInt("obstaclesLevelDistance");
		UnityEngine.Debug.Log("\t\tINCOMING OBSTACLE SETTINGS: " + instance2.obstacleCount + ", " + instance2.levelDistance);
		float @float = PlayerPrefs.GetFloat("darthPositionSensitivityX");
		float float2 = PlayerPrefs.GetFloat("darthPositionSensitivityY");
		float float3 = PlayerPrefs.GetFloat("darthPositionSensitivityZ");
		instance3.darthPositionSensitivity = new Vector3(@float, float2, float3);
		instance3.levelDistance = PlayerPrefs.GetInt("darthVaderChaseLevelDistance");
		instance3.darthTargetLockTime = PlayerPrefs.GetFloat("darthTargetLockTime");
		instance3.darthTargetLockArea = PlayerPrefs.GetFloat("darthTargetLockArea");
		UnityEngine.Debug.Log("\t\tINCOMING DARTH SETTINGS: " + instance3.darthPositionSensitivity.ToString() + ", " + instance3.levelDistance);
		instance4.levelDistance = PlayerPrefs.GetInt("exhaustPortLevelDistance");
		instance4.exhaustPortDistanceMultiplier = PlayerPrefs.GetInt("exhaustPortDistanceMultiplier");
		float float4 = PlayerPrefs.GetFloat("exhaustPortBoxColliderSizeX");
		float float5 = PlayerPrefs.GetFloat("exhaustPortBoxColliderSizeY");
		float float6 = PlayerPrefs.GetFloat("exhaustPortBoxColliderSizeZ");
		float float7 = PlayerPrefs.GetFloat("exhaustPortBoxColliderPositionZ");
		instance4.exhaustPortBoxColliderSize = new Vector3(float4, float5, float6);
		instance4.exhaustPortBoxColliderPosition = new Vector3(0f, 0.5f, float7);
		UnityEngine.Debug.Log("\t\tINCOMING EXHAUSTPORT SETTINGS: " + instance4.exhaustPortBoxColliderSize.ToString() + ", " + instance4.exhaustPortBoxColliderPosition.ToString());
		instance5.levelDuration = PlayerPrefs.GetFloat("dogFightLevelDuration");
		instance5.tieFighterSpeed = instance8.maxSpeed;
		instance5.cameraFarPlane = PlayerPrefs.GetInt("dogFightCameraFarPlane");
		instance5.tieFighterCount = PlayerPrefs.GetInt("tieFighterCount");
		float float8 = PlayerPrefs.GetFloat("nextTieFighterTargetRangeX");
		float float9 = PlayerPrefs.GetFloat("nextTieFighterTargetRangeY");
		instance5.nextTieFighterTargetRange = new Vector2(float8, float9);
		instance5.tieFighterSensitivity = PlayerPrefs.GetFloat("tieFighterSensitivity");
		instance5.tieFighterNumberOfHitsToKill = PlayerPrefs.GetInt("tieFighterNumberOfHitsToKill");
		instance5.tieFighterTargetingAngle = PlayerPrefs.GetInt("tieFighterTargetingAngle");
		instance5.tieFighterAggressiveness = PlayerPrefs.GetFloat("tieFighterAggressiveness");
		instance5.tieFiringAngle = PlayerPrefs.GetFloat("tieFiringAngle");
		UnityEngine.Debug.Log("\t\tINCOMING DOGFIGHTING: " + instance5.levelDuration + ", " + instance5.cameraFarPlane + ", " + instance5.tieFighterCount + ", " + instance5.tieFighterSensitivity);
		instance6.startingDogFightArcadeSubLevel = PlayerPrefs.GetInt("startingDogFightArcadeSubLevel");
		instance6.score = PlayerPrefs.GetInt("score");
		instance6.darthFrequency = PlayerPrefs.GetInt("dogFightArcadeDarthFrequency");
		instance6.maxTieFighterCount = PlayerPrefs.GetInt("maxTieFighterCount");
		instance6.minTieFighterCount = PlayerPrefs.GetInt("minTieFighterCount");
		instance6.maxLevelDuration = PlayerPrefs.GetFloat("maxLevelDuration");
		instance6.minLevelDuration = PlayerPrefs.GetFloat("minLevelDuration");
		instance6.maxTieFighterTargetingAngle = PlayerPrefs.GetFloat("maxTieFighterTargetAngle");
		instance6.minTieFighterTargetingAngle = PlayerPrefs.GetFloat("minTieFighterTargetAngle");
		instance6.dogFightTimeMultiplier = PlayerPrefs.GetFloat("dogFightTimeMultiplier");
		instance6.tieFighterCountMultiplier = PlayerPrefs.GetInt("tieFighterCountMultiplier");
		instance6.tieFighterSpeedMultiplier = PlayerPrefs.GetFloat("xWingSpeedMultiplier");
		instance6.nextTieFighterTargetRangeMultiplier = PlayerPrefs.GetFloat("nextTieFighterTargetRangeMultiplier");
		instance6.tieFighterTargetingAngleMultiplier = PlayerPrefs.GetFloat("tieFighterTargetingAngleMultiplier");
		instance6.minNextTieFighterTargetRangeX = PlayerPrefs.GetFloat("minNextTieFighterTargetRangeX");
		instance6.minNextTieFighterTargetRangeY = PlayerPrefs.GetFloat("minNextTieFighterTargetRangeY");
		instance6.tieFighterSensitivityMultiplier = PlayerPrefs.GetFloat("tieFighterSensitivityMultiplier");
		instance6.tieFighterSensitivity = PlayerPrefs.GetFloat("tieFighterArcadeSensitivity");
		instance6.nextTieFighterTargetRange = new Vector2(8f, 9.4f);
		instance6.currentTieFighterTargetingAngle = instance6.minTieFighterTargetingAngle;
		instance5.tieFighterTargetingAngle = checked((int)instance6.minTieFighterTargetingAngle);
		instance6.tieFighterCount = instance6.minTieFighterCount;
		instance6.startingXwingSpeed = 550f;
		if (GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			instance5.tieFighterSensitivity = ((instance6.tieFighterSensitivity > 0f) ? instance6.tieFighterSensitivity : 0.25f);
			instance5.tieFiringAngle = 5f;
		}
		if (GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE && instance6.startingDogFightArcadeSubLevel == 1)
		{
			ScoreManager.currentScore = 0;
		}
		else
		{
			ScoreManager.currentScore = instance6.score;
		}
		instance7.startingTrenchRunArcadeSubLevel = PlayerPrefs.GetInt("startingTrenchRunArcadeSubLevel");
		instance7.score = PlayerPrefs.GetInt("score");
		instance7.startingTrenchSectionCount = PlayerPrefs.GetInt("startingTrenchSectionCount");
		instance7.trenchSectionMultiplier = PlayerPrefs.GetInt("trenchSectionMultiplier");
		instance7.xWingSpeedMultiplier = PlayerPrefs.GetInt("xWingSpeedMultiplier");
		instance7.minXWingSpeedMultiplier = PlayerPrefs.GetInt("minXWingSpeedMultiplier");
		instance7.rollInDistance = PlayerPrefs.GetInt("rollInDistance");
		instance7.levelTransitionDistance = PlayerPrefs.GetInt("levelTransitionDistance");
		if (GameLevels.currentLevel == GameLevels.TRENCH_RUN_ARCADE)
		{
			DifficultySettings.difficulty = DifficultySettings.HARD;
		}
		TrenchContainerSettings.zScale = 2f;
		TrenchContainerSettings.trenchContainerLength = 240f;
		instance7.darthFrequency = PlayerPrefs.GetInt("darthFrequency");
		instance7.darthTargetLockTime = PlayerPrefs.GetFloat("trenchRunArcadeDarthTargetLockTime");
		instance7.darthTargetLockArea = PlayerPrefs.GetFloat("trenchRunArcadeDarthTargetLockArea");
		instance7.cameraFarPlane = 500f;
		instance7.startingXwingSpeed = 550f;
		instance7.currentTrenchSectionCount = instance7.startingTrenchSectionCount;
		if (GameLevels.currentLevel == GameLevels.TRENCH_RUN_ARCADE && instance7.startingTrenchRunArcadeSubLevel == 1)
		{
			ScoreManager.currentScore = 0;
		}
		else
		{
			ScoreManager.currentScore = instance7.score;
		}
		instance8.updateChaseCamSettings();
	}

	public void setupDemo(int difficulty, int gameLevel)
	{
		demoDifficulty = difficulty;
		DifficultySettings.difficulty = difficulty;
		demoGameLevel = gameLevel;
	}

	public bool loadDemoPlayerPrefs()
	{
		isAwaitingPrefs = true;
		int applicationLevelForGameLevel = LevelManager.getApplicationLevelForGameLevel();
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex != applicationLevelForGameLevel)
		{
			UnityEngine.SceneManagement.SceneManager.LoadScene(applicationLevelForGameLevel);
			return true;
		}
		applyPlayerPrefs();
		return false;
		IL_002a:
		bool result;
		return result;
	}

	public bool loadPlayerPrefs()
	{
		UnityEngine.Debug.Log("Settings Service: Loading Player Prefs");
		isAwaitingPrefs = true;
		int applicationLevelForGameLevel = LevelManager.getApplicationLevelForGameLevel();
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex != applicationLevelForGameLevel)
		{
			UnityEngine.Debug.Log("Loading the scene");
			UnityEngine.SceneManagement.SceneManager.LoadScene(applicationLevelForGameLevel);
			return true;
		}
		applyPlayerPrefs();
		return false;
		IL_003e:
		bool result;
		return result;
	}

	public void setValues(bool didQuit)
	{
		updateLevelAndScore(isSubLevelUpdate: false, didQuit);
		int value = GameEngine.didWin ? 1 : 0;
		PlayerPrefs.SetInt("didWin", value);
		doCleanup();
		UnityEngine.Debug.Log("SET VALUES AND QUIT: didQuit: " + didQuit + ", did win? " + GameEngine.didWin + ", SCORE: " + ScoreManager.currentScore.ToString("n0"));
		if (GameLevels.currentLevel > GameLevels.EXHAUST_PORT || didQuit)
		{
			GameOverScreens.score = scoreToSend;
			GameOverScreens.level = levelToSend;
			GameOverScreens.currentView = ((GameLevels.currentLevel <= 4) ? GameOverScreens.VIEW_FAILURE : GameOverScreens.VIEW_ARCADE_SCORE);
			UnityEngine.Debug.Log("::::::::::::::: Settings Service. Go to GameOverScreens:  score: " + scoreToSend + ", set: " + GameOverScreens.score);
			Leaderboard.score = Mathf.FloorToInt(scoreToSend);
			Leaderboard.level = levelToSend;
			Leaderboard.currentView = ((GameLevels.currentLevel > 4 || !didQuit) ? Leaderboard.VIEW_ENTER_NAME : Leaderboard.VIEW_LEADERBOARD_MISSION);
			int gameLevel = SettingsDelegate.gameLevel;
			if (gameLevel == GameLevels.DOG_FIGHT_ARCADE)
			{
				Leaderboard.modeID = Leaderboard.MODE_DFA;
			}
			else if (gameLevel == GameLevels.TRENCH_RUN_ARCADE)
			{
				Leaderboard.modeID = Leaderboard.MODE_TRA;
			}
			else if (gameLevel == GameLevels.HAN_SOLO_ARCADE)
			{
				Leaderboard.modeID = Leaderboard.MODE_HSA;
			}
			if (GameLevels.currentLevel <= GameLevels.EXHAUST_PORT)
			{
				UnityEngine.SceneManagement.SceneManager.LoadScene(ApplicationLevels.PLAY_VIDEO);
			}
			else
			{
				UnityEngine.SceneManagement.SceneManager.LoadScene(ApplicationLevels.GAME_OVER);
			}
		}
		else
		{
			GameOverScreens.score = scoreToSend;
			GameOverScreens.level = levelToSend;
			GameOverScreens.currentView = ((!GameEngine.didWin) ? GameOverScreens.VIEW_FAILURE : GameOverScreens.VIEW_MISSION_SCORE);
			Leaderboard.score = Mathf.FloorToInt(scoreToSend);
			Leaderboard.level = levelToSend;
			Leaderboard.modeID = Leaderboard.MODE_MISSION;
			Leaderboard.currentView = Leaderboard.VIEW_LEADERBOARD_MISSION;
			UnityEngine.SceneManagement.SceneManager.LoadScene(ApplicationLevels.PLAY_VIDEO);
		}
	}

	private void doCleanup()
	{
		if (SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT || SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			if ((bool)TieFlightManager.getInstance())
			{
				TieFlightManager.getInstance().deleteAllObjects();
			}
			else
			{
				if ((bool)CannonsManager.getInstance())
				{
					CannonsManager.getInstance().deleteAllObjects();
				}
				if ((bool)ObstaclesManager.getInstance())
				{
					ObstaclesManager.getInstance().deleteAllObjects();
				}
				if ((bool)DarthObstaclesManager.getInstance())
				{
					DarthObstaclesManager.getInstance().deleteAllObjects();
				}
			}
		}
		if ((bool)ExplosionManager.getInstance())
		{
			ExplosionManager.getInstance().deleteAllObjects();
		}
	}

	public void updateLevelAndScore(bool isSubLevelUpdate, bool didQuit)
	{
		UnityEngine.Debug.Log("********************* UPDATE SCORE: " + isSubLevelUpdate + ", " + SettingsDelegate.gameLevel + ", " + GameLevels.currentLevel);
		checked
		{
			if ((didQuit || !GameEngine.didWin) && !isSubLevelUpdate)
			{
				PlayerPrefs.SetInt("score", ScoreManager.currentScore);
				scoreToSend = ScoreManager.currentScore;
				UnityEngine.Debug.Log("-------------------SCORE GIVEN: " + ScoreManager.currentScore);
				if (GameLevels.currentLevel == GameLevels.TRENCH_RUN_ARCADE)
				{
					levelToSend = TrenchRunArcadeSettings.getInstance().getCurrentTrenchRunArcadeSubLevel();
					DataManager.setStartingTrenchRunArcadeSubLevel(levelToSend);
				}
				else if (GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
				{
					levelToSend = TrenchRunArcadeSettings.getInstance().getCurrentTrenchRunArcadeSubLevel();
					DataManager.setStartingHanSoloArcadeSubLevel(levelToSend);
				}
				else if (GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
				{
					levelToSend = DogFightArcadeSettings.getInstance().getCurrentDogFightArcadeSubLevel();
					DataManager.setstartingDogFightArcadeSubLevel(levelToSend);
				}
				else
				{
					levelToSend = GameLevels.currentLevel;
					DataManager.setStartingLevel(levelToSend);
				}
			}
			else if (isSubLevelUpdate || GameEngine.didWin)
			{
				UnityEngine.Debug.Log("********** UPDATE LEVEL AND SCORE: GameLevels.currentLevel: " + GameLevels.currentLevel + ", SettingsDelegate.gameLevel: " + SettingsDelegate.gameLevel);
				if (SettingsDelegate.gameLevel > GameLevels.EXHAUST_PORT)
				{
					scoreToSend = ScoreManager.getInstance().tallyScore(SettingsDelegate.gameLevel);
				}
				else if (isSubLevelUpdate)
				{
					scoreToSend = ScoreManager.getInstance().tallyScore(GameLevels.currentLevel);
				}
				else
				{
					scoreToSend = ScoreManager.getInstance().tallyScore(GameLevels.EXHAUST_PORT);
				}
				PlayerPrefs.SetInt("score", (int)scoreToSend);
				UnityEngine.Debug.Log("-------------------SCORE GIVEN: " + scoreToSend);
			}
			if (GameLevels.currentLevel == GameLevels.TRENCH_RUN_ARCADE)
			{
				levelToSend = TrenchRunArcadeSettings.getInstance().getCurrentTrenchRunArcadeSubLevel();
				PlayerPrefs.SetInt("currentTrenchArcadeLevel", levelToSend);
				PlayerPrefs.SetInt("lastTrenchArcadeLevel", levelToSend - 1);
				if (isSubLevelUpdate && !didQuit)
				{
					DataManager.setTRAScore(levelToSend, (int)scoreToSend);
					DataManager.updateHighestTrenchRunSubLevel(levelToSend);
					DataManager.setStartingTrenchRunArcadeSubLevel(levelToSend);
				}
			}
			else if (GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
			{
				levelToSend = TrenchRunArcadeSettings.getInstance().getCurrentTrenchRunArcadeSubLevel();
				PlayerPrefs.SetInt("currentHanSoloArcadeLevel", levelToSend);
				PlayerPrefs.SetInt("lastHanSoloLevel", levelToSend - 1);
				if (isSubLevelUpdate && !didQuit)
				{
					DataManager.setHSAScore(levelToSend, (int)scoreToSend);
					DataManager.updateHighestHanSoloSubLevel(levelToSend);
					DataManager.setStartingHanSoloArcadeSubLevel(levelToSend);
				}
			}
			else if (GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
			{
				levelToSend = DogFightArcadeSettings.getInstance().getCurrentDogFightArcadeSubLevel();
				PlayerPrefs.SetInt("currentDogFightArcadeLevel", levelToSend);
				PlayerPrefs.SetInt("lastDogFightArcadeLevel", levelToSend - 1);
				if (isSubLevelUpdate && !didQuit)
				{
					DataManager.setDFAScore(levelToSend, (int)scoreToSend);
					DataManager.updateHighestDogFightSubLevel(levelToSend);
					DataManager.setstartingDogFightArcadeSubLevel(levelToSend);
				}
			}
			else
			{
				levelToSend = GameLevels.currentLevel;
				PlayerPrefs.SetInt("lastLevelCompleted", levelToSend - 1);
				PlayerPrefs.SetInt("currentLevel", levelToSend);
				if (isSubLevelUpdate && !didQuit)
				{
					UnityEngine.Debug.Log("++++++++++++++++++++ SETTING SCORES FOR MISSION: LEVEL: " + levelToSend + ", score: " + scoreToSend);
					DataManager.updateMissionlevelComplete(levelToSend);
					DataManager.setMissionScore(levelToSend, (int)scoreToSend);
					DataManager.setStartingLevel(levelToSend + 1);
				}
			}
			UnityEngine.Debug.Log("\t\t\t\t\t>>>  ^^^  UPDATE LEVELS WITH: lastLevel:" + (levelToSend - 1) + ", currentLevel" + levelToSend + ", Score: " + ScoreManager.currentScore.ToString("n0"));
		}
	}

	private void setDemoValues()
	{
		CannonsLevelSettings instance = CannonsLevelSettings.getInstance();
		ObstacleLevelSettings instance2 = ObstacleLevelSettings.getInstance();
		DarthVaderChaseLevelSettings instance3 = DarthVaderChaseLevelSettings.getInstance();
		ExhaustPortLevelSettings instance4 = ExhaustPortLevelSettings.getInstance();
		DogFightLevelSettings instance5 = DogFightLevelSettings.getInstance();
		DogFightArcadeSettings instance6 = DogFightArcadeSettings.getInstance();
		HanSoloLevelSettings instance7 = HanSoloLevelSettings.getInstance();
		TrenchRunArcadeSettings instance8 = TrenchRunArcadeSettings.getInstance();
		XWingSettings instance9 = XWingSettings.getInstance();
		instance9.trenchSensitivity = PlayerPrefs.GetFloat("trenchSensitivity");
		instance9.freeFlightSensitivity = PlayerPrefs.GetFloat("freeFlightSensitivity");
		ScoreManager.getInstance().setStartingScore(PlayerPrefs.GetInt("score"));
		SettingsManager.getInstance().controlTips = ((PlayerPrefs.GetInt("controlTips") != 0) ? true : false);
		SettingsManager.getInstance().showDarthTip = SettingsManager.getInstance().controlTips;
		XWingFlightControls instance10 = XWingFlightControls.getInstance();
		instance10.sensitivity = instance9.trenchSensitivity;
		instance10.freeFlight_sensitivity = instance9.freeFlightSensitivity;
		if (SettingsDelegate.gameLevel > GameLevels.EXHAUST_PORT)
		{
			if (SettingsDelegate.gameLevel == GameLevels.HAN_SOLO_ARCADE)
			{
				ShipModes.shipMode = ShipModes.SHIP_XWING_FALCON;
			}
			else
			{
				ShipModes.shipMode = PlayerPrefs.GetInt("shipIndex");
			}
			int shipMode = ShipModes.shipMode;
			if (shipMode == ShipModes.SHIP_XWING)
			{
				LaserManager.getInstance().updateLaserMode(LaserManager.MODE_XWING_LASERS);
			}
			else if (shipMode == ShipModes.SHIP_FALCON)
			{
				LaserManager.getInstance().updateLaserMode(LaserManager.MODE_FALCON_CARGO_LASERS);
			}
			else if (shipMode == ShipModes.SHIP_DARTH_TIE)
			{
				LaserManager.getInstance().updateLaserMode(LaserManager.MODE_TIE_LASERS);
			}
			else if (shipMode == ShipModes.SHIP_TIE_FIGHTER)
			{
				LaserManager.getInstance().updateLaserMode(LaserManager.MODE_TIE_LASERS);
			}
			else if (shipMode == ShipModes.SHIP_YWING)
			{
				LaserManager.getInstance().updateLaserMode(LaserManager.MODE_YWING_LASERS);
			}
			else if (shipMode == ShipModes.SHIP_XWING_FALCON)
			{
				LaserManager.getInstance().updateLaserMode(LaserManager.MODE_XWING_LASERS);
			}
		}
		Vector3 darthPositionSensitivity = new Vector3(0.01f, 0.025f, 0f);
		if (GameLevels.currentLevel <= GameLevels.EXHAUST_PORT)
		{
			int difficulty = DifficultySettings.difficulty;
			if (difficulty == DifficultySettings.EASY)
			{
				TrenchContainerSettings.zScale = 1.75f;
				TrenchContainerSettings.trenchContainerLength = 209f;
				instance9.setSpeed(650f);
				instance9.minSpeed = instance9.maxSpeed * 0.5f;
				instance9.updateChaseCamSettings();
				instance.rollInDistance = 1;
				instance.levelDistance = 16;
				instance.cannonCount = 2;
				instance.obstacleCount = 1;
				instance2.obstacleCount = 2;
				instance2.levelDistance = 16;
				instance7.levelDistance = 40;
				instance3.darthPositionSensitivity = darthPositionSensitivity;
				instance3.levelDistance = 16;
				instance3.darthTargetLockTime = 0.75f;
				instance3.darthTargetLockArea = 100f;
				instance4.levelDistance = 3;
				instance4.exhaustPortDistanceMultiplier = 5f;
				instance4.exhaustPortBoxColliderSize = new Vector3(1.5f, 2f, 2f);
				instance4.exhaustPortBoxColliderPosition = new Vector3(0f, 0.5f, -1f);
				instance5.levelDuration = 5f;
				instance5.tieFighterCount = 10;
				instance5.tieFighterSpeed = instance9.maxSpeed;
				instance5.nextTieFighterTargetRange = new Vector2(3f, 7f);
				instance5.tieFighterSensitivity = 0.25f;
				instance5.tieFighterNumberOfHitsToKill = 2;
				instance5.tieFighterTargetingAngle = 45;
				instance5.tieFiringAngle = 5f;
				instance5.tieFighterAggressiveness = 0.35f;
				instance5.cameraFarPlane = 8500f;
				instance6.startingDogFightArcadeSubLevel = 0;
				instance6.score = 0;
				instance6.maxTieFighterCount = 24;
				instance6.minTieFighterCount = 2;
				instance6.tieFighterCount = instance6.minTieFighterCount;
				instance6.maxLevelDuration = 5f;
				instance6.minLevelDuration = 4f;
				instance8.startingTrenchRunArcadeSubLevel = 0;
				instance8.score = 0;
			}
			else if (difficulty == DifficultySettings.MEDIUM)
			{
				TrenchContainerSettings.zScale = 1.75f;
				TrenchContainerSettings.trenchContainerLength = 209f;
				instance9.setSpeed(750f);
				instance9.minSpeed = instance9.maxSpeed * 0.5f;
				instance9.updateChaseCamSettings();
				instance.rollInDistance = 1;
				instance.levelDistance = 24;
				instance.cannonCount = 2;
				instance.obstacleCount = 1;
				instance2.obstacleCount = 2;
				instance2.levelDistance = 24;
				instance7.levelDistance = 45;
				instance3.darthPositionSensitivity = darthPositionSensitivity;
				instance3.levelDistance = 30;
				instance3.darthTargetLockTime = 0.75f;
				instance3.darthTargetLockArea = 100f;
				instance4.levelDistance = 4;
				instance4.exhaustPortDistanceMultiplier = 5f;
				instance4.exhaustPortBoxColliderSize = new Vector3(1.5f, 2f, 1f);
				instance4.exhaustPortBoxColliderPosition = new Vector3(0f, 0.5f, -1f);
				instance5.levelDuration = 5f;
				instance5.tieFighterCount = 16;
				instance5.tieFighterSpeed = instance9.maxSpeed;
				instance5.nextTieFighterTargetRange = new Vector2(1f, 7f);
				instance5.tieFighterSensitivity = 0.3f;
				instance5.tieFighterNumberOfHitsToKill = 2;
				instance5.tieFighterTargetingAngle = 90;
				instance5.tieFiringAngle = 15f;
				instance5.tieFighterAggressiveness = 0.35f;
				instance5.cameraFarPlane = 8500f;
				instance6.startingDogFightArcadeSubLevel = 0;
				instance6.score = 0;
				instance6.maxTieFighterCount = 24;
				instance6.minTieFighterCount = 2;
				instance6.tieFighterCount = instance6.minTieFighterCount;
				instance6.maxLevelDuration = 5f;
				instance6.minLevelDuration = 4f;
				instance8.startingTrenchRunArcadeSubLevel = 0;
				instance8.score = 0;
			}
			else if (difficulty == DifficultySettings.HARD)
			{
				TrenchContainerSettings.zScale = 1.75f;
				TrenchContainerSettings.trenchContainerLength = 209f;
				instance9.setSpeed(1350f);
				instance9.minSpeed = instance9.maxSpeed * 0.5f;
				instance9.updateChaseCamSettings();
				instance.rollInDistance = 3;
				instance.levelDistance = 30;
				instance.cannonCount = 2;
				instance.obstacleCount = 1;
				instance2.obstacleCount = 2;
				instance2.levelDistance = 40;
				instance7.levelDistance = 70;
				instance3.darthPositionSensitivity = darthPositionSensitivity;
				instance3.levelDistance = 30;
				instance3.darthTargetLockTime = 0.5f;
				instance3.darthTargetLockArea = 110f;
				instance4.levelDistance = 6;
				instance4.exhaustPortDistanceMultiplier = 5f;
				instance4.exhaustPortBoxColliderSize = new Vector3(1f, 2f, 0.85f);
				instance4.exhaustPortBoxColliderPosition = new Vector3(0f, 0.5f, 1.35f * -1f);
				instance5.levelDuration = 5f;
				instance5.tieFighterCount = 24;
				instance5.tieFighterSpeed = instance9.maxSpeed;
				instance5.nextTieFighterTargetRange = new Vector2(0.25f, 2f);
				instance5.tieFighterSensitivity = 0.3f;
				instance5.tieFighterNumberOfHitsToKill = 2;
				instance5.tieFighterTargetingAngle = 110;
				instance5.tieFiringAngle = 30f;
				instance5.tieFighterAggressiveness = 0.4f;
				instance5.cameraFarPlane = 8500f;
			}
			else if (difficulty == DifficultySettings.JEDI)
			{
				TrenchContainerSettings.zScale = 2f;
				TrenchContainerSettings.trenchContainerLength = 240f;
				instance9.setSpeed(1625f);
				instance9.minSpeed = instance9.maxSpeed * 0.5f;
				instance9.updateChaseCamSettings();
				instance.rollInDistance = 4;
				instance.levelDistance = 30;
				instance.cannonCount = 1;
				instance.obstacleCount = 1;
				instance2.obstacleCount = 2;
				instance2.levelDistance = 40;
				instance7.levelDistance = 80;
				instance3.darthPositionSensitivity = darthPositionSensitivity;
				instance3.levelDistance = 30;
				instance3.darthTargetLockTime = 0.5f;
				instance3.darthTargetLockArea = 115f;
				instance4.levelDistance = 8;
				instance4.exhaustPortDistanceMultiplier = 5f;
				instance4.exhaustPortBoxColliderSize = new Vector3(1f, 2f, 0.05f);
				instance4.exhaustPortBoxColliderPosition = new Vector3(0f, 0.5f, 1.25f * -1f);
				instance5.levelDuration = 5f;
				instance5.tieFighterCount = 26;
				instance5.tieFighterSpeed = instance9.maxSpeed;
				instance5.nextTieFighterTargetRange = new Vector2(0.1f, 1.5f);
				instance5.tieFighterSensitivity = 0.4f;
				instance5.tieFighterNumberOfHitsToKill = 2;
				instance5.tieFighterTargetingAngle = 115;
				instance5.tieFiringAngle = 40f;
				instance5.tieFighterAggressiveness = 0.45f;
				instance5.cameraFarPlane = 8500f;
			}
		}
		else if (GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			instance6.startingDogFightArcadeSubLevel = PlayerPrefs.GetInt("startingDogFightArcadeSubLevel");
			instance6.score = PlayerPrefs.GetInt("score");
			instance9.setSpeed(550f);
			instance9.minSpeed = instance9.maxSpeed * 0.5f;
			instance9.updateChaseCamSettings();
			instance5.tieFighterSpeed = instance9.maxSpeed;
			instance5.nextTieFighterTargetRange = new Vector2(8f, 9.4f);
			instance5.tieFighterSensitivity = 0.25f;
			instance5.tieFighterNumberOfHitsToKill = 2;
			instance5.tieFighterAggressiveness = 0.55f;
			instance5.cameraFarPlane = 8500f;
			instance6.darthFrequency = 5;
			instance6.maxTieFighterCount = 10;
			instance6.minTieFighterCount = 1;
			instance6.maxLevelDuration = 3f;
			instance6.minLevelDuration = 1f;
			instance6.maxTieFighterTargetingAngle = 120f;
			instance6.minTieFighterTargetingAngle = 90f;
			instance6.dogFightTimeMultiplier = 0.075f;
			instance6.tieFighterCountMultiplier = 1;
			instance6.tieFighterSpeedMultiplier = 50f;
			instance6.tieFighterSensitivityMultiplier = 0.015f;
			instance6.tieFighterTargetingAngleMultiplier = 6f;
			instance6.nextTieFighterTargetRangeMultiplier = 0.395f;
			instance6.minNextTieFighterTargetRangeX = 0.1f;
			instance6.minNextTieFighterTargetRangeY = 1.5f;
			instance6.nextTieFighterTargetRange = instance5.nextTieFighterTargetRange;
			instance6.currentTieFighterTargetingAngle = instance6.minTieFighterTargetingAngle;
			instance5.tieFighterTargetingAngle = checked((int)instance6.minTieFighterTargetingAngle);
			instance5.tieFiringAngle = 5f;
			instance6.tieFighterCount = instance6.minTieFighterCount;
			instance6.startingXwingSpeed = 550f;
			instance6.tieFighterSensitivity = instance5.tieFighterSensitivity;
		}
		else if (GameLevels.currentLevel == GameLevels.TRENCH_RUN_ARCADE || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			if (GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
			{
				instance8.startingTrenchRunArcadeSubLevel = PlayerPrefs.GetInt("startingHanSoloArcadeSubLevel");
			}
			else
			{
				instance8.startingTrenchRunArcadeSubLevel = PlayerPrefs.GetInt("startingTrenchRunArcadeSubLevel");
			}
			instance8.score = PlayerPrefs.GetInt("score");
			DifficultySettings.difficulty = DifficultySettings.HARD;
			instance9.setSpeed(550f);
			instance9.minSpeed = instance9.maxSpeed * 0.5f;
			instance9.updateChaseCamSettings();
			instance8.startingTrenchSectionCount = 3;
			instance8.trenchSectionMultiplier = 1;
			instance8.xWingSpeedMultiplier = 60;
			instance8.minXWingSpeedMultiplier = 5;
			instance8.rollInDistance = 1;
			instance8.levelTransitionDistance = 1;
			instance8.cannonCount = 2;
			instance8.obstacleCount = 2;
			instance8.cannonObstacleCount = 2;
			instance8.darthFrequency = 5;
			instance8.darthTargetLockTime = 0.75f;
			instance8.darthTargetLockArea = 50f;
			TrenchContainerSettings.zScale = 1.75f;
			TrenchContainerSettings.trenchContainerLength = 209f;
			instance8.cameraFarPlane = 500f;
			instance8.startingXwingSpeed = 550f;
			instance8.currentTrenchSectionCount = instance8.startingTrenchSectionCount;
			instance.cannonCount = instance8.cannonCount;
			instance.obstacleCount = instance8.cannonObstacleCount;
			instance2.obstacleCount = instance8.obstacleCount;
			instance3.darthPositionSensitivity = darthPositionSensitivity;
			instance3.darthTargetLockArea = instance8.darthTargetLockArea;
			instance3.darthTargetLockTime = instance8.darthTargetLockTime;
		}
	}

	public void Main()
	{
	}
}
