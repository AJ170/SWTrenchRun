using Boo.Lang.Runtime;
using System;
using UnityEngine;
using UnityScript.Lang;
using UnityServer;
using UnityServer.Devices;

[Serializable]
public class IphonesAvailable : MonoBehaviour
{
	public Texture2D overlay;

	public Texture2D seperator;

	public bool showing;

	public GUIStyle textStyleHeader;

	public GUIStyle textStyleLabels;

	public GUIStyle errorStyle;

	public GUIStyle reconnectStyle;

	public GUIStyle ignoreStyle;

	public GUISkin buttonSkin;

	public GUISkin headerSkin;

	private bool showPlayOnlineButton;

	private BrassMonkeyDetection brassMonkeyDetection;

	private float alpha;

	private int sw;

	private int sh;

	private float TOP;

	private float LEFT;

	private float GAP;

	private float BUTTON_WIDTH;

	private float BUTTON_HEIGHT;

	public Texture2D bgTexture;

	public GUIStyle useDeviceStyle;

	public GUIStyle useMouseStyle;

	public Texture2D availHeaderTexture;

	public string currentErr;

	public double selectedDevice;

	public static string selectedDeviceID = string.Empty;

	private bool connectingDevice;

	public bool releasingDevice;

	public bool hasFatalError;

	public string fatalErrorMsg;

	private Vector2 deviceScrollPos;

	public IphonesAvailable()
	{
		showing = false;
		showPlayOnlineButton = false;
		alpha = 0f;
		sw = 810;
		sh = 540;
		TOP = 80f;
		LEFT = 74f;
		GAP = 5f;
		BUTTON_WIDTH = 200f;
		BUTTON_HEIGHT = 25f;
		currentErr = string.Empty;
		selectedDevice = -1.0;
		connectingDevice = false;
		releasingDevice = false;
		hasFatalError = false;
		fatalErrorMsg = string.Empty;
		deviceScrollPos = default(Vector2);
	}

	public void Start()
	{
	}

	public bool canPressButton()
	{
		int num = (!connectingDevice) ? 1 : 0;
		if (num != 0)
		{
			num = ((!releasingDevice) ? 1 : 0);
		}
		return (byte)num != 0;
	}

	public void drawFatalError(double gw, double gh)
	{
		headerSkin.box.normal.textColor = new Color(1f, 0f, 0f, 1f);
		GUI.skin = headerSkin;
		GUI.BeginGroup(new Rect((float)((double)((float)sw * 0.5f) - gw * 0.5), (float)((double)((float)sh * 0.5f) - gh * 0.5), (float)gw, (float)gh));
		GUI.Box(new Rect(0f, 0f, (float)gw, (float)gh), string.Empty);
		textStyleHeader.normal.textColor = new Color(1f, 0f, 0f, 1f);
		GUI.Label(new Rect(0f, 10f, (float)gw, 20f), "FATAL ERROR", textStyleHeader);
		GUI.Label(new Rect(0f, 100f, (float)gw, 106f), fatalErrorMsg, textStyleHeader);
		textStyleHeader.normal.textColor = new Color(1f, 1f, 1f, 1f);
		if (GUI.Button(new Rect(182f, (float)(gh - 26.0 - 10.0), 152f, 26f), string.Empty, ignoreStyle))
		{
			hide();
		}
		if (GUI.Button(new Rect(15f, (float)(gh - 26.0 - 10.0), 152f, 26f), string.Empty, reconnectStyle))
		{
			brassMonkeyDetection.Reconnect();
		}
		GUI.EndGroup();
	}

