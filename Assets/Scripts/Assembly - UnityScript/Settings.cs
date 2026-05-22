using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class Settings : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class loadImages_0024220 : GenericGenerator<object>
	{
		internal Settings _0024self_1060;

		public loadImages_0024220(Settings self_)
		{
			_0024self_1060 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1060);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class show_0024233 : GenericGenerator<WaitForSeconds>
	{
		internal Settings _0024self_1064;

		public show_0024233(Settings self_)
		{
			_0024self_1064 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1064);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class hide_0024239 : GenericGenerator<WaitForSeconds>
	{
		internal Settings _0024self_1062;

		public hide_0024239(Settings self_)
		{
			_0024self_1062 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1062);
		}
	}

	private static Settings instance;

	private Texture2D bg;

	private Texture2D on_selected_img;

	private Texture2D on_deselected_img;

	private Texture2D off_selected_img;

	private Texture2D off_deselected_img;

	private string on_selected_path;

	private string on_deselected_path;

	private string off_selected_path;

	private string off_deselected_path;

	public Rect tips_btn_set_rect;

	public Rect invert_btn_set_rect;

	public Rect music_btn_set_rect;

	public Rect sound_btn_set_rect;

	public Rect fullScreen_btn_set_rect;

	private Rect on_btn_rect;

	private Rect off_btn_rect;

	public bool showing;

	public int leftBuffer;

	public int topBuffer;

	private float alpha;

	private int sw;

	private int sh;

	private bool isMouseDown;

	private float mx;

	private float my;

	private Texture2D rectTest;

	private int fullScreenSelection;

	private int currentFullScreen;

	public Rect fullScreenOnRect;

	public Rect fullScreenOffRect;

	private int tipsSelection;

	private int currentTips;

	public Rect tipsOnRect;

	public Rect tipsOffRect;

	private int sfxSelection;

	private int currentSfx;

	public Rect sfxOnRect;

	public Rect sfxOffRect;

	private int musicSelection;

	private int currentMusic;

	public Rect musicOnRect;

	public Rect musicOffRect;

	private int invertSelection;

	private int currentInvert;

	public Rect invertOnRect;

	public Rect invertOffRect;

	private float level;

	private int ffSensitivity;

	private int tfSensitivity;

	private bool canDrawGUI;

	private bool isMouseReleased;

	public static float MIN_TRENCH_SENSITIVITY = 10f;

	public static float MAX_TRENCH_SENSITIVITY = 70f;

	public static float MIN_DOG_FIGHT_SENSITIVITY = 50f;

	public static float MAX_DOG_FIGHT_SENSITIVITY = 300f;

	public static float currentLevelValue;

	private float percent;

	private float trange;

	private float drange;

	public Settings()
	{
		on_selected_path = "bitmaps/GUI/settings_v2/on-btn-selected";
		on_deselected_path = "bitmaps/GUI/settings_v2/on-btn-deselected";
		off_selected_path = "bitmaps/GUI/settings_v2/off-btn-selected";
		off_deselected_path = "bitmaps/GUI/settings_v2/off-btn-deselected";
		tips_btn_set_rect = new Rect(0f, 0f, 125f, 29f);
		invert_btn_set_rect = new Rect(0f, 0f, 125f, 29f);
		music_btn_set_rect = new Rect(0f, 0f, 125f, 29f);
		sound_btn_set_rect = new Rect(0f, 0f, 125f, 29f);
		fullScreen_btn_set_rect = new Rect(0f, 0f, 125f, 29f);
		on_btn_rect = new Rect(0f, 0f, 63f, 29f);
		off_btn_rect = new Rect(63f, 0f, 62f, 29f);
		showing = false;
		alpha = 0f;
		sw = 810;
		sh = 540;
		isMouseDown = false;
		fullScreenOnRect = new Rect(220f, 201f, 61f, 26f);
		fullScreenOffRect = new Rect(283f, 201f, 61f, 26f);
		tipsOnRect = new Rect(220f, 201f, 61f, 26f);
		tipsOffRect = new Rect(283f, 201f, 61f, 26f);
		sfxOnRect = new Rect(453f, 201f, 61f, 26f);
		sfxOffRect = new Rect(516f, 201f, 61f, 26f);
		musicOnRect = new Rect(452f, 281f, 61f, 26f);
		musicOffRect = new Rect(515f, 281f, 61f, 26f);
		invertOnRect = new Rect(219f, 284f, 61f, 26f);
		invertOffRect = new Rect(282f, 284f, 61f, 26f);
		level = 50f;
		canDrawGUI = false;
		isMouseReleased = false;
	}

	public static Settings getInstance()
	{
		if (!instance)
		{
			instance = (Settings)UnityEngine.Object.FindObjectOfType(typeof(Settings));
			if (!instance)
			{
				UnityEngine.Debug.LogWarning("There needs to be one active Settings script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void updateFullScreenSelection(int value)
	{
		fullScreenSelection = value;
		currentFullScreen = fullScreenSelection;
	}

	public void init()
	{
		if (PlayerPrefs.GetInt("playedPreviously") == 0)
		{
			PlayerPrefs.SetInt("controlTips", 1);
			PlayerPrefs.SetInt("fullScreen", 0);
			PlayerPrefs.SetInt("music", 1);
			PlayerPrefs.SetInt("soundEffects", 1);
			PlayerPrefs.SetFloat("sensitivityLevel", 50f);
			PlayerPrefs.SetInt("playedPreviously", 1);
			percent = level / 100f;
			trange = MAX_TRENCH_SENSITIVITY - MIN_TRENCH_SENSITIVITY;
			checked
			{
				tfSensitivity = (int)unchecked(MIN_TRENCH_SENSITIVITY + trange * percent);
				drange = unchecked(MAX_DOG_FIGHT_SENSITIVITY - MIN_DOG_FIGHT_SENSITIVITY);
				ffSensitivity = (int)unchecked(MIN_DOG_FIGHT_SENSITIVITY + drange * percent);
				PlayerPrefs.SetFloat("trenchSensitivity", tfSensitivity);
				PlayerPrefs.SetFloat("freeFlightSensitivity", ffSensitivity);
			}
		}
		tipsSelection = PlayerPrefs.GetInt("controlTips");
		currentTips = tipsSelection;
		sfxSelection = PlayerPrefs.GetInt("soundEffects");
		currentSfx = sfxSelection;
		SoundEngine.setMute((sfxSelection == 0) ? true : false);
		musicSelection = PlayerPrefs.GetInt("music");
		currentMusic = musicSelection;
		SoundEngine.setMusicMute((musicSelection == 0) ? true : false);
		invertSelection = PlayerPrefs.GetInt("invert_pitch");
		currentInvert = invertSelection;
		SettingsDelegate.invert_pitch = ((PlayerPrefs.GetInt("invert_pitch") != 0) ? true : false);
		fullScreenSelection = PlayerPrefs.GetInt("fullScreen");
		currentFullScreen = fullScreenSelection;
		if (fullScreenSelection == 1)
		{
			ScreenInfo.getInstance().StartCoroutine_Auto(ScreenInfo.getInstance().setFullScreen(value: true));
		}
		level = PlayerPrefs.GetFloat("sensitivityLevel");
		if (!(level > 0f))
		{
			int num = 50;
			percent = level / 100f;
			trange = MAX_TRENCH_SENSITIVITY - MIN_TRENCH_SENSITIVITY;
			checked
			{
				tfSensitivity = (int)unchecked(MIN_TRENCH_SENSITIVITY + trange * percent);
				drange = unchecked(MAX_DOG_FIGHT_SENSITIVITY - MIN_DOG_FIGHT_SENSITIVITY);
				ffSensitivity = (int)unchecked(MIN_DOG_FIGHT_SENSITIVITY + drange * percent);
				PlayerPrefs.SetFloat("trenchSensitivity", tfSensitivity);
				PlayerPrefs.SetFloat("freeFlightSensitivity", ffSensitivity);
			}
		}
		currentLevelValue = level;
		UnityEngine.Debug.Log("================ SENSITIVITY: " + level);
		checked
		{
			tfSensitivity = (int)PlayerPrefs.GetFloat("trenchSensitivity");
			ffSensitivity = (int)PlayerPrefs.GetFloat("freeFlightSensitivity");
			int num2 = tfSensitivity;
			int num3 = ffSensitivity;
			StartCoroutine_Auto(loadImages());
		}
	}

	private IEnumerator loadImages()
	{
		return new loadImages_0024220(this).GetEnumerator();
	}

	public void OnGUI()
	{
		if (!canDrawGUI)
		{
			return;
		}
		GUI.depth = 2;
		float a = alpha;
		Color color = GUI.color;
		color.a = a;
		Color color3 = GUI.color = color;
		if (alpha == 0f)
		{
			return;
		}
		GUI.BeginGroup(new Rect((float)Screen.width * 0.5f - 405f, (float)Screen.height * 0.5f - 270f, 810f, 540f));
		GUI.DrawTexture(new Rect(0f, 0f, sw, sh), bg);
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
			bool flag = false;
			isMouseDown = false;
		}
		if (!DialogManager.isShowingModalAlert)
		{
			Vector3 mousePosition = UnityEngine.Input.mousePosition;
			mx = mousePosition.x - ((float)Screen.width * 0.5f - 405f);
			float num = sh;
			Vector3 mousePosition2 = UnityEngine.Input.mousePosition;
			my = num - (mousePosition2.y - ((float)Screen.height * 0.5f - 270f));
		}
		else
		{
			mx = -10000f;
			my = -10000f;
		}
		drawFullScreen();
		drawTips();
		drawSFX();
		drawMusic();
		drawInvert();
		drawSlider();
		GUI.EndGroup();
		isMouseReleased = false;
	}

	private void drawSlider()
	{
		checked
		{
			GUI.Label(new Rect(440 + leftBuffer, 303 + topBuffer, 10f, 26f), "1");
			GUI.Label(new Rect(455 + 247 + leftBuffer, 303 + topBuffer, 40f, 26f), "100");
			level = Mathf.Floor(GUI.HorizontalSlider(new Rect(455 + leftBuffer, 308 + topBuffer, 237f, 26f), level, 1f, 100f));
			GUI.Label(new Rect(unchecked(455f + (455f * 0.5f - 237f * 0.5f) + (float)leftBuffer), 328 + topBuffer, 40f, 26f), level.ToString());
		}
		percent = level / 100f;
		trange = MAX_TRENCH_SENSITIVITY - MIN_TRENCH_SENSITIVITY;
		checked
		{
			tfSensitivity = (int)unchecked(MIN_TRENCH_SENSITIVITY + trange * percent);
			drange = unchecked(MAX_DOG_FIGHT_SENSITIVITY - MIN_DOG_FIGHT_SENSITIVITY);
			ffSensitivity = (int)unchecked(MIN_DOG_FIGHT_SENSITIVITY + drange * percent);
			if (currentLevelValue != level)
			{
				PlayerPrefs.SetFloat("trenchSensitivity", tfSensitivity);
				PlayerPrefs.SetFloat("freeFlightSensitivity", ffSensitivity);
				UnityEngine.Debug.Log("Setting Level: " + level + ", percent: " + percent);
				PlayerPrefs.SetFloat("sensitivityLevel", level);
			}
			currentLevelValue = level;
		}
	}

	private void drawInvert()
	{
		if (invertOnRect.Contains(new Vector2(mx, my)) && isMouseReleased)
		{
			invertSelection = 1;
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			isMouseReleased = false;
		}
		else if (invertOffRect.Contains(new Vector2(mx, my)) && isMouseReleased)
		{
			invertSelection = 0;
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			isMouseReleased = false;
		}
		GUI.BeginGroup(invert_btn_set_rect);
		switch (invertSelection)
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
		if (currentInvert != invertSelection)
		{
			PlayerPrefs.SetInt("invert_pitch", invertSelection);
			SettingsDelegate.invert_pitch = ((invertSelection != 0) ? true : false);
		}
		currentInvert = invertSelection;
	}

	private void drawMusic()
	{
		if (musicOnRect.Contains(new Vector2(mx, my)) && isMouseReleased)
		{
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			musicSelection = 1;
			isMouseReleased = false;
		}
		else if (musicOffRect.Contains(new Vector2(mx, my)) && isMouseReleased)
		{
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			musicSelection = 0;
			isMouseReleased = false;
		}
		GUI.BeginGroup(music_btn_set_rect);
		switch (musicSelection)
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
		if (currentMusic != musicSelection)
		{
			PlayerPrefs.SetInt("music", musicSelection);
			SoundEngine.setMusicMute((musicSelection == 0) ? true : false);
			if (musicSelection == 0)
			{
				MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().fadeOut());
			}
			else if (musicSelection == 1)
			{
				MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playOneSong());
			}
		}
		currentMusic = musicSelection;
	}

	private void drawSFX()
	{
		if (sfxOnRect.Contains(new Vector2(mx, my)) && isMouseReleased)
		{
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			sfxSelection = 1;
			isMouseReleased = false;
		}
		else if (sfxOffRect.Contains(new Vector2(mx, my)) && isMouseReleased)
		{
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			sfxSelection = 0;
			isMouseReleased = false;
		}
		GUI.BeginGroup(sound_btn_set_rect);
		switch (sfxSelection)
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
		if (currentSfx != sfxSelection)
		{
			PlayerPrefs.SetInt("soundEffects", sfxSelection);
			SoundEngine.setMute((sfxSelection == 0) ? true : false);
		}
		currentSfx = sfxSelection;
	}

	private void drawTips()
	{
		if (tipsOnRect.Contains(new Vector2(mx, my)) && isMouseReleased)
		{
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			tipsSelection = 1;
			isMouseReleased = false;
		}
		else if (tipsOffRect.Contains(new Vector2(mx, my)) && isMouseReleased)
		{
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			tipsSelection = 0;
			isMouseReleased = false;
		}
		GUI.BeginGroup(tips_btn_set_rect);
		switch (tipsSelection)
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
		if (currentTips != tipsSelection)
		{
			PlayerPrefs.SetInt("controlTips", tipsSelection);
		}
		currentTips = tipsSelection;
	}

	private void drawFullScreen()
	{
		if (!Screen.fullScreen && fullScreenSelection == 1 && !ScreenInfo.isWaitingAfterFullScreenSet)
		{
			fullScreenSelection = 0;
		}
		if (fullScreenOnRect.Contains(new Vector2(mx, my)) && isMouseReleased)
		{
			if (ScreenInfo.isIE8Win7)
			{
				DialogManager.getInstance().StartCoroutine_Auto(DialogManager.getInstance().showDialog(DialogManager.ALERT_IE8, isModal: true));
			}
			else
			{
				MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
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
				MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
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
			ScreenInfo.getInstance().StartCoroutine_Auto(ScreenInfo.getInstance().setFullScreen((fullScreenSelection != 0) ? true : false));
		}
		currentFullScreen = fullScreenSelection;
	}

	private void finalizeHide()
	{
		alpha = 0f;
		MainMenu.getInstance().handleHideComplete();
	}

	private void finalizeShow()
	{
		alpha = 1f;
		MainMenu.getInstance().handleShowComplete();
	}

	public IEnumerator hide()
	{
		return new hide_0024239(this).GetEnumerator();
	}

	public IEnumerator show()
	{
		return new show_0024233(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
