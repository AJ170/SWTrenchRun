using Boo.Lang.Runtime;
using System;
using UnityEngine;

[Serializable]
public class LevelManager
{
	private static LevelManager _instance;

	private CannonsManager cm;

	private ObstaclesManager om;

	private DarthObstaclesManager dom;

	private ExhaustPortManager epm;

	private TrenchManager tm;

	private DarthVaderManager dvm;

	private HanSoloGameManager hgm;

	public static LevelManager getInstance()
	{
		if (RuntimeServices.EqualityOperator(_instance, null))
		{
			_instance = new LevelManager();
		}
		return _instance;
	}

	public static int getApplicationLevelForGameLevel()
	{
		int gameLevel = SettingsDelegate.gameLevel;
		if (gameLevel == GameLevels.ESCAPE)
		{
			return ApplicationLevels.ESCAPE;
		}
		if (gameLevel == GameLevels.DOG_FIGHT)
		{
			return ApplicationLevels.DOG_FIGHT;
		}
		if (gameLevel == GameLevels.CANNONS)
		{
			return ApplicationLevels.TRENCH_RUN;
		}
		if (gameLevel == GameLevels.OBSTACLES)
		{
			return ApplicationLevels.TRENCH_RUN;
		}
		if (gameLevel == GameLevels.HAN_SOLO)
		{
			return ApplicationLevels.TRENCH_RUN;
		}
		if (gameLevel == GameLevels.DARTH_VADER_CHASE)
		{
			return ApplicationLevels.TRENCH_RUN;
		}
		if (gameLevel == GameLevels.EXHAUST_PORT)
		{
			return ApplicationLevels.TRENCH_RUN;
		}
		if (gameLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			return ApplicationLevels.DOG_FIGHT;
		}
		if (gameLevel == GameLevels.TRENCH_RUN_ARCADE)
		{
			return ApplicationLevels.TRENCH_RUN;
		}
		if (gameLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			return ApplicationLevels.TRENCH_RUN;
		}
		int result = default(int);
		return result;
	}

	public void setInitialLevel(int level)
	{
		GameLevels.currentLevel = level;
		if (GameLevels.currentLevel != GameLevels.ESCAPE && GameLevels.currentLevel != GameLevels.DOG_FIGHT && GameLevels.currentLevel != GameLevels.DOG_FIGHT_ARCADE)
		{
			cm = CannonsManager.getInstance();
			om = ObstaclesManager.getInstance();
			dom = DarthObstaclesManager.getInstance();
			epm = ExhaustPortManager.getInstance();
			tm = TrenchManager.getInstance();
			dvm = DarthVaderManager.getInstance();
			hgm = HanSoloGameManager.getInstance();
		}
	}

	public void levelComplete(int level)
	{
		if (TrenchContainerSettings.currentSection == TrenchContainerSettings.SHOW_MISSION_LEVEL_COMPLETE || level <= GameLevels.DOG_FIGHT)
		{
			UnityEngine.Debug.Log("%%%%%%%%%%%%%%%%%%%%%%% LEVEL MANAGER.LEVEL COMPLETE: " + TrenchContainerSettings.currentSection + ", level: " + level);
			if (level == GameLevels.ESCAPE)
			{
				SettingsDelegate.gameLevel = GameLevels.DOG_FIGHT;
				SceneManager.getInstance().switchScenes();
			}
			else if (level == GameLevels.DOG_FIGHT)
			{
				SettingsDelegate.gameLevel = GameLevels.CANNONS;
				SceneManager.getInstance().switchScenes();
			}
			else if (level == GameLevels.CANNONS)
			{
				UnityEngine.Debug.Log("^^^^^^^^^^^^^^^^^^^^^^^^^^^ SHOULD UPDATE SCORE FOR CANNONS");
				SettingsService.getInstance().updateLevelAndScore(isSubLevelUpdate: true, didQuit: false);
			}
			else if (level == GameLevels.OBSTACLES)
			{
				UnityEngine.Debug.Log("^^^^^^^^^^^^^^^^^^^^^^^^^^^ SHOULD UPDATE SCORE FOR OBSTACLES");
				SettingsService.getInstance().updateLevelAndScore(isSubLevelUpdate: true, didQuit: false);
			}
			else if (level == GameLevels.HAN_SOLO)
			{
				UnityEngine.Debug.Log("^^^^^^^^^^^^^^^^^^^^^^^^^^^ SHOULD UPDATE SCORE FOR HAN SOLO");
				SettingsService.getInstance().updateLevelAndScore(isSubLevelUpdate: true, didQuit: false);
			}
			else if (level == GameLevels.DARTH_VADER_CHASE)
			{
				UnityEngine.Debug.Log("^^^^^^^^^^^^^^^^^^^^^^^^^^^ SHOULD UPDATE SCORE FOR DARTH");
				SettingsService.getInstance().updateLevelAndScore(isSubLevelUpdate: true, didQuit: false);
			}
		}
	}

