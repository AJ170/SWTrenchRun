using Boo.Lang;
using Boo.Lang.Runtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityScript.Lang;
using UnityServer;
using UnityServer.Devices;

[Serializable]
public class UIManager : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class showExhaustPortTip_0024315 : GenericGenerator<WaitForSeconds>
	{
		internal UIManager _0024self_1317;

		public showExhaustPortTip_0024315(UIManager self_)
		{
			_0024self_1317 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1317);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class pauseGame_0024317 : GenericGenerator<object>
	{
		internal UIManager _0024self_1319;

		public pauseGame_0024317(UIManager self_)
		{
			_0024self_1319 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1319);
		}
	}

	private static UIManager instance;

	public static string COCKPIT_XWING = "cockpitXwing";

	public static string COCKPIT_DARTH = "cockpitDarth";

	public GUISkin pauseButtonSkin;

	public GUISkin resumeButtonSkin;

	public GUISkin exitButtonSkin;

	public GUISkin infoSkin;

	public GUISkin scoreSkin;

	public GUISkin dfTimeSkin;

	public GUISkin dfScoreSkin;

	public GUISkin trScoreSkin;

	public Texture2D pauseTexture;

	public Rect pauseRect;

	public Rect resumeRect;

	public Rect exitRect;

	public Rect fullScreen_btn_set_rect;

	private Rect on_btn_rect;

	private Rect off_btn_rect;

	private Texture2D on_selected_img;

	private Texture2D on_deselected_img;

	private Texture2D off_selected_img;

	private Texture2D off_deselected_img;

	private string on_selected_path;

	private string on_deselected_path;

	private string off_selected_path;

	private string off_deselected_path;

	public Texture2D missionLevelCompleteTexture;

	public Texture2D exhaustPortLevelCompleteTexture;

	private Texture2D background;

	public Rect sensitivityTitleRect;

	public GUIQuadMgr gqm;

	public bool canToggleCockpit;

	public string arcadeSubLevelCompletionMessage;

	private XWingFlightControls xfc;

	private XwingManager xm;

	private SoundEngine sfx;

	private LaserManager laserMgr;

	private GameEngine gameEngine;

	private DogFightGameManager dfgm;

	private TieFlightManager tfm;

	private Radar radar;

	private int pbtnWidth;

	private int pbtnHeight;

	private int dgInfoWidth;

	private int dgInfoHeight;

	private float percent;

	private float trange;

	private float drange;

	private float sliderLevel;

	private int ffSensitivity;

	private int tfSensitivity;

	public int topBuffer;

	private int leftBuffer;

	private Texture2D sliderBGGray;

	private int currentFullScreen;

	private int fullScreenSelection;

	public Rect fullScreenOnRect;

	public Rect fullScreenOffRect;

	private Texture2D rectTest;

	private bool isShowingMissionLevelComplete;

	private Texture2D levelTextureToShow;

	private float mlca;

	private float startTime;

	private string displayStr;

	private int strLen;

	private int i;

	private float mx;

	private float my;

	private bool isMouseDown;

	private bool isMouseReleased;

	private bool canFireLasers;

	private bool canPauseGame;

	private iPhoneTouch evt;

	private float xpos;

	private float ypos;

	private int phase;

	private bool applyBrakes;

	private bool hasSetLaserFire;

	public UnityServer.Devices.iPhone iPhoneInput;

	private bool hadPhone;

	public UIManager()
	{
		pauseRect = new Rect(0f, 0f, 354f, 315f);
		resumeRect = new Rect(0f, 0f, 111f, 26f);
		exitRect = new Rect(0f, 0f, 111f, 26f);
		fullScreen_btn_set_rect = new Rect(0f, 0f, 125f, 29f);
		on_btn_rect = new Rect(0f, 0f, 63f, 29f);
		off_btn_rect = new Rect(63f, 0f, 62f, 29f);
		on_selected_path = "bitmaps/GUI/settings_v2/on-btn-selected";
		on_deselected_path = "bitmaps/GUI/settings_v2/on-btn-deselected";
		off_selected_path = "bitmaps/GUI/settings_v2/off-btn-selected";
		off_deselected_path = "bitmaps/GUI/settings_v2/off-btn-deselected";
		sensitivityTitleRect = new Rect(0f, 0f, 125f, 10f);
		canToggleCockpit = true;
		arcadeSubLevelCompletionMessage = "Level Complete";
		pbtnWidth = 78;
		pbtnHeight = 28;
		dgInfoWidth = 250;
		dgInfoHeight = 150;
		topBuffer = 0;
		leftBuffer = 165;
		currentFullScreen = 0;
		fullScreenSelection = 0;
		fullScreenOnRect = new Rect(220f, 201f, 61f, 26f);
		fullScreenOffRect = new Rect(283f, 201f, 61f, 26f);
		isShowingMissionLevelComplete = false;
		mlca = 0f;
		i = 0;
		isMouseDown = false;
		isMouseReleased = false;
		canFireLasers = true;
		canPauseGame = true;
		applyBrakes = false;
		hasSetLaserFire = false;
		hadPhone = false;
	}

	public static UIManager getInstance()
	{
		if (!instance)
		{
			instance = (UIManager)UnityEngine.Object.FindObjectOfType(typeof(UIManager));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active UIManager script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public static Vector2 getScreenSize()
	{
		if (Application.isEditor)
		{
			return new Vector2(Screen.width, Screen.height);
		}
		return new Vector2(Screen.width, Screen.height);
		IL_0021:
		Vector2 result;
		return result;
	}

	public void Start()
	{
		if (Extensions.get_length((System.Array)DeviceStore.GetInstance().GetDevicesOfType(UnityServer.DeviceType.iPhone)) > 0)
		{
			iPhoneInput = (UnityServer.Devices.iPhone)DeviceStore.GetInstance().GetDevicesOfType(UnityServer.DeviceType.iPhone)[0];
		}
		xfc = XWingFlightControls.getInstance();
		xm = XwingManager.getInstance();
		sfx = SoundEngine.getInstance();
		laserMgr = LaserManager.getInstance();
		gameEngine = GameEngine.getInstance();
		if (SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT || SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT_ARCADE || SettingsDelegate.gameLevel == GameLevels.ESCAPE)
		{
			tfm = TieFlightManager.getInstance();
			dfgm = DogFightGameManager.getInstance();
			radar = Radar.getInstance();
		}
		if (PlayerPrefs.HasKey("sensitivityLevel"))
		{
			sliderLevel = PlayerPrefs.GetFloat("sensitivityLevel");
		}
		else
		{
			sliderLevel = 50f;
		}
		if ((bool)Radar.getInstance())
		{
			radar = Radar.getInstance();
		}
		doUpdate();
	}

	public void showCockpit(string cockpit)
	{
		if (cockpit == COCKPIT_XWING)
		{
			XwingCockpit.getInstance().showCockpit(value: true);
		}
		else if (cockpit == COCKPIT_DARTH)
		{
			if (XwingCockpit.getInstance().doShowCockpit)
			{
				XwingCockpit.getInstance().showCockpit(value: false);
			}
			DarthCockpit.getInstance().showCockpit(value: true);
		}
	}

	public void hideCockpit(string cockpit)
	{
		if (cockpit == COCKPIT_XWING)
		{
			XwingCockpit.getInstance().showCockpit(value: false);
		}
		else if (cockpit == COCKPIT_DARTH)
		{
			DarthCockpit.getInstance().showCockpit(value: false);
		}
	}

	public GUIQuadObjDynamic addGUIObject()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		GameObject gameObject = new GameObject();
		gameObject.transform.parent = ((Component)gqm).transform;
		gameObject.layer = 16;
		gameObject.name = "GUIQuadObj";
		GUIQuadObjDynamic val = gameObject.AddComponent(typeof(GUIQuadObjDynamic));
		val.pGUIQuadMgr = gqm;
		return val;
	}

	public void handleQuit()
	{
		UnityEngine.Debug.Log("::::::::::::::: DID QUIT GAME");
		GameEngine.didQuit = true;
		unPauseGame();
		GameEngine.getInstance().StartCoroutine_Auto(GameEngine.getInstance().handleMissionGameOver(didHitExhaustPort: false));
	}

	private void drawSlider()
	{
		GUI.skin = infoSkin;
		GUI.DrawTexture(new Rect(0f, 0f, 810f, 540f), sliderBGGray);
		checked
		{
			GUI.Label(new Rect(440 - leftBuffer, 303 + topBuffer, 10f, 26f), "1");
			GUI.Label(new Rect(455 + 247 - leftBuffer, 303 + topBuffer, 40f, 26f), "100");
			sliderLevel = Mathf.Floor(GUI.HorizontalSlider(new Rect(455 - leftBuffer, 308 + topBuffer, 237f, 26f), sliderLevel, 1f, 100f));
			GUI.Label(new Rect(unchecked(455f + (455f * 0.5f - 237f * 0.5f) - (float)leftBuffer), 328 + topBuffer, 40f, 26f), sliderLevel.ToString());
		}
		percent = sliderLevel / 100f;
		trange = Settings.MAX_TRENCH_SENSITIVITY - Settings.MIN_TRENCH_SENSITIVITY;
		tfSensitivity = Mathf.FloorToInt(Settings.MIN_TRENCH_SENSITIVITY + trange * percent);
		drange = Settings.MAX_DOG_FIGHT_SENSITIVITY - Settings.MIN_DOG_FIGHT_SENSITIVITY;
		ffSensitivity = Mathf.FloorToInt(Settings.MIN_DOG_FIGHT_SENSITIVITY + drange * percent);
		if (Settings.currentLevelValue != sliderLevel)
		{
			XWingSettings.getInstance().freeFlightSensitivity = ffSensitivity;
			XWingSettings.getInstance().trenchSensitivity = tfSensitivity;
			xfc.sensitivity = tfSensitivity;
			xfc.freeFlight_sensitivity = ffSensitivity;
			PlayerPrefs.SetFloat("trenchSensitivity", tfSensitivity);
			PlayerPrefs.SetFloat("freeFlightSensitivity", ffSensitivity);
			UnityEngine.Debug.Log("Setting Level: " + sliderLevel + ", ffSensitivity: " + ffSensitivity + ", drange: " + drange + ", percent: " + percent);
			PlayerPrefs.SetFloat("sensitivityLevel", sliderLevel);
		}
		Settings.currentLevelValue = sliderLevel;
	}

	public void updateFullScreenSelection(int value)
	{
		fullScreenSelection = value;
		currentFullScreen = fullScreenSelection;
		if (SettingsManager.getInstance() != null)
		{
			SettingsManager.getInstance().goFullScreen = ((fullScreenSelection != 0) ? true : false);
		}
	}

	private void drawFullScreen()
	{
		if (fullScreenOnRect.Contains(new Vector2(mx, my)) && isMouseReleased)
		{
			if (ScreenInfo.isIE8Win7)
			{
				DialogManager.getInstance().StartCoroutine_Auto(DialogManager.getInstance().showDialog(DialogManager.ALERT_IE8, isModal: true));
			}
			else
			{
				fullScreenSelection = 1;
				isMouseReleased = false;
			}
		}
		else if (fullScreenOffRect.Contains(new Vector2(mx, my)) && isMouseReleased)
		{
			if (ScreenInfo.isIE8Win7)
			{
				DialogManager.getInstance().StartCoroutine_Auto(DialogManager.getInstance().showDialog(DialogManager.ALERT_IE8, isModal: true));
			}
			else
			{
				fullScreenSelection = 0;
				isMouseReleased = false;
			}
		}
		GUI.BeginGroup(fullScreen_btn_set_rect);
		switch (fullScreenSelection)
		{
		case 0:
			GUI.DrawTexture(on_btn_rect, on_deselected_img);
			GUI.DrawTexture(off_btn_rect, off_selected_img);
			break;
		case 1:
			GUI.DrawTexture(on_btn_rect, on_selected_img);
			GUI.DrawTexture(off_btn_rect, off_deselected_img);
			break;
		}
		GUI.EndGroup();
		if (currentFullScreen != fullScreenSelection)
		{
			PlayerPrefs.SetInt("fullScreen", fullScreenSelection);
			if (SettingsManager.getInstance() != null)
			{
				ScreenInfo.getInstance().StartCoroutine_Auto(ScreenInfo.getInstance().setFullScreen((fullScreenSelection != 0) ? true : false));
			}
		}
		currentFullScreen = fullScreenSelection;
	}

	public void handleLevelChange(int previousLevel)
	{
		if (TrenchContainerSettings.currentSection == TrenchContainerSettings.SHOW_MISSION_LEVEL_COMPLETE)
		{
			levelTextureToShow = missionLevelCompleteTexture;
			isShowingMissionLevelComplete = true;
			mlca = 1f;
			startTime = Time.realtimeSinceStartup;
		}
	}

	public IEnumerator showExhaustPortTip()
	{
		return new showExhaustPortTip_0024315(this).GetEnumerator();
	}

	private void showMissionLevelComplete()
	{
		if (Time.realtimeSinceStartup - startTime > 1f)
		{
			mlca -= 0.01f;
			if (!(mlca > 0.02f))
			{
				isShowingMissionLevelComplete = false;
				mlca = 0f;
			}
		}
		if (!levelTextureToShow)
		{
			UnityEngine.Debug.LogWarning("UIManager tried to show a level completion sign, but the texture was not set: " + GameLevels.currentLevel);
			return;
		}
		float a = mlca;
		Color color = GUI.color;
		color.a = a;
		Color color3 = GUI.color = color;
		GUI.BeginGroup(new Rect((float)Screen.width * 0.5f - 405f, (float)Screen.height * 0.5f - 270f, 810f, 540f));
		GUI.DrawTexture(new Rect(0f, 0f, 810f, 540f), levelTextureToShow);
		GUI.EndGroup();
	}

	public void OnGUI()
	{
		GUI.skin = infoSkin;
		if (GameEngine.GAME_STATE == GameEngine.GAME_STATE_PAUSED)
		{
			GUI.DrawTexture(new Rect(0f, 0f, ScreenInfo.width, ScreenInfo.width), background);
			GUI.BeginGroup(new Rect((float)Screen.width * 0.5f - 405f, (float)Screen.height * 0.5f - 270f, 810f, 540f));
			if (Input.GetMouseButtonDown(0) && ScreenInfo.windowInFocus)
			{
				isMouseDown = true;
			}
			else if (Input.GetMouseButtonUp(0) || !ScreenInfo.windowInFocus)
			{
				if (ScreenInfo.windowInFocus && isMouseDown)
				{
					isMouseReleased = true;
				}
				isMouseDown = false;
			}
			if (!DialogManager.isShowingModalAlert)
			{
				Vector3 mousePosition = UnityEngine.Input.mousePosition;
				mx = mousePosition.x - ((float)Screen.width * 0.5f - 405f);
				float num = 540f;
				Vector3 mousePosition2 = UnityEngine.Input.mousePosition;
				my = num - (mousePosition2.y - ((float)Screen.height * 0.5f - 270f));
			}
			else
			{
				mx = -10000f;
				my = -10000f;
			}
			GUI.DrawTexture(pauseRect, pauseTexture);
			if (resumeRect.Contains(new Vector2(mx, my)) && isMouseReleased)
			{
				unPauseGame();
				isMouseReleased = false;
			}
			else if ((exitRect.Contains(new Vector2(mx, my)) && isMouseReleased) || UnityEngine.Input.GetKeyUp(KeyCode.E) || UnityEngine.Input.GetKeyUp(KeyCode.X))
			{
				if (GameEngine.GAME_STATE == GameEngine.GAME_STATE_GAME_OVER)
				{
					return;
				}
				handleQuit();
				isMouseReleased = false;
			}
			drawFullScreen();
			drawSlider();
			GUI.EndGroup();
			isMouseReleased = false;
		}
		if (GameEngine.GAME_STATE == GameEngine.GAME_STATE_SUB_LEVEL_PAUSE)
		{
			GUI.skin = scoreSkin;
			GUI.BeginGroup(new Rect((float)Screen.width * 0.5f - 405f, (float)Screen.height * 0.5f - 270f, 810f, 540f));
			if (GUI.Button(new Rect(405f - (float)dgInfoWidth * 0.5f, 270f - (float)dgInfoHeight * 0.5f, dgInfoWidth, dgInfoHeight), arcadeSubLevelCompletionMessage))
			{
			}
			GUI.EndGroup();
		}
		if (!(GameEngine.GAME_STATE == GameEngine.GAME_STATE_IS_PLAYING) && !(GameEngine.GAME_STATE == GameEngine.GAME_STATE_SUB_LEVEL_PAUSE) && !(GameEngine.GAME_STATE == GameEngine.GAME_STATE_PAUSED))
		{
			return;
		}
		displayStr = string.Empty;
		strLen = 0;
		i = 0;
		if (GameLevels.currentLevel != GameLevels.TRENCH_RUN_ARCADE && (bool)radar)
		{
			radar.doOnGUI();
		}
		checked
		{
			GUI.BeginGroup(new Rect(Screen.width - 810, 0f, 810f, 540f));
			if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE || GameLevels.currentLevel == GameLevels.ESCAPE)
			{
				displayStr = ScoreManager.currentScore.ToString("n0");
				if ((bool)xm && xm.xwingLives != 0)
				{
					strLen = 12 - displayStr.Length;
					for (i = 0; i < strLen; i++)
					{
						displayStr += " ";
					}
					displayStr += xm.xwingLives.ToString();
				}
				if ((bool)tfm)
				{
					int num2 = (Extensions.get_length(tfm.getTieCount().ToString()) != 2) ? 19 : 18;
					strLen = num2 - displayStr.Length;
					for (i = 0; i < strLen; i++)
					{
						displayStr += " ";
					}
					displayStr += tfm.getTieCount().ToString();
				}
				if ((bool)dfgm)
				{
					strLen = 25 - displayStr.Length;
					for (i = 0; i < strLen; i++)
					{
						displayStr += " ";
					}
					displayStr += dfgm.timeToShow;
				}
				GUI.skin = dfScoreSkin;
				GUI.Label(new Rect(523f, 8f, 288f, 35f), displayStr);
			}
			else
			{
				displayStr = ScoreManager.currentScore.ToString("n0");
				int num3 = Mathf.Abs(StateManager.courseListDistance * 100);
				strLen = 13 - displayStr.Length;
				for (i = 0; i < strLen; i++)
				{
					displayStr += " ";
				}
				displayStr += num3.ToString() + "m";
				if ((bool)xm && xm.xwingLives != 0)
				{
					strLen = 20 - displayStr.Length;
					for (i = 0; i < strLen; i++)
					{
						displayStr += " ";
					}
					displayStr += xm.xwingLives.ToString();
				}
				GUI.skin = trScoreSkin;
				GUI.Label(new Rect(574f, 8f, 237f, 35f), displayStr);
			}
			GUI.EndGroup();
			if (GameEngine.GAME_STATE == GameEngine.GAME_STATE_IS_PLAYING && isShowingMissionLevelComplete)
			{
				showMissionLevelComplete();
			}
		}
	}

	public void fireTemporaryLasers()
	{
		LaserManager.getInstance().fireNextCannon();
	}

	public void doUpdate()
	{
		iPhoneInput = BrassMonkeyDetection.iphone;
		if (iPhoneInput != null)
		{
			updateTouches();
		}
		else
		{
			checkFiring();
		}
	}

	private void checkFiring()
	{
		if (GameEngine.GAME_STATE == GameEngine.GAME_STATE_IS_PLAYING)
		{
			if ((Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)) && !xm.isDead && !xfc.inTransition)
			{
				laserMgr.setCanFire(value: true);
				hasSetLaserFire = true;
			}
			else if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1))
			{
				laserMgr.setCanFire(value: false);
				hasSetLaserFire = false;
			}
			if (!xm.isDead && !xfc.inTransition && GameLevels.currentLevel != GameLevels.EXHAUST_PORT)
			{
				if (UnityEngine.Input.GetKeyDown(KeyCode.Space))
				{
					applyBrakes = true;
					xm.switchBrakes(value: true);
				}
				else if (UnityEngine.Input.GetKeyUp(KeyCode.Space))
				{
					applyBrakes = false;
					xm.switchBrakes(value: false);
				}
			}
		}
		checkKeyboardControls();
	}

	private void checkKeyboardControls()
	{
		if (typeof(ControlsDisplay) != null && ControlsDisplay.doShowControls)
		{
			return;
		}
		if (UnityEngine.Input.GetKeyUp(KeyCode.C) && canToggleCockpit && !xfc.inTransition && xfc.canFireWeapons && !xfc.isDead && (GameEngine.GAME_STATE == GameEngine.GAME_STATE_IS_PLAYING || GameEngine.GAME_STATE == GameEngine.GAME_STATE_SUB_LEVEL_PAUSE) && (ShipModes.shipMode != ShipModes.SHIP_XWING_FALCON || !xfc.turretMode))
		{
			if (GameLevels.currentLevel == GameLevels.ESCAPE)
			{
				UnityEngine.Debug.Log("TURRET CLICKED");
				xfc.lastCannon = ((xfc.lastCannon == 0) ? 1 : 0);
				xfc.StartCoroutine_Auto(xfc.setCurrentTurret(xfc.lastCannon));
			}
			else
			{
				xfc.setCockPitView(!XWingFlightControls.getInstance().cockpitView);
			}
		}
		if ((UnityEngine.Input.GetKeyUp(KeyCode.P) || (UnityEngine.Input.GetKeyUp(KeyCode.Escape) && !Screen.fullScreen)) && GameEngine.GAME_STATE != GameEngine.GAME_STATE_SUB_LEVEL_PAUSE && GameEngine.GAME_STATE != GameEngine.GAME_STATE_SWITCHING_SCENES && GameEngine.GAME_STATE != GameEngine.GAME_STATE_LOADING_TRENCH && GameEngine.GAME_STATE != GameEngine.GAME_STATE_PAUSED && GameEngine.GAME_STATE != GameEngine.GAME_STATE_GAME_OVER)
		{
			StartCoroutine_Auto(pauseGame());
		}
	}

	public void unPauseGame()
	{
		background = null;
		sliderBGGray = null;
		on_selected_img = null;
		on_deselected_img = null;
		off_selected_img = null;
		off_deselected_img = null;
		canPauseGame = false;
		gameEngine.setPause(value: false);
	}

	public IEnumerator pauseGame()
	{
		return new pauseGame_0024317(this).GetEnumerator();
	}

	public void updateTouches()
	{
		XWingFlightControls.rearView = false;
		checked
		{
			if (iPhoneInput != null)
			{
				if (iPhoneInput.touchCount == 0)
				{
					laserMgr.setCanFire(value: false);
					applyBrakes = false;
					checkKeyboardControls();
					return;
				}
				hasSetLaserFire = false;
				string lhs = "TOUCHES: ";
				int i = 0;
				TouchState[] touches = iPhoneInput.touches;
				for (int length = touches.Length; i < length; i++)
				{
					lhs += touches[i].touchID + " " + touches[i].phase + " ";
				}
				lhs += Time.time;
				int j = 0;
				TouchState[] touches2 = iPhoneInput.touches;
				for (int length2 = touches2.Length; j < length2; j++)
				{
					xpos = touches2[j].position.x;
					ypos = unchecked(320f - touches2[j].position.y);
					phase = (int)touches2[j].phase;
					if (xpos > 240f && ypos > 225f && phase == 4)
					{
						if (GameEngine.GAME_STATE != GameEngine.GAME_STATE_SUB_LEVEL_PAUSE && GameEngine.GAME_STATE != GameEngine.GAME_STATE_SWITCHING_SCENES && GameEngine.GAME_STATE != GameEngine.GAME_STATE_LOADING_TRENCH && GameEngine.GAME_STATE != GameEngine.GAME_STATE_PAUSED && GameEngine.GAME_STATE != GameEngine.GAME_STATE_GAME_OVER)
						{
							UnityEngine.Debug.Log("Pausing game because of a touch");
							StartCoroutine_Auto(pauseGame());
						}
						else if (GameEngine.GAME_STATE == GameEngine.GAME_STATE_PAUSED)
						{
							unPauseGame();
							UnityEngine.Debug.Log("setting canpausegame true");
						}
					}
					if ((GameEngine.GAME_STATE == GameEngine.GAME_STATE_SUB_LEVEL_PAUSE || GameEngine.GAME_STATE == GameEngine.GAME_STATE_IS_PLAYING) && canToggleCockpit && !xfc.inTransition && xfc.canFireWeapons && !xfc.isDead && canToggleCockpit && !(xpos > 200f) && ypos > 225f && phase == 4)
					{
						if (ShipModes.shipMode != ShipModes.SHIP_XWING_FALCON || !xfc.turretMode)
						{
							if (GameLevels.currentLevel == GameLevels.ESCAPE)
							{
								UnityEngine.Debug.Log("TURRET CLICKED");
								xfc.lastCannon = ((xfc.lastCannon == 0) ? 1 : 0);
								xfc.StartCoroutine_Auto(xfc.setCurrentTurret(xfc.lastCannon));
							}
							else
							{
								xfc.setCockPitView(!XWingFlightControls.getInstance().cockpitView);
							}
						}
						continue;
					}
					if (GameEngine.GAME_STATE == GameEngine.GAME_STATE_PAUSED || GameEngine.GAME_STATE != GameEngine.GAME_STATE_IS_PLAYING || !GameEngine.canTiesFly)
					{
						return;
					}
					if (!(xpos < 300f) && ypos < 225f)
					{
						if (phase != 4 && !xm.isDead)
						{
							laserMgr.setCanFire(value: true);
							hasSetLaserFire = true;
						}
						else if (phase == 4 || phase == 2 || xfc.inTransition)
						{
							laserMgr.setCanFire(value: false);
						}
						continue;
					}
					if ((xpos < 300f || ypos > 225f) && !hasSetLaserFire)
					{
						laserMgr.setCanFire(value: false);
					}
					goto IL_0471;
					IL_0471:
					if (GameLevels.currentLevel == GameLevels.EXHAUST_PORT)
					{
						return;
					}
					if (xpos < 180f && ypos < 225f)
					{
						if (phase != 4 && !xm.isDead)
						{
							xm.switchBrakes(value: true);
							applyBrakes = true;
						}
						else if (phase == 4)
						{
							applyBrakes = false;
							xm.switchBrakes(value: false);
						}
					}
					continue;
					IL_0431:
					goto IL_0471;
				}
				hadPhone = true;
			}
			else
			{
				if (hadPhone)
				{
					laserMgr.setCanFire(value: false);
				}
				hadPhone = false;
			}
			checkKeyboardControls();
		}
	}

	public void OnDeviceConnected(object device)
	{
		iPhoneInput = (UnityServer.Devices.iPhone)RuntimeServices.Coerce(device, typeof(UnityServer.Devices.iPhone));
	}

	public void OnDeviceDisconnected(object device)
	{
		iPhoneInput = null;
	}

	public void Main()
	{
	}
}