	public void drawDeviceSelection(double gw, double gh)
	{
		int num = (!(currentErr == string.Empty)) ? 15 : 0;
		headerSkin.box.normal.textColor = ((!connectingDevice && !releasingDevice) ? new Color(1f, 0f, 0f, 1f) : new Color(1f, 1f, 1f, 1f));
		GUI.skin = headerSkin;
		if (currentErr != string.Empty)
		{
			GUI.Box(new Rect((float)((double)((float)sw * 0.5f) - gw * 0.5), (float)((double)((float)sh * 0.5f) - gh * 0.5 - (double)num), (float)gw, 25f), currentErr);
		}
		GUI.BeginGroup(new Rect((float)((double)((float)sw * 0.5f) - gw * 0.5), (float)((double)((float)sh * 0.5f) - gh * 0.5 + (double)num), (float)gw, (float)gh));
		GUI.Box(new Rect(0f, 0f, (float)gw, (float)gh), string.Empty);
		GUI.DrawTexture(new Rect((float)((gw - 210.0) / 2.0), 10f, 210f, 30f), availHeaderTexture);
		UnityScript.Lang.Array array = DeviceStore.GetInstance().GetDevicesOfType(UnityServer.DeviceType.iPhone);
		if (array.length == 1)
		{
			selectedDevice = 0.0;
		}
		deviceScrollPos = GUI.BeginScrollView(new Rect(LEFT, TOP - 15f, 260f, 110f), deviceScrollPos, new Rect(0f, 0f, 240f, Mathf.Max(110f, (float)array.length * (BUTTON_HEIGHT + GAP))));
		selectedDevice = -1.0;
		for (int i = 0; i < array.length; i = checked(i + 1))
		{
			float left = 0f;
			float top = 0f + (float)i * (BUTTON_HEIGHT + GAP);
			float bUTTON_WIDTH = BUTTON_WIDTH;
			BMDevice bMDevice = (BMDevice)RuntimeServices.Coerce(array[i], typeof(BMDevice));
			bool flag = false;
			if (bMDevice.GetDeviceId() == selectedDeviceID)
			{
				flag = true;
				selectedDevice = i;
			}
			textStyleLabels.onNormal.textColor = ((!flag) ? new Color(1f, 1f, 1f, 1f) : new Color(0.23f, 0.8f, 0.113f, 1f));
			if (GUI.Toggle(new Rect(left, top, BUTTON_WIDTH, BUTTON_HEIGHT), flag, "  " + bMDevice.GetDeviceName(), textStyleLabels))
			{
				selectedDeviceID = bMDevice.GetDeviceId();
				selectedDevice = i;
			}
		}
		GUI.EndScrollView();
		GUI.skin = buttonSkin;
		if (array.length > 0)
		{
			if (GUI.Button(new Rect(15f, (float)(gh - 26.0 - 10.0), 152f, 26f), string.Empty, useDeviceStyle) && selectedDevice > -1.0 && canPressButton())
			{
				connectingDevice = true;
				checked
				{
					currentErr = "Connecting: " + (array[(int)selectedDevice] as BMDevice).GetDeviceName() + "...";
					if (RuntimeServices.EqualityOperator(array[(int)selectedDevice], BrassMonkeyDetection.iphone))
					{
						hide();
						return;
					}
					brassMonkeyDetection.ConnectDevice((BMDevice)RuntimeServices.Coerce(array[(int)selectedDevice], typeof(BMDevice)));
				}
			}
			if (GUI.Button(new Rect(182f, (float)(gh - 26.0 - 10.0), 152f, 26f), string.Empty, useMouseStyle) && canPressButton())
			{
				selectedDeviceID = string.Empty;
				brassMonkeyDetection.PlayOnline();
			}
		}
		else
		{
			GUI.Label(new Rect(0f, 70f, (float)gw, 106f), "NO DEVICES AVAILABLE*\n\nTo control the game using the Brass Monkey Remote,\nyou will need to install and run Star Wars: Trench Run\non your iPod Touch or iPhone. Click the iPhone button\nbelow for a link to the App Store. You will also\n need to purchase the Brass Monkey Remote\n upgrade within the app.", textStyleHeader);
			if (GUI.Button(new Rect((float)((gw - 152.0) * 0.5), (float)(gh - 26.0 - 10.0), 152f, 26f), string.Empty, useMouseStyle) && canPressButton())
			{
				selectedDeviceID = string.Empty;
				brassMonkeyDetection.PlayOnline();
			}
		}
		GUI.skin = headerSkin;
		if (!canPressButton())
		{
			GUI.Box(new Rect(0f, 0f, (float)gw, (float)gh), string.Empty);
		}
		GUI.EndGroup();
		if (array.length == 0)
		{
			headerSkin.box.normal.textColor = new Color(1f, 1f, 1f, 1f);
			GUI.Box(new Rect((float)((double)((float)sw * 0.5f) - gw * 0.5), (float)((double)((float)sh * 0.5f) + gh * 0.5 + (double)num + 10.0), (float)gw, 45f), "*If your device is not detecting turn off all firewalls,\n and open ports 9050-9061 on your router.");
		}
	}

	public void OnGUI()
	{
		if (alpha != 0f)
		{
			double gw = 350.0;
			double gh = 244.0;
			GUI.depth = 100;
			GUI.BeginGroup(new Rect((float)Screen.width * 0.5f - 405f, (float)Screen.height * 0.5f - 270f, 810f, 540f));
			if (hasFatalError)
			{
				drawFatalError(gw, gh);
			}
			else
			{
				drawDeviceSelection(gw, gh);
			}
			GUI.EndGroup();
			GUI.depth = 0;
		}
	}

	public void hide()
	{
		alpha = 0f;
		showing = false;
	}

	public void deviceDisconnected(object deviceID)
	{
		if (connectingDevice && RuntimeServices.EqualityOperator(selectedDeviceID, deviceID))
		{
			connectingDevice = false;
		}
	}

	public void show(object brassMonkeyDetection, object showPlayOnlineButton, object err)
	{
		connectingDevice = false;
		currentErr = (string)RuntimeServices.Coerce(err, typeof(string));
		this.brassMonkeyDetection = (BrassMonkeyDetection)RuntimeServices.Coerce(brassMonkeyDetection, typeof(BrassMonkeyDetection));
		this.showPlayOnlineButton = RuntimeServices.UnboxBoolean(showPlayOnlineButton);
		alpha = 1f;
		showing = true;
	}

	public void Main()
	{
	}
}
