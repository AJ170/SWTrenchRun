using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class GameOverScreens : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class checkLoad_0024404 : GenericGenerator<object>
	{
		internal GameOverScreens _0024self_984;

		public checkLoad_0024404(GameOverScreens self_)
		{
			_0024self_984 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_984);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class show_0024405 : GenericGenerator<WaitForSeconds>
	{
		internal GameOverScreens _0024self_988;

		public show_0024405(GameOverScreens self_)
		{
			_0024self_988 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_988);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class hide_0024406 : GenericGenerator<WaitForSeconds>
	{
		internal GameOverScreens _0024self_986;

		public hide_0024406(GameOverScreens self_)
		{
			_0024self_986 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_986);
		}
	}

	private static LeaderboardManager instance;

	public static string VIEW_ARCADE_SCORE = "viewArcadeScore";

	public static string VIEW_MISSION_SCORE = "viewMissionSuccessScore";

	public static string VIEW_FAILURE = "viewMissionFailure";

	public static string currentView;

	public static float score;

	public static int level;

	public Texture2D arcadeScoreBG;

	public Texture2D successBG;

	public Texture2D failureBG;

	public Texture2D loadingBG;

	private Texture2D currentBG;

	public bool showing;

	public GUISkin fontRow;

	private float alpha;

	private int sw;

	private int sh;

	private UnityScript.Lang.Array rows;

	private bool isMouseDown;

	private float mx;

	private float my;

	private Rect replayRect;

	private Rect mainMenuRect;

	private Rect submitArcadeRect;

	private Rect submitMissionRect;

	private bool doReplay;

	public GameOverScreens()
	{
		showing = false;
		alpha = 0f;
		sw = 810;
		sh = 540;
		rows = new UnityScript.Lang.Array();
		isMouseDown = false;
		replayRect = new Rect(0f, 485f, 258f, 54f);
		mainMenuRect = new Rect(552f, 485f, 258f, 54f);
		submitArcadeRect = new Rect(342f, 300f, 204f, 54f);
		submitMissionRect = new Rect(336f, 158f, 123f, 24f);
		doReplay = false;
	}

	public static LeaderboardManager getInstance()
	{
		if (!instance)
		{
			instance = (LeaderboardManager)UnityEngine.Object.FindObjectOfType(typeof(LeaderboardManager));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active LeaderboardManager script on a GameObject in your scene.");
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
		return new checkLoad_0024404(this).GetEnumerator();
	}

	public void StartGameOverScreen()
	{
		string a = currentView;
		if (a == VIEW_ARCADE_SCORE)
		{
			currentBG = arcadeScoreBG;
		}
		else if (a == VIEW_MISSION_SCORE)
		{
			currentBG = successBG;
		}
		else if (a == VIEW_FAILURE)
		{
			currentBG = failureBG;
		}
		else
		{
			currentBG = successBG;
		}
		StartCoroutine_Auto(show());
	}

	public void OnGUI()
	{
		GUI.depth = 1;
		float a = alpha;
		Color color = GUI.color;
		color.a = a;
		Color color3 = GUI.color = color;
		GUI.skin = fontRow;
		if (alpha == 0f)
		{
			return;
		}
		if (Input.GetMouseButtonDown(0))
		{
			isMouseDown = true;
		}
		else if (Input.GetMouseButtonUp(0))
		{
			isMouseDown = false;
		}
		Vector3 mousePosition = UnityEngine.Input.mousePosition;
		mx = mousePosition.x - ((float)Screen.width * 0.5f - 405f);
		float num = sh;
		Vector3 mousePosition2 = UnityEngine.Input.mousePosition;
		my = num - (mousePosition2.y - ((float)Screen.height * 0.5f - 270f));
		GUI.BeginGroup(new Rect((float)Screen.width * 0.5f - 405f, (float)Screen.height * 0.5f - 270f, 810f, 540f));
		GUI.DrawTexture(new Rect(0f, 0f, sw, sh), currentBG);
		if (isMouseDown && mainMenuRect.Contains(new Vector2(mx, my)) && !doReplay)
		{
			StartCoroutine_Auto(hide());
		}
		if (isMouseDown && replayRect.Contains(new Vector2(mx, my)) && !doReplay)
		{
			if (currentView == VIEW_FAILURE || currentView == VIEW_MISSION_SCORE)
			{
				MainMenu.PANEL_ON_START = MainMenu.PANEL_LEADERBOARD;
			}
			else
			{
				doReplay = true;
				SettingsDelegate.difficulty = PlayerPrefs.GetInt("difficulty");
				SettingsDelegate.gameLevel = PlayerPrefs.GetInt("startingLevel");
			}
			StartCoroutine_Auto(hide());
		}
		string a2 = currentView;
		if (a2 == VIEW_ARCADE_SCORE)
		{
			GUI.Label(new Rect(405f, 244f, 60f, 28f), level.ToString());
			GUI.Label(new Rect(405f, 214f, 180f, 28f), score.ToString("n0"));
			if (isMouseDown && submitArcadeRect.Contains(new Vector2(mx, my)))
			{
				MainMenu.PANEL_ON_START = MainMenu.PANEL_LEADERBOARD;
				StartCoroutine_Auto(hide());
			}
		}
		else if (a2 == VIEW_MISSION_SCORE)
		{
			GUI.Label(new Rect(405f, 118f, 180f, 28f), score.ToString("n0"));
			if (isMouseDown && submitMissionRect.Contains(new Vector2(mx, my)))
			{
				Leaderboard.currentView = Leaderboard.VIEW_ENTER_NAME;
				MainMenu.PANEL_ON_START = MainMenu.PANEL_LEADERBOARD;
				StartCoroutine_Auto(hide());
			}
		}
		else if (!(a2 == VIEW_FAILURE))
		{
		}
		GUI.EndGroup();
	}

	private void finalizeHide()
	{
		alpha = 0f;
		if (doReplay)
		{
			int applicationLevelForGameLevel = LevelManager.getApplicationLevelForGameLevel();
			UnityEngine.SceneManagement.SceneManager.LoadScene(applicationLevelForGameLevel);
		}
		else
		{
			UnityEngine.SceneManagement.SceneManager.LoadScene(ApplicationLevels.MAIN_MENU);
		}
	}

	private void finalizeShow()
	{
		alpha = 1f;
	}

	public IEnumerator hide()
	{
		return new hide_0024406(this).GetEnumerator();
	}

	public IEnumerator show()
	{
		return new show_0024405(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
