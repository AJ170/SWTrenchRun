using Boo.Lang;
using Boo.Lang.Runtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class XWingFlightControls : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class setCurrentTurret_0024320 : GenericGenerator<object>
	{
		internal int _0024turret1384;

		internal XWingFlightControls _0024self_1385;

		public setCurrentTurret_0024320(int turret, XWingFlightControls self_)
		{
			_0024turret1384 = turret;
			_0024self_1385 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024turret1384, _0024self_1385);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class setInTurretForHanSoloArcade_0024373 : GenericGenerator<WaitForSeconds>
	{
		internal XWingFlightControls _0024self_1403;

		public setInTurretForHanSoloArcade_0024373(XWingFlightControls self_)
		{
			_0024self_1403 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1403);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class transitionHanSolo_0024408 : GenericGenerator<WaitForSeconds>
	{
		internal XWingFlightControls _0024self_1429;

		public transitionHanSolo_0024408(XWingFlightControls self_)
		{
			_0024self_1429 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1429);
		}
	}

	private static XWingFlightControls instance;

	public static bool rearView = false;

	public static Matrix4x4 calibrationMatrix;

	private static IXWingController accelerationController = new KeyboardAndMouseController();

	public static bool evasiveMove = false;

	public GameObject xwingModel;

	public GameObject xwingPrefab;

	public GameObject darthPrefab;

	public GameObject falconPrefab;

	public GameObject ywingPrefab;

	public GameObject tiePrefab;

	public GameObject yWingContainer;

	public float forwardVelocity;

	public float brakeVelocity;

	public float trenchWidth;

	public float trenchHeight;

	public Camera mainCamera;

	public float cameraFollowDistance;

	public float cockpitChaseDistance;

	public float cameraHeight;

	public bool debug;

	public float sensitivity;

	public float targetSensitivity;

	public float distanceSensitivity;

	public bool cockpitView;

	public bool goVertical;

	public bool applyBrakes;

	public GameObject laserContainer;

	public GameObject surfaceCannonContainer;

	public GameObject engineGlow;

	public bool darthVaderView;

	public float darthVaderDistance;

	public float currentVelocity;

	public float xMoveSensitivity;

	public float yMoveSensitivity;

	public float xSensitivity;

	public float ySensitivity;

	public bool freeFlight;

	public bool isDead;

	public ScreenInfo screenInfo;

	public bool turretMode;

	public bool useSceneCam;

	private GameObject target;

	public Transform targetTransform;

	private Transform cameraTransform;

	private Transform laserTowerTransform;

	private Transform surfaceCannonTransform;

	private Transform xwingModelTransform;

	private Transform thisTransform;

	private Rigidbody thisRigidbody;

	private Transform falconTransform;

	private Transform yWingContainerTransform;

	private Renderer falconRenderer;

	private Quaternion originalCameraRotation;

	private Vector3 originalXwingScale;

	private Vector3 originalXwingPosition;

	private float originalEngineGlowZ;

	private DarthVaderManager dvm;

	private float cameraDynamicDistance;

	private float cameraDynamicHeight;

	private GameEngine gameEngine;

	private SettingsManager settingsManager;

	private LevelManager levelManager;

	private Vector3 euler;

	private bool move;

	private bool verticalResetSatisfied;

	private bool rollRight;

	private Vector3 accelerator;

	private float surfaceCannonDistance;

	public GameObject xwingLaserManager;

	public GameObject crosshairs;

	private Vector3 originalXLMPos;

	public int lastCannon;

	private GameObject topTurret;

	private GameObject bottomTurret;

	public bool enteredHanSoloViaGameEngine;

	private float camDistCounter;

	private Vector3 camStart;

	public bool inTransition;

	public bool canFireWeapons;

	private float rX;

	private float rY;

	private float rZ;

	private float sw;

	private float sh;

	private float px;

	private float py;

	private Vector3 @out;

	public float bmLerpSensitivity;

	public float freeFlight_sensitivity;

	public float freeFlight_ZRollSensitivity;

	public float freeFlight_dampenRotV;

	public float freeFlight_dampenZroll;

	public float freeFlight_dampenVelocity;

	public float freeFlightCameraSensitivity;

	private Vector3 velocity;

	private Vector3 rotV;

	private float xBuffer;

	private float dTime;

	private float xMove;

	private float yMove;

	private float freeFlightOffset;

	private int maxXAngle;

	private float currentX;

	private Vector3 freeFlightDif;

	private int xAxis;

	private int yAxis;

	public float maxXAxis;

	private bool exhaustPortFollow;

	public float tempXMove;

	public float changeVelocity;

	public float preChangeVelocity;

	private Vector3 forceVector;

	private float turnSpeedModifier;

	private XWingSettings xs;

	private Vector3 darthDif;

	private Vector3 trans;

	private DarthVaderChaseLevelSettings dvcs;

	private float dz;

	private Quaternion rearViewRotation;

	public Vector3 darthPositionSensitivity;

	public float turretSensitivity;

	private float tax;

	private float tay;

	public float lerpSensitivity;

	public Vector3 sceneCamPos;

	public Vector3 sceneCamRot;

	public float cockpitJogLimit;

	public float cockpitJogVelocityOffset;

	public Camera cockpitCamera;

	public Transform cockpitCameraTransform;

	public XWingFlightControls()
	{
		forwardVelocity = 1200f;
		brakeVelocity = 750f;
		trenchWidth = 0.5f;
		trenchHeight = 0.4f;
		cameraFollowDistance = 0.35f;
		cameraHeight = 2f;
		debug = false;
		sensitivity = 2f;
		targetSensitivity = 7f;
		distanceSensitivity = 2f;
		cockpitView = false;
		goVertical = false;
		applyBrakes = false;
		darthVaderView = false;
		darthVaderDistance = 7f;
		xMoveSensitivity = 0.15f;
		yMoveSensitivity = 0.15f;
		xSensitivity = 5f;
		ySensitivity = 5f;
		freeFlight = true;
		isDead = false;
		turretMode = false;
		euler = Vector3.zero;
		move = false;
		verticalResetSatisfied = true;
		rollRight = false;
		lastCannon = 0;
		enteredHanSoloViaGameEngine = false;
		inTransition = false;
		canFireWeapons = true;
		@out = default(Vector3);
		bmLerpSensitivity = 7f;
		freeFlight_sensitivity = 250f;
		freeFlight_ZRollSensitivity = 3f;
		freeFlight_dampenRotV = 0.15f;
		freeFlight_dampenZroll = 0.012f;
		freeFlight_dampenVelocity = 0.8f;
		freeFlightCameraSensitivity = 0.0075f;
		maxXAngle = 30;
		maxXAxis = 16f;
		exhaustPortFollow = false;
		xs = XWingSettings.getInstance();
		rearViewRotation = Quaternion.identity;
		turretSensitivity = 100f;
		tax = 0f;
		tay = 0f;
		lerpSensitivity = 0.5f;
		sceneCamPos = new Vector3(0f, 0f, -5f);
		sceneCamRot = new Vector3(0f, 0f, 0f);
		cockpitJogLimit = 2.5f;
		cockpitJogVelocityOffset = 0.075f;
	}

	public static XWingFlightControls getInstance()
	{
		if (!instance)
		{
			instance = (XWingFlightControls)UnityEngine.Object.FindObjectOfType(typeof(XWingFlightControls));
			if (!instance)
			{
				UnityEngine.Debug.LogWarning("There needs to be one active XWingFlightControls script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void Start()
	{
	}

	public void init()
	{
		calibrationMatrix.SetRow(0, new Vector4(0.7163053f, 0.00746565f * -1f, 0.6977471f, 0f));
		calibrationMatrix.SetRow(1, new Vector4(0.007465651f * -1f, 0.9998035f, 0.01836176f, 0f));
		calibrationMatrix.SetRow(2, new Vector4(0.6977471f * -1f, 0.01836176f * -1f, 0.7161088f, 0f));
		calibrationMatrix.SetRow(3, new Vector4(0f, 0f, 0f, 1f));
		if (debug)
		{
			target = GameObject.CreatePrimitive(PrimitiveType.Sphere);
			int num = 2;
			Vector3 localScale = target.transform.localScale;
			localScale.x = num;
			Vector3 vector2 = target.transform.localScale = localScale;
			int num2 = 2;
			Vector3 localScale2 = target.transform.localScale;
			localScale2.y = num2;
			Vector3 vector4 = target.transform.localScale = localScale2;
			int num3 = 2;
			Vector3 localScale3 = target.transform.localScale;
			localScale3.z = num3;
			Vector3 vector6 = target.transform.localScale = localScale3;
		}
		else
		{
			target = new GameObject();
		}
		settingsManager = SettingsManager.getInstance();
		levelManager = LevelManager.getInstance();
		dvcs = DarthVaderChaseLevelSettings.getInstance();
		if (Time.fixedDeltaTime == 0.04f)
		{
			sensitivity *= 1.35f;
			freeFlight_sensitivity *= 1.05f;
			darthPositionSensitivity = dvcs.darthPositionSensitivity * 0.65f;
		}
		else
		{
			darthPositionSensitivity = dvcs.darthPositionSensitivity;
		}
		thisRigidbody = rigidbody;
		thisTransform = transform;
		cameraTransform = mainCamera.transform;
		if (GameLevels.currentLevel != GameLevels.ESCAPE && GameLevels.currentLevel != GameLevels.DOG_FIGHT && GameLevels.currentLevel != GameLevels.DOG_FIGHT_ARCADE)
		{
			targetTransform = target.transform;
		}
		prepShipModels();
		forwardVelocity = settingsManager.xwingSettings.maxSpeed;
		brakeVelocity = settingsManager.xwingSettings.minSpeed;
		cameraFollowDistance = settingsManager.xwingSettings.cameraChaseDistance;
		cockpitChaseDistance = settingsManager.xwingSettings.cockpitChaseDistance;
		darthVaderDistance = settingsManager.xwingSettings.darthChaseDistance;
		gameEngine = GameEngine.getInstance();
		if (GameLevels.currentLevel != GameLevels.ESCAPE && GameLevels.currentLevel != GameLevels.DOG_FIGHT && GameLevels.currentLevel != GameLevels.DOG_FIGHT_ARCADE)
		{
			Vector3 position = transform.position;
			float x = position.x;
			Vector3 position2 = target.transform.position;
			position2.x = x;
			Vector3 vector8 = target.transform.position = position2;
			Vector3 position3 = transform.position;
			float y = position3.y;
			Vector3 position4 = target.transform.position;
			position4.y = y;
			Vector3 vector10 = target.transform.position = position4;
			Vector3 position5 = transform.position;
			float z = position5.z + distanceSensitivity;
			Vector3 position6 = target.transform.position;
			position6.z = z;
			Vector3 vector12 = target.transform.position = position6;
		}
		originalXLMPos = xwingLaserManager.transform.localPosition;
		currentVelocity = 0f;
		cameraDynamicDistance = cameraFollowDistance;
		cameraDynamicHeight = cameraHeight;
		if (laserContainer != null)
		{
			laserTowerTransform = laserContainer.transform;
		}
		if (surfaceCannonContainer != null)
		{
			surfaceCannonTransform = surfaceCannonContainer.transform;
		}
		if (ShipModes.shipMode == ShipModes.SHIP_XWING_FALCON || ShipModes.shipMode == ShipModes.SHIP_XWING)
		{
			Vector3 localPosition = engineGlow.transform.localPosition;
			originalEngineGlowZ = localPosition.z;
		}
		int difficulty = DifficultySettings.difficulty;
		if (difficulty == DifficultySettings.EASY)
		{
			surfaceCannonDistance = 80f;
		}
		else if (difficulty == DifficultySettings.MEDIUM)
		{
			surfaceCannonDistance = 100f;
		}
		else if (difficulty == DifficultySettings.HARD)
		{
			surfaceCannonDistance = 120f;
		}
		else if (difficulty == DifficultySettings.JEDI)
		{
			surfaceCannonDistance = 130f;
		}
		canFireWeapons = true;
		if (SettingsDelegate.gameLevel != GameLevels.DOG_FIGHT && SettingsDelegate.gameLevel != GameLevels.DOG_FIGHT_ARCADE && SettingsDelegate.gameLevel != GameLevels.ESCAPE)
		{
			dvm = DarthVaderManager.getInstance();
		}
	}

	private void prepShipModels()
	{
		UnityEngine.Debug.Log("PRES SHIP MODELS: " + ShipModes.shipMode);
		int shipMode = ShipModes.shipMode;
		if (shipMode == ShipModes.SHIP_XWING)
		{
			if ((bool)darthPrefab)
			{
				UnityEngine.Object.Destroy(darthPrefab);
			}
			if ((bool)falconPrefab)
			{
				UnityEngine.Object.Destroy(falconPrefab);
			}
			if ((bool)ywingPrefab)
			{
				UnityEngine.Object.Destroy(ywingPrefab);
			}
			if ((bool)tiePrefab)
			{
				UnityEngine.Object.Destroy(tiePrefab);
			}
			if ((bool)GameObject.Find("MilleniumFalcon"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("MilleniumFalcon"));
			}
			xwingModel = xwingPrefab;
		}
		else if (shipMode == ShipModes.SHIP_YWING)
		{
			if ((bool)falconPrefab)
			{
				UnityEngine.Object.Destroy(falconPrefab);
			}
			if ((bool)darthPrefab)
			{
				UnityEngine.Object.Destroy(darthPrefab);
			}
			if ((bool)xwingPrefab)
			{
				UnityEngine.Object.Destroy(xwingPrefab);
			}
			if ((bool)engineGlow)
			{
				UnityEngine.Object.Destroy(engineGlow);
			}
			if ((bool)tiePrefab)
			{
				UnityEngine.Object.Destroy(tiePrefab);
			}
			if ((bool)GameObject.Find("MilleniumFalcon"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("MilleniumFalcon"));
			}
			xwingModel = ywingPrefab;
		}
		else if (shipMode == ShipModes.SHIP_FALCON)
		{
			if (GameLevels.currentLevel == GameLevels.TRENCH_RUN_ARCADE)
			{
				if ((bool)falconPrefab)
				{
					UnityEngine.Object.Destroy(falconPrefab);
				}
				falconPrefab = (GameObject.Find("MilleniumFalcon") as GameObject);
			}
			if ((bool)darthPrefab)
			{
				UnityEngine.Object.Destroy(darthPrefab);
			}
			if ((bool)xwingPrefab)
			{
				UnityEngine.Object.Destroy(xwingPrefab);
			}
			if ((bool)engineGlow)
			{
				UnityEngine.Object.Destroy(engineGlow);
			}
			if ((bool)ywingPrefab)
			{
				UnityEngine.Object.Destroy(ywingPrefab);
			}
			if ((bool)tiePrefab)
			{
				UnityEngine.Object.Destroy(tiePrefab);
			}
			if (GameLevels.currentLevel == GameLevels.ESCAPE)
			{
				turretMode = true;
			}
			else
			{
				turretMode = false;
			}
			topTurret = GameObject.Find("TopCannon");
			bottomTurret = GameObject.Find("BottomCannon");
			xwingModel = falconPrefab;
		}
		else if (shipMode == ShipModes.SHIP_DARTH_TIE)
		{
			if ((bool)falconPrefab)
			{
				UnityEngine.Object.Destroy(falconPrefab);
			}
			if ((bool)xwingPrefab)
			{
				UnityEngine.Object.Destroy(xwingPrefab);
			}
			if ((bool)engineGlow)
			{
				UnityEngine.Object.Destroy(engineGlow);
			}
			if ((bool)ywingPrefab)
			{
				UnityEngine.Object.Destroy(ywingPrefab);
			}
			if ((bool)tiePrefab)
			{
				UnityEngine.Object.Destroy(tiePrefab);
			}
			if ((bool)GameObject.Find("MilleniumFalcon"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("MilleniumFalcon"));
			}
			xwingModel = darthPrefab;
		}
		else if (shipMode == ShipModes.SHIP_TIE_FIGHTER)
		{
			if ((bool)falconPrefab)
			{
				UnityEngine.Object.Destroy(falconPrefab);
			}
			if ((bool)xwingPrefab)
			{
				UnityEngine.Object.Destroy(xwingPrefab);
			}
			if ((bool)engineGlow)
			{
				UnityEngine.Object.Destroy(engineGlow);
			}
			if ((bool)ywingPrefab)
			{
				UnityEngine.Object.Destroy(ywingPrefab);
			}
			if ((bool)darthPrefab)
			{
				UnityEngine.Object.Destroy(darthPrefab);
			}
			if ((bool)GameObject.Find("MilleniumFalcon"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("MilleniumFalcon"));
			}
			xwingModel = tiePrefab;
		}
		else if (shipMode == ShipModes.SHIP_XWING_FALCON)
		{
			if ((bool)darthPrefab)
			{
				UnityEngine.Object.Destroy(darthPrefab);
			}
			if ((bool)ywingPrefab)
			{
				UnityEngine.Object.Destroy(ywingPrefab);
			}
			if ((bool)tiePrefab)
			{
				UnityEngine.Object.Destroy(tiePrefab);
			}
			if ((bool)GameObject.Find("MilleniumFalcon"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("MilleniumFalcon"));
			}
			xwingModel = xwingPrefab;
			topTurret = GameObject.Find("TopCannon");
			bottomTurret = GameObject.Find("BottomCannon");
			falconTransform = falconPrefab.transform;
			falconTransform.localPosition = new Vector3(0f, -1000f, 650f);
			falconRenderer = (Renderer)falconPrefab.GetComponentInChildren(typeof(Renderer));
			falconRenderer.enabled = false;
			if ((bool)yWingContainer)
			{
				Component componentInChildren = yWingContainer.GetComponentInChildren(typeof(Renderer));
				yWingContainerTransform = yWingContainer.transform;
				int num = 250;
				Vector3 localPosition = yWingContainerTransform.localPosition;
				localPosition.z = num;
				Vector3 vector2 = yWingContainerTransform.localPosition = localPosition;
			}
		}
		xwingModelTransform = xwingModel.transform;
		originalCameraRotation = cameraTransform.rotation;
		originalXwingScale = xwingModelTransform.localScale;
		originalXwingPosition = xwingModelTransform.position;
	}

	public void updateOriginalCameraRotation(Quaternion rot)
	{
		originalCameraRotation = rot;
	}

	public void setCockPitView(bool value)
	{
		cockpitView = value;
		if (!value)
		{
			xwingModel.transform.localScale = originalXwingScale;
			if (ShipModes.shipMode == ShipModes.SHIP_XWING_FALCON || ShipModes.shipMode == ShipModes.SHIP_XWING)
			{
				float z = originalEngineGlowZ;
				Vector3 localPosition = engineGlow.transform.localPosition;
				localPosition.z = z;
				Vector3 vector2 = engineGlow.transform.localPosition = localPosition;
			}
			cameraTransform.rotation = originalCameraRotation;
			UIManager.getInstance().hideCockpit(UIManager.COCKPIT_XWING);
			mainCamera.transform.parent = thisTransform.parent;
			crosshairs.transform.localPosition = new Vector3(0.04026366f, 0.005076706f, 10.46f);
			if (GameLevels.currentLevel == GameLevels.ESCAPE || GameLevels.currentLevel == GameLevels.HAN_SOLO)
			{
				xwingLaserManager.transform.parent = GameObject.Find("XwingContainer").transform;
				xwingLaserManager.transform.localEulerAngles = Vector3.zero;
				xwingLaserManager.transform.localPosition = new Vector3(0f, 0f, 0.6652328f * -1f);
				UnityEngine.Debug.Log("===================RESETING CROSSHAIRS: " + originalXLMPos);
				crosshairs.transform.parent = GameObject.Find("XwingContainer").transform;
				crosshairs.transform.localEulerAngles = new Vector3(90f, 0f, 0f);
				crosshairs.transform.localPosition = new Vector3(0f, 0f, 10f);
			}
			else if (ShipModes.shipMode == ShipModes.SHIP_FALCON && GameLevels.currentLevel != GameLevels.ESCAPE)
			{
				GameObject.Find("FalconCargoLaserL").transform.localPosition = new Vector3(0.03158553f * -1f, 0.003759571f * -1f, 0.6179835f);
				GameObject.Find("FalconCargoLaserR").transform.localPosition = new Vector3(201f / (394f * (float)Math.PI), 0.0156371f * -1f, 0.6235205f);
				GameObject.Find("FalconCargoEmitterBottom").transform.localPosition = new Vector3(0.07501391f, 0.04786337f * -1f, 12.63886f);
			}
		}
		else
		{
			if (ShipModes.shipMode == ShipModes.SHIP_FALCON && GameLevels.currentLevel != GameLevels.ESCAPE)
			{
				GameObject.Find("FalconCargoLaserL").transform.localPosition = new Vector3(3.315267f * -1f, 0.1682195f * -1f, 0.9709919f);
				GameObject.Find("FalconCargoLaserR").transform.localPosition = new Vector3(3.252715f * -1f, 0.2995852f * -1f, 0.9390249f);
				GameObject.Find("FalconCargoEmitterBottom").transform.localPosition = new Vector3(3.315238f * -1f, 0.168223f * -1f, 10.72833f);
			}
			if (GameLevels.currentLevel != GameLevels.ESCAPE)
			{
				xwingModel.transform.localScale = Vector3.zero;
			}
			if (ShipModes.shipMode == ShipModes.SHIP_XWING_FALCON || ShipModes.shipMode == ShipModes.SHIP_XWING)
			{
				int num = -50;
				Vector3 localPosition2 = engineGlow.transform.localPosition;
				localPosition2.z = num;
				Vector3 vector4 = engineGlow.transform.localPosition = localPosition2;
			}
			UIManager.getInstance().showCockpit(UIManager.COCKPIT_XWING);
			setCockpitCamera();
		}
	}

	public void setCockpitCamera()
	{
		mainCamera.transform.parent = thisTransform;
		mainCamera.transform.localRotation = Quaternion.identity;
		UnityEngine.Debug.Log("SET COCKPIT CAMERA: " + ", " + ShipModes.shipMode + ", " + turretMode);
		if (turretMode)
		{
			UnityEngine.Debug.Log("Turret Mode? " + turretMode);
			UnityEngine.Debug.Log("Should switch to turret: " + lastCannon);
			StartCoroutine_Auto(setCurrentTurret(lastCannon));
			originalXLMPos = xwingLaserManager.transform.localPosition;
			xwingLaserManager.transform.parent = mainCamera.transform;
			crosshairs.transform.parent = mainCamera.transform;
			mainCamera.transform.localPosition = new Vector3(35f, 0f, 525f);
			crosshairs.transform.localPosition = new Vector3(0f, 0.005076706f, 10.46f);
		}
		else if (ShipModes.shipMode == ShipModes.SHIP_TIE_FIGHTER || ShipModes.shipMode == ShipModes.SHIP_DARTH_TIE)
		{
			UnityEngine.Debug.Log(2);
			mainCamera.transform.localPosition = new Vector3(0f, 0f, 525f);
		}
		else if (ShipModes.shipMode == ShipModes.SHIP_FALCON)
		{
			mainCamera.transform.localPosition = new Vector3(1.691929f * -1f, 10.7751f, 32.93796f * -1f);
			mainCamera.transform.localEulerAngles = new Vector3(346.0762f, 0f, 0f);
		}
		else
		{
			UnityEngine.Debug.Log(3);
			mainCamera.transform.localPosition = new Vector3(0f, 0f, 525f);
		}
	}

	public IEnumerator setCurrentTurret(int turret)
	{
		return new setCurrentTurret_0024320(turret, this).GetEnumerator();
	}

	public void switchDarthVaderView(bool value)
	{
		darthVaderView = value;
		setCockPitView(value: false);
	}

	public void updateDynamicCameraDistance()
	{
		if (darthVaderView)
		{
			cameraDynamicDistance = Mathf.Lerp(cameraDynamicDistance, darthVaderDistance, dTime * 2f);
			cameraDynamicHeight = Mathf.Lerp(cameraDynamicHeight, 0f, dTime * 2f);
		}
		else
		{
			cameraDynamicDistance = Mathf.Lerp(cameraDynamicDistance, cameraFollowDistance, dTime * 2f);
			cameraDynamicHeight = Mathf.Lerp(cameraDynamicHeight, cameraHeight, dTime * 2f);
		}
	}

	public void switchBrakes(bool value)
	{
		applyBrakes = value;
	}

	public void setFlightControls(bool free)
	{
		freeFlight = free;
	}

	public static void setFlightController(object flightController)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected O, but got Unknown
		UnityEngine.Debug.Log("Setting Flight Controller " + flightController);
		accelerationController = RuntimeServices.Coerce(flightController, typeof(IXWingController));
	}

	public void handleLevelChange(int previousLevel)
	{
		if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE || GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			freeFlight = true;
		}
		else
		{
			freeFlight = false;
		}
		if ((TrenchContainerSettings.currentSection != TrenchContainerSettings.HAN_SOLO_ENTER_TURRET && TrenchContainerSettings.currentSection != TrenchContainerSettings.HAN_SOLO_EXIT_TURRET) || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			return;
		}
		UnityEngine.Debug.Log("HANDLE LEVEL CHANGE FOR HAN SOLO - " + inTransition + ", turretMode: " + turretMode + ", SettingsDelegate.gameLevel: " + SettingsDelegate.gameLevel);
		if (TrenchContainerSettings.currentSection == TrenchContainerSettings.HAN_SOLO_ENTER_TURRET)
		{
			if (!inTransition && !turretMode && !enteredHanSoloViaGameEngine)
			{
				StartCoroutine_Auto(transitionHanSolo());
			}
		}
		else if (TrenchContainerSettings.currentSection == TrenchContainerSettings.HAN_SOLO_EXIT_TURRET)
		{
			StartCoroutine_Auto(transitionHanSolo());
		}
	}

	public IEnumerator setInTurretForHanSoloArcade()
	{
		return new setInTurretForHanSoloArcade_0024373(this).GetEnumerator();
	}

	private IEnumerator transitionHanSolo()
	{
		return new transitionHanSolo_0024408(this).GetEnumerator();
	}

	public void doUpdate()
	{
		dTime = Time.deltaTime;
		if ((bool)surfaceCannonTransform && GameLevels.currentLevel != GameLevels.HAN_SOLO && GameLevels.currentLevel != GameLevels.HAN_SOLO_ARCADE)
		{
			float y = 1.632961f * -1f;
			Vector3 position = surfaceCannonTransform.position;
			position.y = y;
			Vector3 vector2 = surfaceCannonTransform.position = position;
		}
		if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			updateFreeFlight();
		}
		else if (GameLevels.currentLevel != GameLevels.ESCAPE && GameLevels.currentLevel != GameLevels.DOG_FIGHT && GameLevels.currentLevel != GameLevels.DOG_FIGHT_ARCADE && !isDead)
		{
			updateDynamicCameraDistance();
			updateTrenchFlight();
		}
		updateVelocity();
		updateCamera();
	}

	private Vector3 getAcceleration()
	{
		if (BrassMonkeyDetection.iphone != null)
		{
			@out = Vector3.Lerp(@out, calibrationMatrix.MultiplyVector(accelerationController.GetAcceleration()), Time.deltaTime * bmLerpSensitivity);
			return @out;
		}
		sw = ScreenInfo.width;
		sh = ScreenInfo.height;
		rZ = 0f;
		if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE || GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			rX = Mathf.Clamp(ScreenInfo.screenPosX, ScreenInfo.xMax * -1f, ScreenInfo.xMax);
			rY = Mathf.Clamp(ScreenInfo.screenPosY, ScreenInfo.yMax * -1f, ScreenInfo.yMax);
			evasiveMove = ((rX == ScreenInfo.xMax || rY == ScreenInfo.yMax) ? true : false);
		}
		else
		{
			rX = ScreenInfo.screenPosX;
			rY = ScreenInfo.screenPosY;
			rZ = ScreenInfo.screenPosY / ScreenInfo.yMax;
		}
		if (rX < sw && rX > sw * -1f && rY < sh && rY > sh * -1f)
		{
			if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
			{
				px = rX / sw * 17.5f;
				py = rY / sh * 17.5f;
				rZ = 0f;
			}
			else
			{
				px = rX / sw * 20f;
				py = rY / sh * 20f;
			}
			return new Vector3(py, px, rZ);
		}
		return Vector3.zero;
	}

	public void updateFreeFlight()
	{
		if (GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			thisTransform.eulerAngles = new Vector3(0f, 0f, 0f);
			return;
		}
		accelerator = getAcceleration();
		goto IL_003d;
		IL_003d:
		accelerator *= -1f;
		xMove = accelerator.x * freeFlight_sensitivity;
		yMove = accelerator.y * (freeFlight_sensitivity * -1f);
		if (BrassMonkeyDetection.iphone != null)
		{
			evasiveMove = ((xMove < -126f || xMove > 115f || yMove < -115f || yMove > 115f) ? true : false);
		}
		dTime = Time.deltaTime;
		rotV = Vector3.Slerp(thisTransform.eulerAngles, new Vector3(xMove * dTime, yMove * dTime, yMove * -1f * dTime * freeFlight_ZRollSensitivity), dTime * freeFlight_sensitivity);
		freeFlightDif = transform.eulerAngles - Vector3.zero;
		if (freeFlightDif.z > 180f)
		{
			freeFlightDif.z -= 360f;
		}
		Vector3 eulerAngles = thisTransform.eulerAngles;
		currentX = eulerAngles.x;
		if (currentX > 180f)
		{
			currentX -= 360f;
		}
		freeFlightOffset = 1f - Mathf.Abs(currentX) / (float)maxXAngle;
		freeFlightOffset = freeFlight_dampenZroll * freeFlightOffset;
		if (freeFlightOffset < 0f)
		{
			freeFlightOffset = 0f;
		}
		velocity += rotV * freeFlight_dampenRotV;
		velocity.z -= freeFlightDif.z * freeFlightOffset;
		velocity *= freeFlight_dampenVelocity;
		if (SettingsDelegate.invert_pitch)
		{
			thisTransform.Rotate(velocity.x * -1f, velocity.y, velocity.z, Space.Self);
		}
		else
		{
			thisTransform.Rotate(velocity.x, velocity.y, velocity.z, Space.Self);
		}
		return;
		IL_002c:
		goto IL_003d;
	}

	public void updateTrenchFlight()
	{
		if (turretMode || inTransition)
		{
			Vector3 position = thisTransform.position;
			float x = Mathf.Lerp(position.x, 0f, dTime * 1000f);
			Vector3 position2 = thisTransform.position;
			position2.x = x;
			Vector3 vector2 = thisTransform.position = position2;
			Vector3 position3 = thisTransform.position;
			float y = Mathf.Lerp(position3.y, 0f, dTime * 1000f);
			Vector3 position4 = thisTransform.position;
			position4.y = y;
			Vector3 vector4 = thisTransform.position = position4;
			thisTransform.rotation = Quaternion.Lerp(thisTransform.rotation, Quaternion.identity, dTime * 1000f);
			int num = 30;
			Vector3 localPosition = falconTransform.localPosition;
			localPosition.y = num;
			Vector3 vector6 = falconTransform.localPosition = localPosition;
			int num2 = 0;
			Vector3 localPosition2 = falconTransform.localPosition;
			localPosition2.x = num2;
			Vector3 vector8 = falconTransform.localPosition = localPosition2;
			int num3 = 650;
			Vector3 localPosition3 = falconTransform.localPosition;
			localPosition3.z = num3;
			Vector3 vector10 = falconTransform.localPosition = localPosition3;
			if (HanSoloGameManager.gameMode == HanSoloGameManager.GAME_MODE_TIES)
			{
				Vector3 localPosition4 = yWingContainerTransform.localPosition;
				float z = Mathf.Lerp(localPosition4.z, -103f, dTime * 1f);
				Vector3 localPosition5 = yWingContainerTransform.localPosition;
				localPosition5.z = z;
				Vector3 vector12 = yWingContainerTransform.localPosition = localPosition5;
			}
			else if (HanSoloGameManager.gameMode == HanSoloGameManager.GAME_MODE_SUBLEVEL_PAUSE || HanSoloGameManager.gameMode == HanSoloGameManager.GAME_MODE_CANNONS)
			{
				Vector3 localPosition6 = yWingContainerTransform.localPosition;
				float z2 = Mathf.Lerp(localPosition6.z, 250f, dTime * 1f);
				Vector3 localPosition7 = yWingContainerTransform.localPosition;
				localPosition7.z = z2;
				Vector3 vector14 = yWingContainerTransform.localPosition = localPosition7;
			}
			if ((bool)surfaceCannonTransform)
			{
				Vector3 position5 = falconTransform.position;
				float z3 = position5.z + surfaceCannonDistance;
				Vector3 position6 = surfaceCannonTransform.position;
				position6.z = z3;
				Vector3 vector16 = surfaceCannonTransform.position = position6;
			}
			return;
		}
		accelerator = getAcceleration();
		accelerator *= -1f;
		xBuffer = accelerator.x;
		checked
		{
			xAxis = (int)unchecked((!applyBrakes) ? (xBuffer * sensitivity) : (xBuffer * sensitivity * 1.25f));
			yAxis = (int)unchecked((!applyBrakes) ? (accelerator.y * (sensitivity * -1f)) : (accelerator.y * (sensitivity * -1f) * 1.25f));
		}
		xMove = (float)xAxis * xMoveSensitivity;
		yMove = (float)yAxis * yMoveSensitivity;
		if (euler.y > 16f && maxXAxis > 16f)
		{
			if (euler.y > 115f && GameEngine.GAME_STATE == GameEngine.GAME_STATE_IS_PLAYING)
			{
				LaserManager.exhaustPortBonus = LaserManager.torpedoShotDistance * 10f;
				GameEngine.getInstance().StartCoroutine_Auto(GameEngine.getInstance().handleMissionGameOver(didHitExhaustPort: true));
			}
			exhaustPortFollow = true;
			euler.y *= 1.075f;
		}
		else
		{
			exhaustPortFollow = false;
			euler.y = Mathf.Lerp(euler.y, Mathf.Clamp(euler.y - ((!SettingsDelegate.invert_pitch) ? xMove : (xMove * -1f)), 9.5f * -1f, maxXAxis), ySensitivity);
		}
		euler.x = Mathf.Lerp(euler.x, Mathf.Clamp(euler.x + yMove, -7f, 7f), xSensitivity);
		targetTransform.position = Vector3.Lerp(targetTransform.position, euler, sensitivity);
		Vector3 position7 = thisTransform.position;
		float z4 = position7.z + targetSensitivity;
		Vector3 position8 = targetTransform.position;
		position8.z = z4;
		Vector3 vector18 = targetTransform.position = position8;
		if ((bool)laserTowerTransform)
		{
			Vector3 position9 = thisTransform.position;
			float z5 = position9.z + 1000f;
			Vector3 position10 = laserTowerTransform.position;
			position10.z = z5;
			Vector3 vector20 = laserTowerTransform.position = position10;
		}
		if ((bool)surfaceCannonTransform)
		{
			Vector3 position11 = thisTransform.position;
			float z6 = position11.z + surfaceCannonDistance;
			Vector3 position12 = surfaceCannonTransform.position;
			position12.z = z6;
			Vector3 vector22 = surfaceCannonTransform.position = position12;
		}
		thisTransform.LookAt(targetTransform);
		if (cockpitView)
		{
			Quaternion localRotation = thisTransform.localRotation;
			float z7 = localRotation.y * -1f * 1.75f;
			Quaternion localRotation2 = thisTransform.localRotation;
			localRotation2.z = z7;
			Quaternion quaternion2 = thisTransform.localRotation = localRotation2;
		}
		else
		{
			Quaternion localRotation3 = thisTransform.localRotation;
			float z8 = localRotation3.y * 1.75f;
			Quaternion localRotation4 = thisTransform.localRotation;
			localRotation4.z = z8;
			Quaternion quaternion4 = thisTransform.localRotation = localRotation4;
		}
		velocity.x = euler.y * -1f;
		velocity.y = euler.x;
		ref Vector3 reference = ref velocity;
		Quaternion localRotation5 = thisTransform.localRotation;
		reference.z = localRotation5.z;
	}

	public void updateVelocity()
	{
		currentVelocity = rigidbody.velocity.magnitude / 0.325f;
		changeVelocity = currentVelocity;
		if (GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			currentVelocity = Mathf.Lerp(currentVelocity, forwardVelocity * 0.5f, 0.1f);
		}
		else if (!applyBrakes)
		{
			currentVelocity = Mathf.Lerp(currentVelocity, forwardVelocity, 0.09f);
		}
		else
		{
			currentVelocity = Mathf.Lerp(currentVelocity, brakeVelocity, 0.1f);
		}
		changeVelocity = currentVelocity - changeVelocity;
		forceVector = new Vector3(0f, 0f, changeVelocity * 0.325f);
		thisRigidbody.AddRelativeForce(forceVector, ForceMode.VelocityChange);
	}

	public void updateCamera()
	{
		if (inTransition)
		{
			return;
		}
		if (isDead)
		{
			if (GameLevels.currentLevel != GameLevels.HAN_SOLO && GameLevels.currentLevel != GameLevels.HAN_SOLO_ARCADE && GameLevels.currentLevel != GameLevels.ESCAPE)
			{
				int num = -500;
				Vector3 position = thisTransform.position;
				position.z = num;
				Vector3 vector2 = thisTransform.position = position;
			}
		}
		else if (cockpitView || turretMode)
		{
			if (turretMode)
			{
				accelerator = getAcceleration();
				accelerator *= -1f;
				tax = accelerator.x * lerpSensitivity;
				tay = accelerator.y * lerpSensitivity;
				xMove = tax * freeFlight_sensitivity;
				yMove = tay * (freeFlight_sensitivity * -1f);
				ref Vector3 reference = ref trans;
				Vector3 localEulerAngles = cameraTransform.localEulerAngles;
				reference.x = localEulerAngles.x;
				ref Vector3 reference2 = ref trans;
				Vector3 localEulerAngles2 = cameraTransform.localEulerAngles;
				reference2.y = localEulerAngles2.y;
				ref Vector3 reference3 = ref trans;
				Vector3 localEulerAngles3 = cameraTransform.localEulerAngles;
				reference3.z = localEulerAngles3.z;
				if (lastCannon == 0)
				{
					trans.x = Mathf.Lerp(trans.x, trans.x + xMove, dTime * (turretSensitivity * 0.35f));
					trans.x = Mathf.Clamp(trans.x, 300.9f, 359.9f);
					if (trans.x == 359.9f)
					{
						ScreenInfo.screenPosY = Mathf.Lerp(ScreenInfo.screenPosY, -1f, Time.time * ScreenInfo.getInstance().backToZeroSensitivity);
					}
					trans.y = Mathf.Lerp(trans.y, trans.y + yMove, dTime * (turretSensitivity * 2f));
				}
				else
				{
					trans.x = Mathf.Lerp(trans.x, trans.x + xMove, dTime * (turretSensitivity * 0.35f));
					if (ShipModes.shipMode == ShipModes.SHIP_XWING_FALCON)
					{
						trans.x = Mathf.Clamp(trans.x, 0f, 60.9f);
						if (trans.x == 0f)
						{
							ScreenInfo.screenPosY = Mathf.Lerp(ScreenInfo.screenPosY, 1f, Time.time * ScreenInfo.getInstance().backToZeroSensitivity);
						}
					}
					else
					{
						trans.x = Mathf.Clamp(trans.x, 0.9f, 60.9f);
					}
					trans.y = Mathf.Lerp(trans.y, trans.y + yMove, dTime * (turretSensitivity * 2f));
				}
				cameraTransform.localEulerAngles = trans;
			}
			else
			{
				if (ShipModes.shipMode == ShipModes.SHIP_FALCON)
				{
					return;
				}
				if (!cockpitCamera)
				{
					if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
					{
						cockpitCameraTransform = cameraTransform;
					}
					else
					{
						cockpitCamera = GameObject.Find("CockpitCamera").camera;
						cockpitCameraTransform = cockpitCamera.transform;
					}
				}
				cockpitCameraTransform.Rotate(velocity.x * cockpitJogVelocityOffset, velocity.y * cockpitJogVelocityOffset, velocity.z * cockpitJogVelocityOffset, Space.Self);
				Vector3 localEulerAngles4 = cockpitCameraTransform.localEulerAngles;
				if (localEulerAngles4.x < 180f)
				{
					Vector3 localEulerAngles5 = cockpitCameraTransform.localEulerAngles;
					float x = Mathf.Clamp(localEulerAngles5.x, 0f, cockpitJogLimit);
					Vector3 localEulerAngles6 = cockpitCameraTransform.localEulerAngles;
					localEulerAngles6.x = x;
					Vector3 vector4 = cockpitCameraTransform.localEulerAngles = localEulerAngles6;
				}
				else
				{
					Vector3 localEulerAngles7 = cockpitCameraTransform.localEulerAngles;
					float x2 = Mathf.Clamp(localEulerAngles7.x, 360f - cockpitJogLimit, 360f);
					Vector3 localEulerAngles8 = cockpitCameraTransform.localEulerAngles;
					localEulerAngles8.x = x2;
					Vector3 vector6 = cockpitCameraTransform.localEulerAngles = localEulerAngles8;
				}
				Vector3 localEulerAngles9 = cockpitCameraTransform.localEulerAngles;
				if (localEulerAngles9.y < 180f)
				{
					Vector3 localEulerAngles10 = cockpitCameraTransform.localEulerAngles;
					float y = Mathf.Clamp(localEulerAngles10.y, 0f, cockpitJogLimit);
					Vector3 localEulerAngles11 = cockpitCameraTransform.localEulerAngles;
					localEulerAngles11.y = y;
					Vector3 vector8 = cockpitCameraTransform.localEulerAngles = localEulerAngles11;
				}
				else
				{
					Vector3 localEulerAngles12 = cockpitCameraTransform.localEulerAngles;
					float y2 = Mathf.Clamp(localEulerAngles12.y, 360f - cockpitJogLimit, 360f);
					Vector3 localEulerAngles13 = cockpitCameraTransform.localEulerAngles;
					localEulerAngles13.y = y2;
					Vector3 vector10 = cockpitCameraTransform.localEulerAngles = localEulerAngles13;
				}
				Vector3 localEulerAngles14 = cockpitCameraTransform.localEulerAngles;
				if (localEulerAngles14.z < 180f)
				{
					Vector3 localEulerAngles15 = cockpitCameraTransform.localEulerAngles;
					float z = Mathf.Clamp(localEulerAngles15.z, 0f, cockpitJogLimit);
					Vector3 localEulerAngles16 = cockpitCameraTransform.localEulerAngles;
					localEulerAngles16.z = z;
					Vector3 vector12 = cockpitCameraTransform.localEulerAngles = localEulerAngles16;
				}
				else
				{
					Vector3 localEulerAngles17 = cockpitCameraTransform.localEulerAngles;
					float z2 = Mathf.Clamp(localEulerAngles17.z, 360f - cockpitJogLimit, 360f);
					Vector3 localEulerAngles18 = cockpitCameraTransform.localEulerAngles;
					localEulerAngles18.z = z2;
					Vector3 vector14 = cockpitCameraTransform.localEulerAngles = localEulerAngles18;
				}
				Vector3 localEulerAngles19 = cockpitCameraTransform.localEulerAngles;
				float x3 = Mathf.LerpAngle(localEulerAngles19.x, 0f, dTime * 1000f * freeFlightCameraSensitivity);
				Vector3 localEulerAngles20 = cockpitCameraTransform.localEulerAngles;
				localEulerAngles20.x = x3;
				Vector3 vector16 = cockpitCameraTransform.localEulerAngles = localEulerAngles20;
				Vector3 localEulerAngles21 = cockpitCameraTransform.localEulerAngles;
				float y3 = Mathf.LerpAngle(localEulerAngles21.y, 0f, dTime * 1000f * freeFlightCameraSensitivity);
				Vector3 localEulerAngles22 = cockpitCameraTransform.localEulerAngles;
				localEulerAngles22.y = y3;
				Vector3 vector18 = cockpitCameraTransform.localEulerAngles = localEulerAngles22;
				Vector3 localEulerAngles23 = cockpitCameraTransform.localEulerAngles;
				float z3 = Mathf.LerpAngle(localEulerAngles23.z, 0f, dTime * 1000f * freeFlightCameraSensitivity);
				Vector3 localEulerAngles24 = cockpitCameraTransform.localEulerAngles;
				localEulerAngles24.z = z3;
				Vector3 vector20 = cockpitCameraTransform.localEulerAngles = localEulerAngles24;
			}
		}
		else if (darthVaderView)
		{
			darthDif = thisTransform.position;
			if (applyBrakes)
			{
				Vector3 position2 = thisTransform.position;
				float z4 = position2.z - cameraDynamicDistance * 0.5f;
				Vector3 position3 = cameraTransform.position;
				position3.z = z4;
				Vector3 vector22 = cameraTransform.position = position3;
			}
			else
			{
				Vector3 position4 = thisTransform.position;
				float z5 = position4.z - cameraDynamicDistance;
				Vector3 position5 = cameraTransform.position;
				position5.z = z5;
				Vector3 vector24 = cameraTransform.position = position5;
			}
			Vector3 position6 = cameraTransform.position;
			float x4 = Mathf.Lerp(position6.x, darthDif.x, dTime * 1000f * darthPositionSensitivity.x);
			Vector3 position7 = cameraTransform.position;
			position7.x = x4;
			Vector3 vector26 = cameraTransform.position = position7;
			Vector3 position8 = cameraTransform.position;
			float y4 = Mathf.Lerp(position8.y, darthDif.y + cameraDynamicHeight, dTime * 1000f * darthPositionSensitivity.y);
			Vector3 position9 = cameraTransform.position;
			position9.y = y4;
			Vector3 vector28 = cameraTransform.position = position9;
			cameraTransform.LookAt(targetTransform);
		}
		else if (freeFlight || exhaustPortFollow)
		{
			cameraTransform.position = thisTransform.position;
			if (!rearView)
			{
				cameraTransform.rotation = Quaternion.Lerp(cameraTransform.rotation, thisTransform.rotation, dTime * 1000f * freeFlightCameraSensitivity);
			}
			else
			{
				thisTransform.Rotate(0f, 180f, 0f);
				rearViewRotation = thisTransform.rotation;
				thisTransform.Rotate(0f, 180f, 0f);
				cameraTransform.rotation = Quaternion.Lerp(cameraTransform.rotation, rearViewRotation, dTime * 1000f * (freeFlightCameraSensitivity * 0.15f));
			}
			if (applyBrakes)
			{
				dz = Mathf.Lerp(cameraDynamicDistance, cameraDynamicDistance * 0.5f, dTime * 1000f * 0.5f);
				cameraTransform.Translate(0f, cameraHeight, dz * -1f);
			}
			else
			{
				cameraTransform.Translate(0f, cameraHeight, cameraDynamicDistance * -1f);
			}
		}
		else
		{
			cameraTransform.position = thisTransform.position;
			Vector3 position10 = cameraTransform.position;
			float x5 = position10.x;
			Vector3 position11 = thisTransform.position;
			float x6 = Mathf.Lerp(x5, position11.x, dTime * 1000f * 0.0025f);
			Vector3 position12 = cameraTransform.position;
			position12.x = x6;
			Vector3 vector30 = cameraTransform.position = position12;
			if (applyBrakes)
			{
				dz = Mathf.Lerp(cameraDynamicDistance, cameraDynamicDistance * 0.5f, dTime * 1000f * 0.5f);
				cameraTransform.Translate(0f, cameraHeight, dz * -1f);
			}
			else
			{
				cameraTransform.Translate(0f, cameraHeight, cameraDynamicDistance * -1f);
			}
		}
		return;
		IL_0823:;
	}

	public void Main()
	{
	}
}
