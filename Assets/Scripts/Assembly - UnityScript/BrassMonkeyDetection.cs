using Boo.Lang.Runtime;
using System;
using System.Net.Sockets;
using UnityEngine;
using UnityServer;
using UnityServer.Devices;
using UnityServer.IO;
using UnityServer.Util.Logging;

[Serializable]
public class BrassMonkeyDetection : MonoBehaviour
{
	public Texture2D bmLogo;

	public Texture2D bmLogoWithDevice;

	public Texture2D bmLogoError;

	public Texture2D bmLogoWithConnection;

	protected IphonesAvailable iPhonesAvailable;

	protected FloodWarning floodWarning;

	protected UDPNetConnection connection;

	public bool keyboardControl;

	private bool waitingDevice;

	private bool deviceConnected;

	private static BrassMonkeyDetection instance;

	private UnityServer.Devices.iPhone deviceToReset;

	public static InGameLogger logger = new InGameLogger();

	public static bool brassInitialized = false;

	private static BMDevice unityDevice;

	public static UnityServer.Devices.iPhone iphone;

	private bool pauseChange;

	private bool nextPauseState;

	private Vector2 scrollP;

	public bool showLog;

	private string @out;

	public bool hasFatalError;

	public static string fatalErrorMsg = string.Empty;

	private UnityTouchManager touchManager;

	protected int ackTimeouts;

	public BrassMonkeyDetection()
	{
		keyboardControl = true;
		waitingDevice = false;
		deviceConnected = false;
		pauseChange = false;
		nextPauseState = false;
		scrollP = Vector2.zero;
		showLog = false;
		@out = string.Empty;
		hasFatalError = false;
		ackTimeouts = 0;
	}

	public static BrassMonkeyDetection getInstance()
	{
		instance = (BrassMonkeyDetection)UnityEngine.Object.FindObjectOfType(typeof(BrassMonkeyDetection));
		if (!instance)
		{
			UnityEngine.Debug.LogError("There needs to be one active BrassMonkeyDetection script on a GameObject in your scene.");
		}
		return instance;
	}