	public void stateChange(int previous, int current)
	{
		if (current == TrenchContainerSettings.CANNON_SECTION)
		{
			if (GameLevels.currentLevel != GameLevels.TRENCH_RUN_ARCADE && GameLevels.currentLevel != GameLevels.HAN_SOLO_ARCADE)
			{
				GameLevels.currentLevel = GameLevels.CANNONS;
				ShieldsDisplay.getInstance().loadImages(ShipModes.SHIP_XWING_FALCON);
				ScoreManager.getInstance().resetTimer();
				LaserManager.getInstance().updateLaserMode(LaserManager.MODE_XWING_LASERS);
			}
			GameEngine.getInstance().setCameraFarPlane();
		}
		else if (current == TrenchContainerSettings.OBSTACLE_SECTION)
		{
			if (GameLevels.currentLevel != GameLevels.TRENCH_RUN_ARCADE && GameLevels.currentLevel != GameLevels.HAN_SOLO_ARCADE)
			{
				GameLevels.currentLevel = GameLevels.OBSTACLES;
				ShieldsDisplay.getInstance().loadImages(ShipModes.SHIP_XWING_FALCON);
				ScoreManager.getInstance().resetTimer();
				LaserManager.getInstance().updateLaserMode(LaserManager.MODE_XWING_LASERS);
			}
			GameEngine.getInstance().setCameraFarPlane();
		}
		else if (current == TrenchContainerSettings.HAN_SOLO_ENTER_TURRET)
		{
			if (GameLevels.currentLevel != GameLevels.TRENCH_RUN_ARCADE && GameLevels.currentLevel != GameLevels.HAN_SOLO_ARCADE)
			{
				GameLevels.currentLevel = GameLevels.HAN_SOLO;
				HanSoloGameManager.gameMode = HanSoloGameManager.GAME_MODE_CANNONS;
				ShieldsDisplay.getInstance().loadImages(ShipModes.SHIP_XWING_FALCON);
				ScoreManager.getInstance().resetTimer();
				LaserManager.getInstance().updateLaserMode(LaserManager.MODE_FALCON_LASERS);
			}
			GameEngine.getInstance().setCameraFarPlane();
		}
		else if (current == TrenchContainerSettings.DARTH_VADER_CHASE_SECTION)
		{
			if (GameLevels.currentLevel != GameLevels.TRENCH_RUN_ARCADE && GameLevels.currentLevel != GameLevels.HAN_SOLO_ARCADE)
			{
				GameLevels.currentLevel = GameLevels.DARTH_VADER_CHASE;
				ShieldsDisplay.getInstance().loadImages(ShipModes.SHIP_XWING_FALCON);
				ScoreManager.getInstance().resetTimer();
				LaserManager.getInstance().updateLaserMode(LaserManager.MODE_XWING_LASERS);
			}
			GameEngine.getInstance().setCameraFarPlane();
		}
		else if (current == TrenchContainerSettings.START_EXHAUST_PORT)
		{
			if (GameLevels.currentLevel != GameLevels.TRENCH_RUN_ARCADE && GameLevels.currentLevel != GameLevels.HAN_SOLO_ARCADE)
			{
				GameLevels.currentLevel = GameLevels.EXHAUST_PORT;
				ShieldsDisplay.getInstance().loadImages(ShipModes.SHIP_XWING_FALCON);
				ScoreManager.getInstance().resetTimer();
				ShieldsDisplay.getInstance().updateDisplay();
				LaserManager.getInstance().updateLaserMode(LaserManager.MODE_TORPEDOES);
				CrosshairManager.getInstance().swapCrosshairs();
				SoundEngine.getInstance().playExhaustPortMusic();
			}
			GameEngine.getInstance().setCameraFarPlane();
		}
	}

