using System;
using UnityEngine;

[Serializable]
public class XcodeLoader : MonoBehaviour
{
	public Texture2D trenchRunTexture;

	public Texture2D dogFightTexture;

	public Texture2D preloaderTexture;

	public int scene;

	private bool showLoading;

	private bool showTrenchRun;

	private float alpha;

	public XcodeLoader()
	{
		scene = 0;
		showLoading = false;
		showTrenchRun = true;
		alpha = 0f;
	}

	public void Awake()
	{
		bool flag = false;
	}

	public void Start()
	{
		UnityEngine.Debug.Log("============XCODE LOADER START(): " + Time.fixedDeltaTime);
		if (Application.isEditor || SettingsDelegate.demoMode)
		{
			UnityEngine.Debug.Log("DEMO MODE: loading scene 3");
			UnityEngine.SceneManagement.SceneManager.LoadScene(3);
		}
		else
		{
			InvokeRepeating("monitorIsUIActive", 0f, 0.25f);
		}
	}

	private void monitorIsUIActive()
	{
		if (PlayerPrefs.GetInt("isUIActive") == 0)
		{
			CancelInvoke();
			UnityEngine.Debug.Log("============\t\tXCODE LOADER monitorIsUIActive(): isUIActive should be false = " + PlayerPrefs.GetInt("isUIActive"));
			startGamePlay();
		}
	}

	private void startGamePlay()
	{
		SettingsDelegate.difficulty = PlayerPrefs.GetInt("difficulty");
		SettingsDelegate.gameLevel = PlayerPrefs.GetInt("startingLevel");
		scene = LevelManager.getApplicationLevelForGameLevel();
		if (SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT || SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			showTrenchRun = false;
		}
		UnityEngine.Debug.Log("XCODE LOADER: difficulty: " + SettingsDelegate.difficulty + ", startingLevel: " + SettingsDelegate.gameLevel + ", Scene to load: " + scene);
		showLoading = true;
	}

	private void loadNextScene()
	{
		UnityEngine.SceneManagement.SceneManager.LoadScene(scene);
	}

	public void OnGUI()
	{
		if (showLoading)
		{
			alpha = Mathf.Lerp(alpha, 1f, Time.deltaTime * 8f);
			float a = alpha;
			Color color = GUI.color;
			color.a = a;
			Color color3 = GUI.color = color;
			GUI.DrawTexture(new Rect(0f, 0f, 480f, 320f), preloaderTexture);
			if (!(alpha < 0.99f))
			{
				alpha = 1f;
				showLoading = false;
				loadNextScene();
			}
		}
		else
		{
			int num = 0;
			Color color4 = GUI.color;
			color4.a = num;
			Color color6 = GUI.color = color4;
		}
	}

	public void Main()
	{
	}
}
