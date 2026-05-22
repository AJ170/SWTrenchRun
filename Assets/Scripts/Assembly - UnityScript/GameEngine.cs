using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class GameEngine : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class handleMissionGameOver_0024280 : GenericGenerator<WaitForSeconds>
	{
		internal bool _0024didHitExhaustPort1104;

		internal GameEngine _0024self_1105;

		public handleMissionGameOver_0024280(bool didHitExhaustPort, GameEngine self_)
		{
			_0024didHitExhaustPort1104 = didHitExhaustPort;
			_0024self_1105 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024didHitExhaustPort1104, _0024self_1105);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class startLoading_0024369 : GenericGenerator<WaitForSeconds>
	{
		internal GameEngine _0024self_1101;

		public startLoading_0024369(GameEngine self_)
		{
			_0024self_1101 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1101);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class checkLoad_0024370 : GenericGenerator<object>
	{
		internal GameEngine _0024self_1099;

		public checkLoad_0024370(GameEngine self_)
		{
			_0024self_1099 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1099);
		}
	}

	private static GameEngine instance;

	public static bool didWin = false;

	public static bool canUpdateDarthVader = false;

	public static bool canTiesFly = false;

	public static bool canDoUIUpdate = false;

	public static string GAME_STATE_LOADING_TRENCH = "loadingTrench";

	public static string GAME_STATE_MAIN_MENU = "mainMenu";

	public static string GAME_STATE_STARTING_GAME = "startingGame";

	public static string GAME_STATE_IS_PLAYING = "isPlaying";

	public static string GAME_STATE_PAUSED = "paused";

	public static string GAME_STATE_GAME_OVER = "gameOver";

	public static string GAME_STATE_SWITCHING_SCENES = "switchingScenes";

	public static string GAME_STATE_SUB_LEVEL_PAUSE = "subLevelPause";

	public static string GAME_STATE = GAME_STATE_LOADING_TRENCH;

	public static bool didQuit = false;

	public Camera mainCamera;

	public int startingLevel;

	private StateManager stateManager;

	private XWingFlightControls xfc;

	private TrenchManager tm;

	private SettingsManager settingsManager;

	private LevelManager levelManager;

	private TieFlightManager tfm;

	private DogFightGameManager dfgm;

	private CannonsManager cm;

	private UIManager uim;

	private DarthCockpit dc;

	private SoundEngine soundEngine;

	private ExhaustPortManager exhaustPortManager;

	private XwingManager xm;

	private DarthVaderManager dvm;

	private ExplosionManager em;

	private AnimatedForce af;

	private InfinitePlane ip;

	private XwingCockpit xc;

	private HanSoloGameManager hgm;

	public GameEngine()
	{
		startingLevel = 3;
	}

	public static GameEngine getInstance()
	{
		if (!instance)
		{
			instance = (GameEngine)UnityEngine.Object.FindObjectOfType(typeof(GameEngine));
			if (!instance)
			{
				UnityEngine.Debug.LogWarning("There needs to be one active GameEngine script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void Awake()
	{
		bool flag = false;
	}

	public void Start()
	{
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex != ApplicationLevels.MAIN_MENU && UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex != ApplicationLevels.GAME_OVER)
		{
			StartCoroutine_Auto(checkLoad());
		}
	}

	public IEnumerator checkLoad()
	{
		return new checkLoad_0024370(this).GetEnumerator();
	}

	private void createFPS()
	{
		FramesPerSecond_Modified.getInstance();
	}

	private IEnumerator startLoading()
	{
		return new startLoading_0024369(this).GetEnumerator();
	}

	public bool setupDifficultySettings()
	{
		return settingsManager.initializeSettings();
	}

	public void StartGamePlay()
	{
		UnityEngine.Debug.Log("\t\t\t\tStartGamePlay called");
		UnityEngine.Debug.Log("\t\t\t\tGot Past yield");
		GAME_STATE = GAME_STATE_STARTING_GAME;
		SceneManager.preloaded = SceneManager.FIFTH_CHUNK;
		if (!SoundEngine.isMusicMuted)
		{
			SoundEngine.getInstance().startMusic();
		}
		if (GameLevels.currentLevel != GameLevels.ESCAPE && GameLevels.currentLevel != GameLevels.DOG_FIGHT && GameLevels.currentLevel != GameLevels.DOG_FIGHT_ARCADE && GameLevels.currentLevel != GameLevels.HAN_SOLO_ARCADE)
		{
			SoundEngine.getInstance().StartCoroutine_Auto(SoundEngine.getInstance().loadObiWanVO());
		}
		finalizeStartGame();
	}

	public void finalizeStartGame()
	{
		SceneManager.preloaded = SceneManager.FINAL_CHUNK;
		if (GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			getInstance().mainCamera.transform.position = new Vector3(1.647556f, 302.4032f, 1490.9f * -1f);
			getInstance().mainCamera.transform.eulerAngles = new Vector3(8.025195f, 201.5132f, 350.1671f);
		}
		xfc.init();
		if ((bool)Radar.getInstance())
		{
			Radar.getInstance().init();
		}
		if (SettingsManager.getInstance().controlTips)
		{
			if (PlayerPrefs.GetInt("isPaused") == 0)
			{
				ControlsDisplay.getInstance().showControls();
				SettingsManager.getInstance().showDarthTip = true;
			}
			SettingsManager.getInstance().controlTips = false;
			SceneManager.getInstance().hide();
			goToGame();
		}
		else
		{
			canTiesFly = true;
			canDoUIUpdate = true;
			SceneManager.getInstance().hide();
			goToGame();
		}
	}

	public void goToGame()
	{
		UnityEngine.Cursor.visible = false;
		Screen.lockCursor = true;
		ScreenInfo.canLockMouse = true;
		if (GAME_STATE == GAME_STATE_IS_PLAYING)
		{
			return;
		}
		settingsManager.setRecline();
		if (GameLevels.currentLevel != GameLevels.ESCAPE && GameLevels.currentLevel != GameLevels.DOG_FIGHT && GameLevels.currentLevel != GameLevels.DOG_FIGHT_ARCADE)
		{
			SurfaceCannonEmitterController.getInstance().setFiringRange();
		}
		showUIElements(value: true);
		ScreenInfo.updateScreenMax();
		if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE || GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			dfgm.startDogFightTimer();
			xfc.setFlightControls(free: true);
			dfgm.StartCoroutine_Auto(dfgm.playStartingDogFightGameAudio());
			Radar.getInstance().updateScreenRect();
			Radar.canShowRadar = true;
			if (ShipModes.shipMode == ShipModes.SHIP_DARTH_TIE || ShipModes.shipMode == ShipModes.SHIP_TIE_FIGHTER)
			{
				LeadDetection.instance.init();
			}
		}
		else
		{
			ScreenInfo.updateScreenMax();
			ScoreManager.getInstance().resetTimer();
			if (GameLevels.currentLevel != GameLevels.TRENCH_RUN_ARCADE)
			{
				hgm.init();
			}
			if (GameLevels.currentLevel < GameLevels.EXHAUST_PORT)
			{
				DarthVaderManager.getInstance().initDarthLockAndArea();
			}
			xfc.setFlightControls(free: false);
		}
		Vector3 zero = Vector3.zero;
		Quaternion rotation = mainCamera.transform.rotation;
		Vector3 vector2 = rotation.eulerAngles = zero;
		Quaternion quaternion2 = mainCamera.transform.rotation = rotation;
		xfc.updateOriginalCameraRotation(mainCamera.transform.rotation);
		if (GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			xfc.setCockPitView(value: true);
			xfc.lastCannon = 0;
			xfc.StartCoroutine_Auto(xfc.setCurrentTurret(xfc.lastCannon));
			SoundEngine.getInstance().StartCoroutine_Auto(SoundEngine.getInstance().playYouInKid());
		}
		else if (GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE || GameLevels.currentLevel == GameLevels.HAN_SOLO)
		{
			xfc.StartCoroutine_Auto(xfc.setInTurretForHanSoloArcade());
		}
		else
		{
			xfc.setCockPitView(value: false);
		}
		SoundEngine.getInstance().playXwingEngines();
		UnityEngine.Debug.Log("========= GO TO GAME::: " + AudioListener.volume + ", muted: " + SoundEngine.isMuted + ", music Muted: " + SoundEngine.isMusicMuted);
		GAME_STATE = GAME_STATE_IS_PLAYING;
	}

	public void Update()
	{
		if (GAME_STATE == GAME_STATE_LOADING_TRENCH)
		{
			return;
		}
		if (!ScreenInfo.windowInFocus && GAME_STATE != GAME_STATE_PAUSED)
		{
			setPause(value: true);
		}
		if (canDoUIUpdate && (bool)uim)
		{
			uim.doUpdate();
		}
		if (GameLevels.currentLevel != GameLevels.ESCAPE && GameLevels.currentLevel != GameLevels.DOG_FIGHT && GameLevels.currentLevel != GameLevels.DOG_FIGHT_ARCADE && (bool)tm)
		{
			tm.doUpdate();
		}
		if (GAME_STATE == GAME_STATE_IS_PLAYING)
		{
			if (GameLevels.currentLevel != GameLevels.ESCAPE && GameLevels.currentLevel != GameLevels.DOG_FIGHT && GameLevels.currentLevel != GameLevels.DOG_FIGHT_ARCADE && (bool)tm)
			{
				if (canUpdateDarthVader && !xfc.isDead)
				{
					dc.doUpdate();
				}
				if ((GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE) && (bool)tfm)
				{
					tfm.doRadarUpdate();
				}
				if (GameLevels.currentLevel == GameLevels.EXHAUST_PORT)
				{
					exhaustPortManager.monitorXwing();
				}
			}
			else if (canTiesFly)
			{
				if ((bool)ip)
				{
					ip.doUpdate();
				}
				dfgm.checkDogFightTimer();
				tfm.doRadarUpdate();
			}
		}
		if (GAME_STATE == GAME_STATE_IS_PLAYING && (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE || GameLevels.currentLevel == GameLevels.ESCAPE || GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE) && (bool)tfm && canTiesFly)
		{
			tfm.doTieUpdate();
		}
		if (GAME_STATE == GAME_STATE_SUB_LEVEL_PAUSE && (GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE) && (bool)tfm && canTiesFly)
		{
			tfm.doTieUpdate();
		}
	}

	public void FixedUpdate()
	{
		if (GAME_STATE == GAME_STATE_IS_PLAYING || GAME_STATE == GAME_STATE_SWITCHING_SCENES || GAME_STATE == GAME_STATE_SUB_LEVEL_PAUSE)
		{
			xfc.doUpdate();
		}
		if (GAME_STATE == GAME_STATE_IS_PLAYING && (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE || GameLevels.currentLevel == GameLevels.ESCAPE || GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE) && (bool)tfm && canTiesFly)
		{
			tfm.doTieFixedUpdate();
		}
		if (GAME_STATE == GAME_STATE_SUB_LEVEL_PAUSE && (GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE) && (bool)tfm && canTiesFly)
		{
			tfm.doTieFixedUpdate();
		}
	}

	public void setCameraFarPlane()
	{
		if (GameLevels.currentLevel == GameLevels.CANNONS)
		{
			mainCamera.farClipPlane = SettingsManager.getInstance().cannonsLevelSettings.cameraFarPlane;
		}
		else if (GameLevels.currentLevel == GameLevels.OBSTACLES || GameLevels.currentLevel == GameLevels.DARTH_VADER_CHASE)
		{
			mainCamera.farClipPlane = SettingsManager.getInstance().obstacleLevelSettings.cameraFarPlane;
		}
		else if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE || GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			mainCamera.farClipPlane = SettingsManager.getInstance().dogFightLevelSettings.cameraFarPlane;
		}
		else if (GameLevels.currentLevel == GameLevels.TRENCH_RUN_ARCADE)
		{
			mainCamera.farClipPlane = SettingsManager.getInstance().trenchRunArcadeSettings.cameraFarPlane;
		}
		else
		{
			mainCamera.farClipPlane = SettingsManager.getInstance().exhaustPortLevelSettings.cameraFarPlane;
		}
	}

	public void setPause(bool value)
	{
		UnityEngine.Debug.Log(" SET PAUSE: " + value);
		SoundEngine.getInstance().pauseSound(value);
		if (!value)
		{
			GAME_STATE = GAME_STATE_IS_PLAYING;
			Time.timeScale = 1f;
			ScreenInfo.canLockMouse = true;
			Screen.lockCursor = true;
			UnityEngine.Cursor.visible = false;
		}
		else
		{
			Time.timeScale = 0f;
			ScreenInfo.canLockMouse = false;
			Screen.lockCursor = false;
			UnityEngine.Cursor.visible = true;
			GAME_STATE = GAME_STATE_PAUSED;
		}
	}

	public IEnumerator handleMissionGameOver(bool didHitExhaustPort)
	{
		return new handleMissionGameOver_0024280(didHitExhaustPort, this).GetEnumerator();
	}

	public void showUIElements(bool value)
	{
		ScoreDisplay.getInstance().showScoreDisplay(value);
		LivesDisplay.getInstance().showLivesDisplay(value);
		ShieldsDisplay.getInstance().showShieldsDisplay(value);
	}

	public void handleArcadeGameOver()
	{
	}

	public void resetForRollIn()
	{
		notifyRollInListeners();
	}

	public void notifyRollInListeners()
	{
		CannonsManager.getInstance().resetForRollIn();
		ObstaclesManager.getInstance().resetForRollIn();
		DarthObstaclesManager.getInstance().resetForRollIn();
		ExhaustPortManager.getInstance().resetForRollIn();
		DarthCockpit.getInstance().resetForRollIn();
		DarthVaderManager.getInstance().resetForRollIn();
	}

	public void handleSettingsIntializeComplete()
	{
	}

	public void handleObstaclesCreationComplete()
	{
		TrenchManager.getInstance().setInitialPositionOfTrenchContainers();
		SceneManager.preloaded = SceneManager.THIRD_CHUNK;
		StartGamePlay();
	}

	public void handleTieFighterCreationComplete()
	{
		SceneManager.preloaded = SceneManager.THIRD_CHUNK;
		StartGamePlay();
	}

	public void handleTrenchCreationComplete(TrenchCreationCompleteEvent e)
	{
		UnityEngine.Debug.Log("handleTrenchCreationComplete");
		if (GameLevels.currentLevel != GameLevels.HAN_SOLO_ARCADE)
		{
			CannonsManager.getInstance().createCannons();
			ObstaclesManager.getInstance().createObstacles();
			DarthObstaclesManager.getInstance().createObstacles();
			ExhaustPortManager.getInstance().resetForRollIn();
		}
		else
		{
			TrenchManager.getInstance().setInitialPositionOfTrenchContainers();
			SceneManager.preloaded = 60;
			StartGamePlay();
		}
	}

	public void Main()
	{
	}
}
