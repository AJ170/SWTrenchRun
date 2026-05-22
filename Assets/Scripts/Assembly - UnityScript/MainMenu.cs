using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class MainMenu : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class checkLoad_0024224 : GenericGenerator<object>
	{
		internal MainMenu _0024self_1024;

		public checkLoad_0024224(MainMenu self_)
		{
			_0024self_1024 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1024);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class fadeIn_0024225 : GenericGenerator<WaitForSeconds>
	{
		internal MainMenu _0024self_1040;

		public fadeIn_0024225(MainMenu self_)
		{
			_0024self_1040 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1040);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class playOneSong_0024226 : GenericGenerator<object>
	{
		internal MainMenu _0024self_1038;

		public playOneSong_0024226(MainMenu self_)
		{
			_0024self_1038 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1038);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class preloadLevel_0024245 : GenericGenerator<WaitForSeconds>
	{
		internal int _0024level1026;

		public preloadLevel_0024245(int level)
		{
			_0024level1026 = level;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024level1026);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class loadAsyncLevel_0024246 : GenericGenerator<AsyncOperation>
	{
		internal object _0024level1030;

		public loadAsyncLevel_0024246(object level)
		{
			_0024level1030 = level;
		}

		public override IEnumerator<AsyncOperation> GetEnumerator()
		{
			return new _0024(_0024level1030);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class playUIButton_0024247 : GenericGenerator<WaitForSeconds>
	{
		internal MainMenu _0024self_1032;

		public playUIButton_0024247(MainMenu self_)
		{
			_0024self_1032 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1032);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class fadeOut_0024263 : GenericGenerator<WaitForSeconds>
	{
		internal MainMenu _0024self_1042;

		public fadeOut_0024263(MainMenu self_)
		{
			_0024self_1042 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1042);
		}
	}

	private static MainMenu instance;

	public static string PANEL_PLAY_NOW = "panelPlayNow";

	public static string PANEL_INSTRUCTIONS = "panelInstructions";

	public static string PANEL_SETTINGS = "panelSettings";

	public static string PANEL_IPHONE = "panelIphone";

	public static string PANEL_LEADERBOARD = "panelLeaderboard";

	public static string PANEL_CREDITS = "panelCredits";

	public static string CURRENT_PANEL = string.Empty;

	public static string PANEL_ON_START = string.Empty;

	public GUISkin instructionsSkin;

	public GUISkin iPhoneSkin;

	public GUISkin leaderboardSkin;

	public GUISkin playNowSkin;

	public GUISkin settingsSkin;

	public GUITexture logo;

	public Texture2D loadingTexture;

	public GUITexture instructionsUp;

	public GUITexture instructionsDown;

	public GUITexture playNowUp;

	public GUITexture playNowDown;

	public GUITexture leaderboardUp;

	public GUITexture leaderboardDown;

	public GUITexture iPhoneUp;

	public GUITexture iPhoneDown;

	public GUITexture settingsUp;

	public GUITexture settingsDown;

	public PlayNow playNowPanel;

	public Instructions instructionsPanel;

	public Settings settingsPanel;

	public Iphone iphonePanel;

	public Leaderboard leaderboardPanel;

	public Overlay overlay;

	public Background background;

	public GameDemoVideo gameDemoVideo;

	public Credits credits;

	private int sw;

	private int sh;

	private bool isMouseDown;

	private bool isMouseReleased;

	private bool doLoadNewPanel;

	private bool isTransitioning;

	private GameObject currentPanelGameObject;

	private float alpha;

	private int scene;

	private bool doFadeOut;

	private bool showLoading;

	private bool isLoadingLevel;

	private Rect creditsRect;

	private string musicPath;

	private SourceAudio currentMusic;

	public float maxVolume;

	public AudioSource uiClick;

	private bool isPlayingUIButton;

	public bool fadingMusic;

	public MainMenu()
	{
		sw = 810;
		sh = 540;
		isMouseDown = false;
		isMouseReleased = false;
		doLoadNewPanel = false;
		isTransitioning = false;
		doFadeOut = false;
		showLoading = false;
		isLoadingLevel = false;
		creditsRect = new Rect(234f, 445f, 335f, 95f);
		musicPath = "Music/";
		maxVolume = 0.5f;
		isPlayingUIButton = false;
		fadingMusic = false;
	}

	public static MainMenu getInstance()
	{
		if (!instance)
		{
			instance = (MainMenu)UnityEngine.Object.FindObjectOfType(typeof(MainMenu));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active MainMenu script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void Awake()
	{
	}

	public void Start()
	{
		StartCoroutine_Auto(checkLoad());
	}

	public IEnumerator checkLoad()
	{
		return new checkLoad_0024224(this).GetEnumerator();
	}

	public void StartMainMenu()
	{
		GameEngine.GAME_STATE = GameEngine.GAME_STATE_MAIN_MENU;
		DataManager.initialize();
		if (PANEL_ON_START.Length > 0)
		{
			loadNewPanel(PANEL_ON_START);
			PANEL_ON_START = string.Empty;
			if (PlayerPrefs.GetInt("music") == 1)
			{
				StartCoroutine_Auto(playOneSong());
			}
		}
		else
		{
			gameDemoVideo.StartCoroutine_Auto(gameDemoVideo.StartVideo());
		}
		settingsPanel.init();
	}

	private void loadNewPanel(string panel)
	{
		if (panel == CURRENT_PANEL || isTransitioning || !ScreenInfo.windowInFocus)
		{
			return;
		}
		if (panel == PANEL_IPHONE)
		{
			Application.ExternalCall("loadLink", "http://itunes.apple.com/us/app/star-wars-trench-run/id335685707?mt=8");
			return;
		}
		if (!gameDemoVideo.didCancel)
		{
			gameDemoVideo.didCancel = true;
			background.StartCoroutine_Auto(background.show());
		}
		if (!overlay.showing)
		{
			overlay.StartCoroutine_Auto(overlay.show());
		}
		if (CURRENT_PANEL.Length > 0)
		{
			hideCurrentPanel(CURRENT_PANEL);
			CURRENT_PANEL = panel;
			doLoadNewPanel = true;
		}
		else
		{
			CURRENT_PANEL = panel;
			showPanel(panel);
		}
		isTransitioning = true;
	}

	public void handleHideComplete()
	{
		if (CURRENT_PANEL.Length > 0 && doLoadNewPanel)
		{
			doLoadNewPanel = false;
			showPanel(CURRENT_PANEL);
		}
	}

	public void handleShowComplete()
	{
		isTransitioning = false;
	}

	private void showPanel(string panel)
	{
		if (panel == PANEL_PLAY_NOW)
		{
			playNowPanel.StartCoroutine_Auto(playNowPanel.show());
		}
		else if (panel == PANEL_INSTRUCTIONS)
		{
			instructionsPanel.StartCoroutine_Auto(instructionsPanel.show());
		}
		else if (panel == PANEL_SETTINGS)
		{
			settingsPanel.StartCoroutine_Auto(settingsPanel.show());
		}
		else if (panel == PANEL_IPHONE)
		{
			iphonePanel.StartCoroutine_Auto(iphonePanel.show());
		}
		else if (panel == PANEL_LEADERBOARD)
		{
			leaderboardPanel.StartCoroutine_Auto(leaderboardPanel.show());
		}
		else if (panel == PANEL_CREDITS)
		{
			credits.StartCoroutine_Auto(credits.show());
		}
	}

	private void hideCurrentPanel(string panel)
	{
		if (panel == PANEL_PLAY_NOW)
		{
			playNowPanel.StartCoroutine_Auto(playNowPanel.hide());
		}
		else if (panel == PANEL_INSTRUCTIONS)
		{
			instructionsPanel.StartCoroutine_Auto(instructionsPanel.hide());
		}
		else if (panel == PANEL_SETTINGS)
		{
			settingsPanel.StartCoroutine_Auto(settingsPanel.hide());
		}
		else if (panel == PANEL_IPHONE)
		{
			iphonePanel.StartCoroutine_Auto(iphonePanel.hide());
		}
		else if (panel == PANEL_LEADERBOARD)
		{
			leaderboardPanel.StartCoroutine_Auto(leaderboardPanel.hide());
		}
		else if (panel == PANEL_CREDITS)
		{
			credits.StartCoroutine_Auto(credits.hide());
		}
	}

	public void startGamePlay()
	{
		if (!doFadeOut && !showLoading)
		{
			CURRENT_PANEL = string.Empty;
			SettingsDelegate.difficulty = PlayerPrefs.GetInt("difficulty");
			SettingsDelegate.gameLevel = PlayerPrefs.GetInt("startingLevel");
			scene = LevelManager.getApplicationLevelForGameLevel();
			UnityEngine.Debug.Log("MAIN MENU: difficulty: " + SettingsDelegate.difficulty + ", startingLevel: " + SettingsDelegate.gameLevel + ", Scene to load: " + scene);
			doFadeOut = true;
			isLoadingLevel = false;
			background.StartCoroutine_Auto(background.hide());
			overlay.StartCoroutine_Auto(overlay.hide());
		}
	}

	private void loadNextScene()
	{
		if (!isLoadingLevel)
		{
			UnityEngine.Debug.Log("**************** loadNextScene: " + isLoadingLevel);
			isLoadingLevel = true;
			StartCoroutine_Auto(preloadLevel(scene));
		}
	}

	public IEnumerator preloadLevel(int level)
	{
		return new preloadLevel_0024245(level).GetEnumerator();
	}

	private IEnumerator loadAsyncLevel(object level)
	{
		return new loadAsyncLevel_0024246(level).GetEnumerator();
	}

	public void OnGUI()
	{
		if (!Application.CanStreamedLevelBeLoaded(ApplicationLevels.MAIN_MENU))
		{
			return;
		}
		GUI.depth = 1;
		float a = alpha;
		Color color = GUI.color;
		color.a = a;
		Color color3 = GUI.color = color;
		GUI.BeginGroup(new Rect((float)Screen.width * 0.5f - 405f, (float)Screen.height * 0.5f - 270f, 810f, 540f));
		if (showLoading)
		{
			GUI.DrawTexture(new Rect(0f, 0f, sw, sh), loadingTexture);
			alpha = Mathf.Lerp(alpha, 1f, Time.deltaTime * 8f);
			if (!(alpha < 0.99f))
			{
				alpha = 1f;
				loadNextScene();
			}
		}
		else
		{
			if (doFadeOut)
			{
				alpha = Mathf.Lerp(alpha, 0f, Time.deltaTime * 8f);
				if (!(alpha > 0.01f))
				{
					alpha = 0f;
					doFadeOut = false;
					showLoading = true;
				}
			}
			else if (alpha < 1f && !doFadeOut)
			{
				alpha = Mathf.Lerp(alpha, 1f, Time.deltaTime * 8f);
				if (!(alpha < 0.99f))
				{
					alpha = 1f;
				}
			}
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
				isPlayingUIButton = false;
				isMouseDown = false;
			}
			Vector3 mousePosition = UnityEngine.Input.mousePosition;
			float num = mousePosition.x - ((float)Screen.width * 0.5f - 405f);
			Vector3 mousePosition2 = UnityEngine.Input.mousePosition;
			float num2 = mousePosition2.y - ((float)Screen.height * 0.5f - 270f);
			checked
			{
				if (num < 282f && num > 0f && num2 > (float)(sh - 60) && num2 < (float)sh && isMouseDown)
				{
					instructionsDown.enabled = true;
					instructionsUp.enabled = false;
				}
				else if (num < 282f && num > 0f && num2 > (float)(sh - 60) && num2 < (float)sh && isMouseReleased)
				{
					isMouseReleased = false;
					loadNewPanel(PANEL_INSTRUCTIONS);
					StartCoroutine_Auto(playUIButton());
					instructionsDown.enabled = false;
					instructionsUp.enabled = true;
				}
				else
				{
					instructionsDown.enabled = false;
					instructionsUp.enabled = true;
				}
				if (num > 525f && num < (float)sw && num2 > (float)(sh - 60) && num2 < (float)sh && isMouseDown)
				{
					leaderboardDown.enabled = true;
					leaderboardUp.enabled = false;
				}
				else if (num > 525f && num < (float)sw && num2 > (float)(sh - 60) && num2 < (float)sh && isMouseReleased)
				{
					isMouseReleased = false;
					Leaderboard.currentView = Leaderboard.VIEW_LEADERBOARD_MISSION;
					loadNewPanel(PANEL_LEADERBOARD);
					StartCoroutine_Auto(playUIButton());
					leaderboardDown.enabled = false;
					leaderboardUp.enabled = true;
				}
				else
				{
					leaderboardDown.enabled = false;
					leaderboardUp.enabled = true;
				}
				if (num > 282f && num < 525f && num2 > (float)(sh - 94) && num2 < (float)sh && isMouseDown)
				{
					playNowDown.enabled = true;
					playNowUp.enabled = false;
				}
				else if (num > 282f && num < 525f && num2 > (float)(sh - 94) && num2 < (float)sh && isMouseReleased)
				{
					isMouseReleased = false;
					loadNewPanel(PANEL_PLAY_NOW);
					StartCoroutine_Auto(playUIButton());
					playNowDown.enabled = false;
					playNowUp.enabled = true;
				}
				else
				{
					playNowDown.enabled = false;
					playNowUp.enabled = true;
				}
				if (num < 282f && num > 0f && num2 < 60f && num2 > 0f && isMouseDown)
				{
					iPhoneDown.enabled = true;
					iPhoneUp.enabled = false;
				}
				else if (num < 282f && num > 0f && num2 < 60f && num2 > 0f && isMouseReleased)
				{
					isMouseReleased = false;
					loadNewPanel(PANEL_IPHONE);
					StartCoroutine_Auto(playUIButton());
					PlayerPrefs.SetInt("fullScreen", 0);
					Settings.getInstance().updateFullScreenSelection(0);
					iPhoneDown.enabled = false;
					iPhoneUp.enabled = true;
				}
				else
				{
					iPhoneDown.enabled = false;
					iPhoneUp.enabled = true;
				}
				if (num > 525f && num < (float)sw && num2 < 60f && num2 > 0f && isMouseDown)
				{
					settingsDown.enabled = true;
					settingsUp.enabled = false;
				}
				else if (num > 525f && num < (float)sw && num2 < 60f && num2 > 0f && isMouseReleased)
				{
					isMouseReleased = false;
					loadNewPanel(PANEL_SETTINGS);
					StartCoroutine_Auto(playUIButton());
					settingsDown.enabled = false;
					settingsUp.enabled = true;
				}
				else
				{
					settingsDown.enabled = false;
					settingsUp.enabled = true;
				}
			}
			num2 = (float)sh - num2;
			if (creditsRect.Contains(new Vector2(num, num2)) && isMouseReleased)
			{
				UnityEngine.Debug.Log("CREDITS CLICKED");
				isMouseReleased = false;
				loadNewPanel(PANEL_CREDITS);
				StartCoroutine_Auto(playUIButton());
			}
			isMouseReleased = false;
		}
		GUI.EndGroup();
		GUI.depth = 0;
	}

	public IEnumerator playUIButton()
	{
		return new playUIButton_0024247(this).GetEnumerator();
	}

	public IEnumerator playOneSong()
	{
		return new playOneSong_0024226(this).GetEnumerator();
	}

	public IEnumerator fadeIn()
	{
		return new fadeIn_0024225(this).GetEnumerator();
	}

	public IEnumerator fadeOut()
	{
		return new fadeOut_0024263(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