	public void handleCurrentTrenchSection(TrenchContainer tc)
	{
		UnityEngine.Debug.Log("****************************  HANDLE CURRENT TRENCH SECTION: assignedState: " + tc.assignedState + ", container: " + tc.gameObject.name);
		int assignedState = tc.assignedState;
		if (assignedState == TrenchContainerSettings.HAN_SOLO_ENTER_TURRET)
		{
			hgm.StartCoroutine_Auto(hgm.handleTrenchSectionMove(tc));
		}
		else if (assignedState == TrenchContainerSettings.HAN_SOLO_SECTION)
		{
			hgm.StartCoroutine_Auto(hgm.handleTrenchSectionMove(tc));
		}
		else if (assignedState == TrenchContainerSettings.HAN_SOLO_TRANSITION_TIES)
		{
			hgm.StartCoroutine_Auto(hgm.handleTrenchSectionMove(tc));
		}
		else if (assignedState == TrenchContainerSettings.HAN_SOLO_EXIT_TURRET)
		{
			hgm.StartCoroutine_Auto(hgm.handleTrenchSectionMove(tc));
		}
	}

	public void handleTrenchSectionMove(TrenchSectionMoveEvent e)
	{
		UnityEngine.Debug.Log("^^^^^^^^^^^^^^^^^^^^^^^^^ LevelManager.handleTrenchSectionMove: container: " + e.trenchContainer.gameObject.name + ", assignedState " + e.trenchContainer.assignedState);
		int assignedState = e.trenchContainer.assignedState;
		if (assignedState == TrenchContainerSettings.CANNON_SECTION)
		{
			cm.resetForRollIn();
			cm.handleTrenchSectionMove(e);
		}
		else if (assignedState == TrenchContainerSettings.OBSTACLE_SECTION)
		{
			om.resetForRollIn();
			om.handleTrenchSectionMove(e);
		}
		else if (assignedState == TrenchContainerSettings.DARTH_VADER_CHASE_SECTION)
		{
			dom.resetForRollIn();
			dom.handleTrenchSectionMove(e);
			dvm.handleTrenchSectionMove(e);
		}
		else if (assignedState == TrenchContainerSettings.EXHAUST_PORT_SECTION)
		{
			epm.handleTrenchSectionMove(e);
		}
		if ((!TrenchManager.getInstance().currentTrenchContainer || e.trenchContainer.assignedState != TrenchManager.getInstance().currentTrenchContainer.assignedState) && (bool)TrenchManager.getInstance().currentTrenchContainer)
		{
			int assignedState2 = TrenchManager.getInstance().currentTrenchContainer.assignedState;
			if (assignedState2 == TrenchContainerSettings.CANNON_SECTION)
			{
				cm.resetForRollIn();
			}
			else if (assignedState2 == TrenchContainerSettings.OBSTACLE_SECTION)
			{
				om.resetForRollIn();
			}
			else if (assignedState2 == TrenchContainerSettings.DARTH_VADER_CHASE_SECTION)
			{
				dom.resetForRollIn();
			}
		}
	}

	public void Main()
	{
	}
}
