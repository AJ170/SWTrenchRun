using System;
using UnityEngine;

[Serializable]
public class SceneManager : MonoBehaviour
{
	private static SceneManager instance;

	public static int preloaded = 18;

	public static int preloaderTotalLength = 142;

	public static int FIRST_CHUNK = 75;

	public static int SECOND_CHUNK = 80;

	public static int THIRD_CHUNK = 95;

	public static int FOURTH_CHUNK = 110;

	public static int FIFTH_CHUNK = 130;

	public static int FINAL_CHUNK = preloaderTotalLength;

	public Texture2D trenchRunTexture;

	public Texture2D dogFightTexture;

	public Texture2D preloaderTexture;

	public Texture2D preloaderBarTexture;

	public Texture2D blackBG;

	public Texture2D currentLoadingScreen;

	private bool doShowLoader;

	private float alpha;

	private bool doFadeIn;

	private bool doFadeOut;

	private bool isLevelLoaded;

	private int levelToLoad;

	private float pLoaded;

	public SceneManager()
	{
		doShowLoader = false;
		alpha = 1f;
		doFadeIn = false;
		doFadeOut = false;
		isLevelLoaded = true;
	}

	public static SceneManager getInstance()
	{
		if (!instance)
		{
			instance = (SceneManager)UnityEngine.Object.FindObjectOfType(typeof(SceneManager));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active SceneManager script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public static void updateWithChunk(int amt)
	{
		preloaded = amt;
	}

	public void init()
	{
		blackBG = (Resources.Load("bitmaps/GUI/blackBG") as Texture2D);
		alpha = 1f;
		currentLoadingScreen = preloaderTexture;
		levelToLoad = LevelManager.getApplicationLevelForGameLevel();
		checkLoad();
		doShowLoader = true;
	}

	private void checkLoad()
	{
		isLevelLoaded = Application.CanStreamedLevelBeLoaded(levelToLoad);
	}

	public void switchScenes()
	{
		XwingCockpit.getInstance().showCockpit(value: false);
		currentLoadingScreen = preloaderTexture;
		show();
	}

	private void doTransition()
	{
		GameEngine.GAME_STATE = GameEngine.GAME_STATE_SWITCHING_SCENES;
		GameLevels.currentLevel = SettingsDelegate.gameLevel;
		UnityEngine.SceneManagement.SceneManager.LoadScene(LevelManager.getApplicationLevelForGameLevel());
	}

	public void show()
	{
		doFadeIn = true;
		doFadeOut = false;
		alpha = 0f;
		doShowLoader = true;
	}

	public void hide()
	{
		doFadeIn = false;
		doFadeOut = true;
	}

	public void updateAlpha()
	{
	}

	public void OnGUI()
	{
		if (!doShowLoader)
		{
			return;
		}
		float a = alpha;
		Color color = GUI.color;
		color.a = a;
		Color color3 = GUI.color = color;
		checkLoad();
		if (!isLevelLoaded)
		{
			pLoaded = Mathf.FloorToInt(Application.GetStreamProgressForLevel(ApplicationLevels.getLevelName(levelToLoad)) * 100f);
			pLoaded *= 0.5f;
			preloaded = checked((int)pLoaded);
		}
		GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), blackBG);
		GUI.BeginGroup(new Rect((float)Screen.width * 0.5f - 405f, (float)Screen.height * 0.5f - 270f, 810f, 540f));
		GUI.DrawTexture(new Rect(0f, 0f, 810f, 540f), currentLoadingScreen);
		GUI.DrawTexture(new Rect(334f, 380f, preloaded, 4f), preloaderBarTexture);
		GUI.EndGroup();
		if (doFadeOut)
		{
			alpha -= 0.025f;
			if (!(alpha > 0.02f))
			{
				alpha = 0f;
				float a2 = alpha;
				Color color4 = GUI.color;
				color4.a = a2;
				Color color6 = GUI.color = color4;
				doShowLoader = false;
				preloaded = 18;
			}
		}
		else if (doFadeIn)
		{
			alpha += 0.025f;
			if (!(alpha < 0.99f))
			{
				alpha = 1f;
				float a3 = alpha;
				Color color7 = GUI.color;
				color7.a = a3;
				Color color9 = GUI.color = color7;
				doShowLoader = false;
				doTransition();
			}
		}
	}

	public void Main()
	{
	}
}
