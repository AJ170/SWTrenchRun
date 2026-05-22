using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class LaserManager : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class monitorCannons_0024358 : GenericGenerator<WaitForSeconds>
	{
		internal LaserManager _0024self_1356;

		public monitorCannons_0024358(LaserManager self_)
		{
			_0024self_1356 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1356);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class releaseLaserFire_0024359 : GenericGenerator<WaitForSeconds>
	{
		internal float _0024amt1359;

		public releaseLaserFire_0024359(float amt)
		{
			_0024amt1359 = amt;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024amt1359);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class increaseCannonHitCount_0024363 : GenericGenerator<WaitForSeconds>
	{
		internal Cannon _0024cannon1363;

		public increaseCannonHitCount_0024363(Cannon cannon)
		{
			_0024cannon1363 = cannon;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024cannon1363);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class increaseObstacleHitCount_0024364 : GenericGenerator<WaitForSeconds>
	{
		internal Obstacle _0024obstacle1365;

		public increaseObstacleHitCount_0024364(Obstacle obstacle)
		{
			_0024obstacle1365 = obstacle;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024obstacle1365);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class finalizeHitExhaustPort_0024366 : GenericGenerator<WaitForSeconds>
	{
		internal LaserManager _0024self_1361;

		public finalizeHitExhaustPort_0024366(LaserManager self_)
		{
			_0024self_1361 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1361);
		}
	}

	private static LaserManager instance;

	public static string MODE_XWING_LASERS = "xwingLasers";

	public static string MODE_FALCON_LASERS = "falconLasers";

	public static string MODE_TIE_LASERS = "tieLasers";

	public static string MODE_YWING_LASERS = "ywingLasers";

	public static string MODE_TORPEDOES = "torpedoes";

	public static string MODE_FALCON_CARGO_LASERS = "falconCargoLasers";

	public static string MODE = MODE_XWING_LASERS;

	public static float torpedoShotDistance;

	public static float exhaustPortBonus;

	public GameObject xwing;

	public ParticleEmitter xwing_0;

	public ParticleEmitter xwing_1;

	public ParticleEmitter xwing_2;

	public ParticleEmitter xwing_3;

	public GameObject blueTorpedo;

	public GameObject TL;

	public GameObject TR;

	public GameObject BL;

	public GameObject BR;

	public GameObject darthBL;

	public GameObject darthBR;

	public GameObject falconTL;

	public GameObject falconTR;

	public GameObject falconBL;

	public GameObject falconBR;

	public GameObject falconCargoL;

	public GameObject falconCargoR;

	public GameObject ywingTL;

	public GameObject ywingTR;

	public GameObject blueLaserL;

	public GameObject blueLaserR;

	public GameObject emitterLocationTL;

	public GameObject emitterLocationTR;

	public GameObject emitterLocationBL;

	public GameObject emitterLocationBR;

	public GameObject darthEmitterLocationBL;

	public GameObject darthEmitterLocationBR;

	public GameObject falconEmitterLocationTop;

	public GameObject falconEmitterLocationBottom;

	public GameObject falconCargoEmitterLocationBottom;

	public GameObject ywingEmitterLocationTL;

	public GameObject ywingEmitterLocationTR;

	public bool canFire;

	public Material greenMaterial;

	public Material redMaterial;

	public ParticleRenderer particleRenderer;

	private Transform emitterLocationTLTransform;

	private Transform emitterLocationTRTransform;

	private Transform emitterLocationBLTransform;

	private Transform emitterLocationBRTransform;

	private Transform darthEmitterLocationBLTransform;

	private Transform darthEmitterLocationBRTransform;

	private Transform falconEmitterLocationTopTransform;

	private Transform falconEmitterLocationBottomTransform;

	private Transform falconCargoEmitterLocationBottomTransform;

	private Transform ywingEmmitterLocationTLTransform;

	private Transform ywingEmmitterLocationTRTransform;

	private float emitterZ;

	private Transform emitterTransform;

	private LaserControl laserTL;

	private LaserControl laserBL;

	private LaserControl laserTR;

	private LaserControl laserBR;

	private LaserControl darthLaserBL;

	private LaserControl darthLaserBR;

	private LaserControl FalconLaserTL;

	private LaserControl FalconLaserTR;

	private LaserControl FalconLaserBL;

	private LaserControl FalconLaserBR;

	private LaserControl FalconCargoLaserL;

	private LaserControl FalconCargoLaserR;

	private LaserControl YWingLaserTL;

	private LaserControl YWingLaserTR;

	private Torpedo blueLaserLeft;

	private Torpedo blueLaserRight;

	private SoundEngine sfx;

	private ScoreManager sm;

	private XWingFlightControls xfc;

	private float vectorLength;

	private float vectorTorpedoLength;

	public int currentLaser;

	private Transform xwingTransform;

	private float waitAmt;

	private LaserControl fLaserL;

	private LaserControl fLaserR;

	private int falconShotCount;

	private RaycastHit rch;

	private bool hit;

	private int layerMask;

	private Vector3 pos;

	public LaserManager()
	{
		canFire = false;
		vectorLength = 40000f;
		vectorTorpedoLength = 100000f;
		currentLaser = 0;
		falconShotCount = 0;
		hit = false;
		layerMask = ((12 << 8) | (17 << 8) | (15 << 8));
	}

	public static LaserManager getInstance()
	{
		if (!instance)
		{
			instance = (LaserManager)UnityEngine.Object.FindObjectOfType(typeof(LaserManager));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active LaserManager script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void init()
	{
		laserTL = (LaserControl)TL.GetComponent("LaserControl");
		laserBL = (LaserControl)BL.GetComponent("LaserControl");
		laserTR = (LaserControl)TR.GetComponent("LaserControl");
		laserBR = (LaserControl)BR.GetComponent("LaserControl");
		darthLaserBL = (LaserControl)darthBL.GetComponent("LaserControl");
		darthLaserBR = (LaserControl)darthBR.GetComponent("LaserControl");
		FalconLaserTL = (LaserControl)falconTL.GetComponent("LaserControl");
		FalconLaserTR = (LaserControl)falconTR.GetComponent("LaserControl");
		FalconLaserBL = (LaserControl)falconBL.GetComponent("LaserControl");
		FalconLaserBR = (LaserControl)falconBR.GetComponent("LaserControl");
		emitterLocationTLTransform = emitterLocationTL.transform;
		emitterLocationTRTransform = emitterLocationTR.transform;
		emitterLocationBLTransform = emitterLocationBL.transform;
		emitterLocationBRTransform = emitterLocationBR.transform;
		darthEmitterLocationBLTransform = darthEmitterLocationBL.transform;
		darthEmitterLocationBRTransform = darthEmitterLocationBR.transform;
		falconEmitterLocationTopTransform = falconEmitterLocationTop.transform;
		falconEmitterLocationBottomTransform = falconEmitterLocationBottom.transform;
		if (GameLevels.currentLevel > GameLevels.ESCAPE)
		{
			YWingLaserTL = (LaserControl)ywingTL.GetComponent("LaserControl");
			YWingLaserTR = (LaserControl)ywingTR.GetComponent("LaserControl");
			ywingEmmitterLocationTLTransform = ywingEmitterLocationTL.transform;
			ywingEmmitterLocationTRTransform = ywingEmitterLocationTR.transform;
		}
		if (SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT_ARCADE || SettingsDelegate.gameLevel == GameLevels.TRENCH_RUN_ARCADE)
		{
			FalconCargoLaserL = (LaserControl)falconCargoL.GetComponent("LaserControl");
			FalconCargoLaserR = (LaserControl)falconCargoR.GetComponent("LaserControl");
			falconCargoEmitterLocationBottomTransform = falconCargoEmitterLocationBottom.transform;
		}
		if (SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT || SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			vectorLength = 1500f;
		}
		else
		{
			vectorLength = 40000f;
		}
		emitterZ = 12f;
		emitterTransform = xwing_0.transform;
		sfx = SoundEngine.getInstance();
		sm = ScoreManager.getInstance();
		xfc = XWingFlightControls.getInstance();
		StartCoroutine_Auto(monitorCannons());
	}

	public void updateLaserMode(string mode)
	{
		MODE = mode;
		string mODE = MODE;
		if (mODE == MODE_XWING_LASERS)
		{
			xwingTransform = XWingFlightControls.getInstance().transform;
		}
		else if (mODE == MODE_FALCON_LASERS)
		{
			particleRenderer = (ParticleRenderer)xwing_0.GetComponent("ParticleRenderer");
			if ((bool)particleRenderer)
			{
				particleRenderer.material = redMaterial;
			}
			if (SettingsDelegate.gameLevel == GameLevels.TRENCH_RUN_ARCADE)
			{
				xwingTransform = XWingFlightControls.getInstance().transform;
			}
			else
			{
				xwingTransform = XWingFlightControls.getInstance().mainCamera.transform;
			}
		}
		else if (mODE == MODE_FALCON_CARGO_LASERS)
		{
			particleRenderer = (ParticleRenderer)xwing_0.GetComponent("ParticleRenderer");
			xwingTransform = XWingFlightControls.getInstance().transform;
		}
		else if (mODE == MODE_TIE_LASERS)
		{
			particleRenderer = (ParticleRenderer)xwing_0.GetComponent("ParticleRenderer");
			if ((bool)particleRenderer)
			{
				particleRenderer.material = greenMaterial;
			}
			xwingTransform = XWingFlightControls.getInstance().transform;
		}
		else if (mODE == MODE_YWING_LASERS)
		{
			xwingTransform = XWingFlightControls.getInstance().transform;
		}
	}

	public void setCanFire(bool value)
	{
		if (value != canFire)
		{
			canFire = value;
		}
	}

	public IEnumerator monitorCannons()
	{
		return new monitorCannons_0024358(this).GetEnumerator();
	}

	private IEnumerator releaseLaserFire(float amt)
	{
		return new releaseLaserFire_0024359(amt).GetEnumerator();
	}

	public void fireNextCannon()
	{
		ScoreManager.getInstance().updateShotsFired();
		if (MODE != MODE_TORPEDOES)
		{
			sfx.playXwingLaserFire(currentLaser);
			if (MODE == MODE_XWING_LASERS)
			{
				switch (currentLaser)
				{
				case 0:
					laserTL.StartCoroutine_Auto(laserTL.showLaser());
					emitterTransform.localPosition = emitterLocationTLTransform.localPosition;
					break;
				case 1:
					laserBR.StartCoroutine_Auto(laserBR.showLaser());
					emitterTransform.localPosition = emitterLocationBRTransform.localPosition;
					break;
				case 2:
					laserBL.StartCoroutine_Auto(laserBL.showLaser());
					emitterTransform.localPosition = emitterLocationBLTransform.localPosition;
					break;
				case 3:
					laserTR.StartCoroutine_Auto(laserTR.showLaser());
					emitterTransform.localPosition = emitterLocationTRTransform.localPosition;
					break;
				}
			}
			if (MODE == MODE_FALCON_LASERS)
			{
				if (xfc.turretMode)
				{
					currentLaser = xfc.lastCannon;
				}
				switch (currentLaser)
				{
				case 0:
					fireFalconLasers(isTop: true);
					emitterTransform.localPosition = falconEmitterLocationTopTransform.localPosition;
					break;
				case 1:
					fireFalconLasers(isTop: false);
					emitterTransform.localPosition = falconEmitterLocationBottomTransform.localPosition;
					break;
				}
			}
			if (MODE == MODE_FALCON_CARGO_LASERS)
			{
				switch (currentLaser)
				{
				case 0:
					fireFalconLasers(isTop: true);
					falconCargoEmitterLocationBottomTransform.localEulerAngles = FalconCargoLaserL.transform.localEulerAngles;
					emitterTransform.localPosition = falconCargoEmitterLocationBottomTransform.localPosition;
					emitterTransform.localEulerAngles = falconCargoEmitterLocationBottomTransform.localEulerAngles;
					emitterTransform.Rotate(0f, 180f, 0f);
					break;
				case 1:
					fireFalconLasers(isTop: false);
					falconCargoEmitterLocationBottomTransform.localEulerAngles = FalconCargoLaserL.transform.localEulerAngles;
					emitterTransform.localPosition = falconCargoEmitterLocationBottomTransform.localPosition;
					emitterTransform.localEulerAngles = falconCargoEmitterLocationBottomTransform.localEulerAngles;
					emitterTransform.Rotate(0f, 180f, 0f);
					break;
				}
			}
			else if (MODE == MODE_TIE_LASERS)
			{
				switch (currentLaser)
				{
				case 0:
					darthLaserBL.StartCoroutine_Auto(darthLaserBL.showLaser());
					emitterTransform.localPosition = darthEmitterLocationBLTransform.localPosition;
					break;
				case 1:
					darthLaserBR.StartCoroutine_Auto(darthLaserBR.showLaser());
					emitterTransform.localPosition = darthEmitterLocationBRTransform.localPosition;
					break;
				}
			}
			else if (MODE == MODE_YWING_LASERS)
			{
				switch (currentLaser)
				{
				case 0:
					YWingLaserTL.StartCoroutine_Auto(YWingLaserTL.showLaser());
					emitterTransform.localPosition = ywingEmmitterLocationTLTransform.localPosition;
					break;
				case 1:
					YWingLaserTR.StartCoroutine_Auto(YWingLaserTR.showLaser());
					emitterTransform.localPosition = ywingEmmitterLocationTRTransform.localPosition;
					break;
				}
			}
			float z = emitterZ;
			Vector3 localPosition = emitterTransform.localPosition;
			localPosition.z = z;
			Vector3 vector2 = emitterTransform.localPosition = localPosition;
			if (MODE != MODE_FALCON_LASERS)
			{
				if (GameLevels.currentLevel != GameLevels.DOG_FIGHT && GameLevels.currentLevel != GameLevels.DOG_FIGHT_ARCADE && MODE != MODE_FALCON_CARGO_LASERS)
				{
					doLineCast();
				}
				xwing_0.Emit(1);
			}
			if (MODE == MODE_XWING_LASERS)
			{
				currentLaser = ((currentLaser != 3) ? checked(currentLaser + 1) : 0);
			}
			else if (xfc.turretMode)
			{
				currentLaser = xfc.lastCannon;
			}
			else
			{
				currentLaser = ((currentLaser != 1) ? 1 : 0);
			}
		}
		else
		{
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(blueTorpedo, xwing.transform.position, xwing.transform.rotation);
			GameObject gameObject2 = (GameObject)UnityEngine.Object.Instantiate(blueTorpedo, xwing.transform.position, xwing.transform.rotation);
			gameObject.transform.Translate(0.5f * -1f, -1f, 0f);
			gameObject2.transform.Translate(0.5f, -1f, 0f);
			blueLaserLeft = (Torpedo)gameObject.GetComponent("Torpedo");
			blueLaserRight = (Torpedo)gameObject2.GetComponent("Torpedo");
			blueLaserLeft.xwing = xwing;
			blueLaserRight.xwing = xwing;
			blueLaserLeft.fireLaser();
			blueLaserRight.fireLaser();
			sfx.playProtonTorpedoes();
			doLineCast();
		}
	}

	private void fireFalconLasers(bool isTop)
	{
		if (MODE == MODE_FALCON_LASERS)
		{
			if (isTop)
			{
				fLaserL = FalconLaserTL;
				fLaserR = FalconLaserTR;
			}
			else
			{
				fLaserL = FalconLaserBL;
				fLaserR = FalconLaserBR;
			}
		}
		else if (MODE == MODE_FALCON_CARGO_LASERS)
		{
			fLaserL = FalconCargoLaserL;
			fLaserR = FalconCargoLaserR;
		}
		if (falconShotCount % 2 != 0)
		{
			fLaserL.StartCoroutine_Auto(fLaserL.showLaser());
		}
		else
		{
			fLaserR.StartCoroutine_Auto(fLaserR.showLaser());
		}
		if (GameLevels.currentLevel == GameLevels.TRENCH_RUN_ARCADE || GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE || GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			doLineCast();
		}
		else if (MODE != MODE_FALCON_CARGO_LASERS)
		{
			xwing_0.Emit(1);
		}
		checked
		{
			falconShotCount++;
		}
	}

	private void doLineCast()
	{
		if (MODE != MODE_TORPEDOES)
		{
			pos = xwingTransform.TransformPoint(new Vector3(0f, 0f, vectorLength));
			if (xfc.turretMode)
			{
				hit = Physics.Linecast(xwingTransform.TransformPoint(new Vector3(0f, 0f, 1f)), pos, out rch);
			}
			else if (MODE == MODE_FALCON_CARGO_LASERS)
			{
				hit = Physics.Linecast(xwingTransform.TransformPoint(new Vector3(0f, 0f, 1000f)), pos, out rch);
			}
			else
			{
				hit = Physics.Linecast(xwingTransform.TransformPoint(new Vector3(0f, 0f, 1000f)), pos, out rch);
			}
		}
		else
		{
			pos = xwingTransform.TransformPoint(new Vector3(0f, 0f, vectorTorpedoLength));
			hit = Physics.Linecast(xwingTransform.TransformPoint(new Vector3(0f, 0f, 1000f)), pos, out rch);
		}
		if (!hit)
		{
			return;
		}
		string name = rch.collider.gameObject.name;
		UnityEngine.Debug.Log("==============================LASER HIT:" + rch.collider.gameObject.name);
		string a = name;
		if (a == "ExhaustPortTraditional")
		{
			handleExhaustPortHit();
		}
		else if (a == "CannonsContainer")
		{
			sm.updateShotsHit();
			StartCoroutine_Auto(increaseCannonHitCount(rch.collider.gameObject.GetComponent("Cannon") as Cannon));
		}
		else if (a == "Obstacle_2(Clone)")
		{
			sm.updateShotsHit();
			StartCoroutine_Auto(increaseObstacleHitCount(rch.collider.gameObject.GetComponent("Obstacle") as Obstacle));
		}
		else if (name.IndexOf("tieFighter") > -1)
		{
			sm.updateShotsHit();
			increaseTiFighterHitCount(rch.collider.gameObject.GetComponent("TieFighter") as TieFighter);
		}
		else if (name.ToLower().IndexOf("y-wing") != 0)
		{
			YWing yWing = rch.collider.gameObject.GetComponent("YWing") as YWing;
			if ((bool)yWing)
			{
				increaseYWingHitCount(yWing);
			}
		}
	}

	public void demoExhaustPortHit()
	{
	}

	private void handleExhaustPortHit()
	{
		if (!ExhaustPort.didHitExhaustPort)
		{
			UIManager.getInstance().StartCoroutine_Auto(UIManager.getInstance().showExhaustPortTip());
			ExhaustPort.didHitExhaustPort = true;
			XWingFlightControls.getInstance().maxXAxis = 1000f;
			XWingFlightControls.getInstance().xMoveSensitivity = XWingFlightControls.getInstance().xMoveSensitivity * 1.5f;
			Vector3 position = ExhaustPortManager.getInstance().transform.position;
			float z = position.z;
			Vector3 position2 = XWingFlightControls.getInstance().transform.position;
			torpedoShotDistance = z - position2.z;
			StartCoroutine_Auto(finalizeHitExhaustPort());
		}
	}

	private IEnumerator finalizeHitExhaustPort()
	{
		return new finalizeHitExhaustPort_0024366(this).GetEnumerator();
	}

	private void increaseYWingHitCount(YWing ywing)
	{
		ywing.updateHitCount();
		if (YWingManager.getInstance().ywings.length == 0)
		{
			GameEngine.getInstance().StartCoroutine_Auto(GameEngine.getInstance().handleMissionGameOver(didHitExhaustPort: false));
		}
	}

	private void increaseTiFighterHitCount(TieFighter tie)
	{
		tie.updateHitCount();
	}

	private IEnumerator increaseCannonHitCount(Cannon cannon)
	{
		return new increaseCannonHitCount_0024363(cannon).GetEnumerator();
	}

	private IEnumerator increaseObstacleHitCount(Obstacle obstacle)
	{
		return new increaseObstacleHitCount_0024364(obstacle).GetEnumerator();
	}

	public void Main()
	{
	}
}
