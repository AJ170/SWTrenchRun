using Boo.Lang;
using Boo.Lang.Runtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class ScreenInfo : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class setFullScreen_0024218 : GenericGenerator<WaitForSeconds>
	{
		internal bool _0024value1152;

		internal ScreenInfo _0024self_1153;

		public setFullScreen_0024218(bool value, ScreenInfo self_)
		{
			_0024value1152 = value;
			_0024self_1153 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024value1152, _0024self_1153);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class checkLoad_0024321 : GenericGenerator<object>
	{
		internal ScreenInfo _0024self_1155;

		public checkLoad_0024321(ScreenInfo self_)
		{
			_0024self_1155 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1155);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class monitorScreenCheck_0024322 : GenericGenerator<WaitForSeconds>
	{
		internal ScreenInfo _0024self_1157;

		public monitorScreenCheck_0024322(ScreenInfo self_)
		{
			_0024self_1157 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1157);
		}
	}

	private static ScreenInfo instance;

	public static float width;

	public static float height;

	public static float screenPosX = 0f;

	public static float screenPosY = 0f;

	public static float swHalf;

	public static float shHalf;

	public static float xMax = 20f;

	public static float yMax = 20f;

	private static float freeFlightXMax = 20f;

	private static float freeFlightYMax = 20f;

	private static float trenchFlightXMax = 18f;

	private static float trenchFlightYMax = 30f;

	public static bool canLockMouse = false;

	public static bool windowInFocus = true;

	public static bool isIE8Win7 = false;

	public static bool isWaitingAfterFullScreenSet = false;

	public bool fullscreen;

	public GUICameras guiCamera;

	public float tempMaxX;

	public float tempMaxY;

	private XWingFlightControls xfc;

	public bool wasLocked;

	private bool isMouseDown;

	private float mouseX;

	private float mouseY;

	public float backToZeroSensitivity;

	public float topBottomRange;

	public float lastY;

	public float lastWidth;

	private bool canCheckScreen;

	public ScreenInfo()
	{
		fullscreen = false;
		tempMaxX = 50f;
		tempMaxY = 25f;
		wasLocked = false;
		isMouseDown = false;
		backToZeroSensitivity = 0.0075f;
		topBottomRange = 0.9f;
		lastY = 0f;
		lastWidth = 810f;
		canCheckScreen = true;
	}

	public static ScreenInfo getInstance()
	{
		if (!instance)
		{
			instance = (ScreenInfo)UnityEngine.Object.FindObjectOfType(typeof(ScreenInfo));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active ScreenInfo script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public static void updateScreenMax()
	{
		if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE || GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			if (!Screen.fullScreen)
			{
				xMax = freeFlightXMax;
			}
			else
			{
				xMax = (float)(Screen.width / 810) * freeFlightXMax;
				xMax = Mathf.Max(xMax, freeFlightXMax);
			}
			if (!Screen.fullScreen)
			{
				yMax = freeFlightYMax;
				return;
			}
			yMax = (float)(Screen.height / 540) * freeFlightYMax;
			yMax = Mathf.Max(yMax, freeFlightYMax);
		}
		else
		{
			if (!Screen.fullScreen)
			{
				xMax = trenchFlightXMax;
			}
			else
			{
				xMax = (float)(Screen.width / 810) * trenchFlightXMax;
				xMax = Mathf.Max(xMax, trenchFlightXMax);
			}
			if (!Screen.fullScreen)
			{
				yMax = trenchFlightYMax;
				return;
			}
			yMax = (float)(Screen.height / 540) * trenchFlightYMax;
			yMax = Mathf.Max(yMax, trenchFlightYMax);
		}
	}

	public IEnumerator setFullScreen(bool value)
	{
		return new setFullScreen_0024218(value, this).GetEnumerator();
	}

	public void toggleFullScreen()
	{
		if (isIE8Win7)
		{
			return;
		}
		if (Screen.fullScreen)
		{
			PlayerPrefs.SetInt("fullScreen", 0);
			if (SettingsManager.getInstance() != null)
			{
				SettingsManager.getInstance().goFullScreen = false;
			}
			StartCoroutine_Auto(setFullScreen(value: false));
		}
		else
		{
			PlayerPrefs.SetInt("fullScreen", 1);
			if (SettingsManager.getInstance() != null)
			{
				SettingsManager.getInstance().goFullScreen = true;
			}
			StartCoroutine_Auto(setFullScreen(value: true));
		}
	}

	private Resolution getNextHighestResolution()
	{
		UnityScript.Lang.Array array = Screen.resolutions;
		Resolution resolution = default(Resolution);
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(array);
		while (enumerator.MoveNext())
		{
			Resolution resolution2 = (Resolution)enumerator.Current;
			float num = resolution2.width;
			UnityRuntimeServices.Update(enumerator, resolution2);
			float num2 = resolution2.height;
			UnityRuntimeServices.Update(enumerator, resolution2);
			float num3 = num / num2;
			if (resolution2.width >= 1024 && resolution2.height >= 768 && num3 == 1.6f)
			{
				return resolution2;
			}
		}
		return (Resolution)array.Pop();
	}

	public void setWindowBlur(int value)
	{
		if (isWaitingAfterFullScreenSet)
		{
			return;
		}
		windowInFocus = ((value != 0) ? true : false);
		UnityEngine.Debug.Log("SET WINDOW BLUR: " + value + ", fullscreen? " + Screen.fullScreen);
		if (value == 0)
		{
			UnityEngine.Debug.Log("Should shut down fullscreen and set it to zero");
			PlayerPrefs.SetInt("fullScreen", 0);
			if (Settings.getInstance() != null)
			{
				Settings.getInstance().updateFullScreenSelection(0);
			}
			if (UIManager.getInstance() != null)
			{
				UIManager.getInstance().updateFullScreenSelection(0);
			}
			StartCoroutine_Auto(setFullScreen(value: false));
		}
	}

	public void setISIE8Win7(int value)
	{
		UnityEngine.Debug.Log("SET IS IE8 WIN 7 CALLED: " + value);
		isIE8Win7 = (RuntimeServices.EqualityOperator(typeof(int), 1) ? true : false);
	}

	public void Start()
	{
		instance = this;
		xfc = XWingFlightControls.getInstance();
		StartCoroutine_Auto(checkLoad());
	}

	public IEnumerator checkLoad()
	{
		return new checkLoad_0024321(this).GetEnumerator();
	}

	public void init()
	{
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex != ApplicationLevels.MAIN_MENU && UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex != ApplicationLevels.GAME_OVER)
		{
			Screen.lockCursor = true;
			updateScreenInfo();
		}
	}

	public void DidLockCursor()
	{
	}

	public void DidUnlockCursor()
	{
		Screen.fullScreen = false;
	}

	public void OnMouseDown()
	{
		if (GameEngine.GAME_STATE == GameEngine.GAME_STATE_IS_PLAYING)
		{
			Screen.lockCursor = true;
		}
	}

	public void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			isMouseDown = true;
		}
		else if (Input.GetMouseButtonUp(0))
		{
			isMouseDown = false;
		}
		if (isMouseDown)
		{
			windowInFocus = true;
		}
		if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == ApplicationLevels.MAIN_MENU || UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex == ApplicationLevels.GAME_OVER)
		{
			UnityEngine.Cursor.visible = true;
			return;
		}
		updateScreenInfo();
		mouseX = UnityEngine.Input.GetAxis("Mouse X");
		mouseY = UnityEngine.Input.GetAxis("Mouse Y");
		screenPosX += mouseX;
		screenPosX = Mathf.Clamp(screenPosX, xMax * -1f, xMax);
		if ((bool)xfc && !xfc.freeFlight && !xfc.turretMode)
		{
			Vector3 position = xfc.targetTransform.position;
			if (position.y < xfc.maxXAxis * topBottomRange || mouseY < 0f || !(lastY >= 0f))
			{
				Vector3 position2 = xfc.targetTransform.position;
				if (position2.y > 9.5f * -1f * topBottomRange || mouseY > 0f || lastY > 0f)
				{
					goto IL_01b5;
				}
			}
			screenPosY = Mathf.Lerp(screenPosY, 0f, Time.time * backToZeroSensitivity);
		}
		goto IL_01b5;
		IL_01b5:
		screenPosY += mouseY;
		screenPosY = Mathf.Clamp(screenPosY, yMax * -1f, yMax);
		lastY = mouseY;
		if (!(GameEngine.GAME_STATE != GameEngine.GAME_STATE_IS_PLAYING))
		{
			if (!Screen.lockCursor && wasLocked)
			{
				wasLocked = false;
				DidUnlockCursor();
			}
			else if (Screen.lockCursor && !wasLocked)
			{
				wasLocked = true;
				screenPosX = 0f;
				screenPosY = 0f;
				DidLockCursor();
			}
			if (isMouseDown)
			{
				Screen.lockCursor = true;
				DidLockCursor();
			}
		}
	}

	private IEnumerator monitorScreenCheck()
	{
		return new monitorScreenCheck_0024322(this).GetEnumerator();
	}

	public void updateScreenInfo()
	{
		width = Screen.width;
		height = Screen.height;
		if (lastWidth != width && canCheckScreen)
		{
			if (width == 810f)
			{
				PlayerPrefs.SetInt("fullScreen", 0);
				if (SettingsManager.getInstance() != null)
				{
					SettingsManager.getInstance().goFullScreen = false;
				}
				if (GameEngine.GAME_STATE == GameEngine.GAME_STATE_IS_PLAYING)
				{
					UIManager.getInstance().StartCoroutine_Auto(UIManager.getInstance().pauseGame());
				}
			}
			else
			{
				PlayerPrefs.SetInt("fullScreen", 1);
			}
			StartCoroutine_Auto(monitorScreenCheck());
		}
		lastWidth = Screen.width;
		swHalf = width * 0.5f;
		shHalf = height * 0.5f;
		if ((UnityEngine.Object)guiCamera != null)
		{
			guiCamera.setOrtoSize(160f);
		}
	}

	public void Main()
	{
	}
}