	public void Start()
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected O, but got Unknown
		BrassMonkey.UID = "StarWarsTR";
		iPhonesAvailable = (IphonesAvailable)GetComponent(typeof(IphonesAvailable));
		floodWarning = (FloodWarning)GetComponent(typeof(FloodWarning));
		touchManager = GetComponent("UnityTouchManager");
		if (!brassInitialized)
		{
			LoggerFactory.SetLogger(logger);
			DNSUtility.addressStore = new UnityDNSAddressStore();
		}
		connection = UDPNetConnection.GetInstance();
		connection.clearEvents();
		connection.DeviceStateChange += OnDeviceStateChange;
		connection.FloodWarning += OnFloodWarning;
		connection.ServerError += OnServerError;
		if (connection.EstablishConnection())
		{
			if (!brassInitialized)
			{
				brassInitialized = true;
				unityDevice = new UnityDevice("UnityDevice", "UnityPlayer" + UnityEngine.Random.Range(0, 200000));
				connection.ConnectDevice(unityDevice);
			}
			if (!RuntimeServices.EqualityOperator(iphone, null))
			{
				iphone.TouchManager = (ITouchManager)touchManager;
			}
		}
	}

	public void OnServerError(BrassMonkeyException exception)
	{
		logger.Debug("FATAL ERROR: {0} -- {1}", exception.type, exception.message);
		checked
		{
			if (exception.type == BrassMonkeyException.SOCKET_ERROR)
			{
				BrassMonkeySocketException ex = (BrassMonkeySocketException)exception;
				SocketException exception2 = ex.exception;
				if (!RuntimeServices.EqualityOperator(iphone, null) && iphone.GetConnectionState() == ConnectionState.CONNECTED)
				{
					return;
				}
				if (exception2.ErrorCode == 10048)
				{
					PlayOnline();
					if (!hasFatalError)
					{
						hasFatalError = true;
						fatalErrorMsg = "This connection is already bound.\n  Make sure only one instance of the game\n is running or try and\n restart your browser.";
					}
				}
				else
				{
					connection.SelectNextSocket(null);
				}
			}
			else if (exception.type == BrassMonkeyException.FATAL_ERROR)
			{
				PlayOnline();
				if (!hasFatalError)
				{
					hasFatalError = true;
					fatalErrorMsg = exception.message;
				}
			}
			else if (exception.type == BrassMonkeyException.ACK_TIMEOUT)
			{
				if (RuntimeServices.EqualityOperator(iphone, null))
				{
					connection.SelectNextSocket(null);
				}
				ackTimeouts++;
				if (ackTimeouts > DNSUtility.AddressList.Length * 2)
				{
					ackTimeouts = 0;
					connection.ReleasePendingConnections();
					iPhonesAvailable.hasFatalError = true;
					hasFatalError = true;
					fatalErrorMsg = "Unable to establish a connection with\nthe selected device.  Make sure\nthe device is connected to\nthe same network.";
					iPhonesAvailable.fatalErrorMsg = fatalErrorMsg;
				}
			}
			else
			{
				iPhonesAvailable.currentErr = exception.message;
			}
		}
	}

	public void OnDeviceStateChange(INetConnection connection, BMDevice device, ConnectionState fromState, ConnectionState toState)
	{
		switch (toState)
		{
		case ConnectionState.AVAILABLE:
			UnityEngine.Debug.Log("DEVICE AVAILABLE");
			OnDeviceAvailable((UnityServer.Devices.iPhone)device);
			break;
		case ConnectionState.CONNECTED:
			UnityEngine.Debug.Log("DEVICE CONNECTED");
			OnDeviceConnected((UnityServer.Devices.iPhone)device);
			break;
		case ConnectionState.DISCONNECTED:
			UnityEngine.Debug.Log("DEVICE DISCONNECTED");
			OnDeviceDisconnected((UnityServer.Devices.iPhone)device);
			break;
		}
	}

	public void OnFloodWarning(bool flooding)
	{
		if (flooding)
		{
			floodWarning.show(this);
		}
		else
		{
			floodWarning.hide();
		}
	}

	public void Update()
	{
		if (pauseChange)
		{
			pauseChange = false;
			SetPause(nextPauseState);
		}
	}

	public void triggerPause(bool p)
	{
		pauseChange = true;
		nextPauseState = p;
	}

	public void OnGUI()
	{
		GUI.depth = 1001;
		if (GameEngine.GAME_STATE == GameEngine.GAME_STATE_PAUSED || GameEngine.GAME_STATE == GameEngine.GAME_STATE_MAIN_MENU)
		{
			Texture2D image = bmLogo;
			if (DeviceStore.GetInstance().Size() > 0)
			{
				image = bmLogoWithDevice;
			}
			if (!RuntimeServices.EqualityOperator(iphone, null))
			{
				image = bmLogoWithConnection;
			}
			if (hasFatalError)
			{
				image = bmLogoError;
			}
			GUI.BeginGroup(new Rect((float)Screen.width * 0.5f - 405f, (float)Screen.height * 0.5f - 270f, 810f, 540f));
			if (GUI.Button(new Rect(6f, 450f, 70f, 42f), image, "label"))
			{
				iPhonesAvailable.hasFatalError = hasFatalError;
				iPhonesAvailable.fatalErrorMsg = fatalErrorMsg;
				iPhonesAvailable.show(this, false, string.Empty);
			}
			GUI.EndGroup();
		}
		if (showLog)
		{
			LogGUI();
		}
		GUI.depth = 0;
	}

	public void LogGUI()
	{
		@out = logger.Output;
		checked
		{
			GUI.Box(new Rect(300f, 25f, 500f, Screen.height - 60), "Log Output");
			scrollP = GUI.BeginScrollView(new Rect(301f, 50f, 499f, Screen.height - 101), scrollP, new Rect(0f, 0f, 500f, 50000f));
			@out = GUI.TextArea(new Rect(10f, 20f, 490f, 50000f), @out);
			GUI.EndScrollView();
		}
	}

	public void OnDeviceAvailable(UnityServer.Devices.iPhone device)
	{
	}

	public void handleAvailableDevice()
	{
	}

	public bool canHandleWaitingDevice()
	{
		int num = (!deviceConnected) ? 1 : 0;
		if (num != 0)
		{
			num = ((GameEngine.getInstance() == null) ? 1 : 0);
			if (num == 0)
			{
				num = ((GameEngine.GAME_STATE == GameEngine.GAME_STATE_LOADING_TRENCH) ? 1 : 0);
			}
			if (num == 0)
			{
				num = ((GameEngine.GAME_STATE == GameEngine.GAME_STATE_IS_PLAYING) ? 1 : 0);
			}
			if (num == 0)
			{
				num = ((GameEngine.GAME_STATE == GameEngine.GAME_STATE_PAUSED) ? 1 : 0);
			}
			if (num == 0)
			{
				num = ((GameEngine.GAME_STATE == GameEngine.GAME_STATE_SUB_LEVEL_PAUSE) ? 1 : 0);
			}
		}
		return (byte)num != 0;
	}

	public void OnDeviceConnected(UnityServer.Devices.iPhone device)
	{
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Expected O, but got Unknown
		UnityEngine.Debug.Log("DEVICE CONNECTED " + iPhonesAvailable);
		ackTimeouts = 0;
		deviceConnected = true;
		try
		{
			iphone = device;
			if ((bool)(UnityEngine.Object)touchManager)
			{
				iphone.TouchManager = (ITouchManager)touchManager;
			}
			UnityEngine.Debug.Log("set the touchm");
		}
		catch (Exception rhs)
		{
			UnityEngine.Debug.Log("GOT AN ERROR: " + rhs);
		}
		XWingFlightControls.setFlightController((object)new IPhoneController(device));
		UnityEngine.Debug.Log("after the XFC set");
		unityDevice.SetVisible(visible: false);
		iPhonesAvailable.hide();
	}

	public void OnDeviceDisconnected(UnityServer.Devices.iPhone device)
	{
		UnityEngine.Debug.Log("DEVICE DISCONNECTED :" + keyboardControl + ":");
		iPhonesAvailable.deviceDisconnected(device.GetDeviceId());
		if (RuntimeServices.EqualityOperator(device, iphone))
		{
			unityDevice.SetVisible(visible: true);
			deviceConnected = false;
			if (!keyboardControl)
			{
				triggerPause(p: true);
				iphone = null;
				iPhonesAvailable.show(this, true, "CONNECTION TO DEVICE LOST");
				touchManager.set_touches(new TouchState[0]);
			}
		}
	}

	public void OnFloodWarning(object flooding)
	{
		if (!keyboardControl)
		{
			if (floodWarning.alpha == 0f && RuntimeServices.ToBool(flooding))
			{
				triggerPause(p: true);
				floodWarning.show(this);
			}
			if (floodWarning.alpha > 0f && !RuntimeServices.ToBool(flooding))
			{
				triggerPause(p: false);
				floodWarning.hide();
			}
		}
	}

	public void PlayOnline()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		keyboardControl = true;
		XWingFlightControls.setFlightController((object)new KeyboardAndMouseController());
		if (iphone != null)
		{
			ReleaseControllingDevice();
		}
		iPhonesAvailable.hide();
	}

	public void Reconnect()
	{
		hasFatalError = false;
		iPhonesAvailable.hasFatalError = hasFatalError;
		iphone = null;
		connection.Dispose();
		connection = null;
		Invoke("startupConnection", 5f);
		iPhonesAvailable.releasingDevice = true;
		iPhonesAvailable.currentErr = "Establishing Connection";
	}

	private void startupConnection()
	{
		iPhonesAvailable.releasingDevice = false;
		connection = UDPNetConnection.GetInstance();
		connection.clearEvents();
		connection.DeviceStateChange += OnDeviceStateChange;
		connection.FloodWarning += OnFloodWarning;
		connection.ServerError += OnServerError;
		if (connection.EstablishConnection())
		{
			unityDevice = new UnityDevice("UnityDevice", "UnityPlayer" + UnityEngine.Random.Range(0, 200000));
			connection.ConnectDevice(unityDevice);
			iPhonesAvailable.hide();
		}
	}

	public void ReleaseControllingDevice()
	{
		if (iphone != null)
		{
			iphone.UpdateConnectionState(ConnectionState.DISCONNECTED);
			deviceToReset = iphone;
			Invoke("resetDevice", 1f);
			touchManager.set_touches(new TouchState[0]);
			iphone = null;
		}
	}

	public void ConnectDevice(BMDevice device)
	{
		keyboardControl = false;
		UnityEngine.Debug.Log("Connecting " + device);
		if (!RuntimeServices.EqualityOperator(device, iphone))
		{
			if (!RuntimeServices.EqualityOperator(iphone, null) && !RuntimeServices.EqualityOperator(iphone, device))
			{
				ReleaseControllingDevice();
			}
			UnityEngine.Debug.Log(device);
			if (!DNSUtility.DeviceOnAvailableSubDomain(device))
			{
				hasFatalError = true;
				iPhonesAvailable.hasFatalError = hasFatalError;
				iPhonesAvailable.fatalErrorMsg = "Unable to establish a connection with\nthe selected device.  Make sure\nthe device is connection to\the same network.";
				iPhonesAvailable.show(this, false, "Device on Wrong SubDomain");
			}
			else
			{
				connection.ConnectDevice(device);
			}
		}
	}

	private void resetDevice()
	{
		if (!RuntimeServices.EqualityOperator(deviceToReset, null))
		{
			deviceToReset.UpdateConnectionState(ConnectionState.AVAILABLE);
		}
		deviceToReset = null;
	}

	public void OnApplicationQuit()
	{
		UnityEngine.Debug.Log("Destroying BrassMonkey");
		if (!RuntimeServices.EqualityOperator(connection, null))
		{
			connection.Dispose();
		}
	}

	private void pauseGame()
	{
		SetPause(true);
	}

	private void unpauseGame()
	{
		SetPause(false);
	}

	private void SetPause(object p)
	{
		if (GameEngine.GAME_STATE != GameEngine.GAME_STATE_IS_PLAYING && GameEngine.GAME_STATE != GameEngine.GAME_STATE_PAUSED)
		{
			return;
		}
		UIManager uIManager = UIManager.getInstance();
		if (uIManager != null)
		{
			if (RuntimeServices.ToBool(p))
			{
				uIManager.StartCoroutine_Auto(uIManager.pauseGame());
			}
			else
			{
				uIManager.unPauseGame();
			}
		}
	}

	public void Main()
	{
	}
}
