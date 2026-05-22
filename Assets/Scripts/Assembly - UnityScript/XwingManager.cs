using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class XwingManager : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class monitorShieldPowerUp_0024217 : GenericGenerator<WaitForSeconds>
	{
		internal XwingManager _0024self_1436;

		public monitorShieldPowerUp_0024217(XwingManager self_)
		{
			_0024self_1436 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1436);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class returnFieldOfView_0024343 : GenericGenerator<WaitForSeconds>
	{
		internal XwingManager _0024self_1442;

		public returnFieldOfView_0024343(XwingManager self_)
		{
			_0024self_1442 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1442);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class expandFieldOfView_0024344 : GenericGenerator<WaitForSeconds>
	{
		internal XwingManager _0024self_1440;

		public expandFieldOfView_0024344(XwingManager self_)
		{
			_0024self_1440 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1440);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class depleteForcePower_0024345 : GenericGenerator<WaitForSeconds>
	{
		internal XwingManager _0024self_1444;

		public depleteForcePower_0024345(XwingManager self_)
		{
			_0024self_1444 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1444);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class setForcePowerOn_0024346 : GenericGenerator<WaitForSeconds>
	{
		internal XwingManager _0024self_1438;

		public setForcePowerOn_0024346(XwingManager self_)
		{
			_0024self_1438 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1438);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class updateForcePower_0024347 : GenericGenerator<WaitForSeconds>
	{
		internal XwingManager _0024self_1446;

		public updateForcePower_0024347(XwingManager self_)
		{
			_0024self_1446 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1446);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class comeToLifeDogFightStyle_0024351 : GenericGenerator<WaitForSeconds>
	{
		internal XwingManager _0024self_1474;

		public comeToLifeDogFightStyle_0024351(XwingManager self_)
		{
			_0024self_1474 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1474);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class dieDogFightStyle_0024352 : GenericGenerator<WaitForSeconds>
	{
		internal XwingManager _0024self_1451;

		public dieDogFightStyle_0024352(XwingManager self_)
		{
			_0024self_1451 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1451);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class comeToLife_0024354 : GenericGenerator<WaitForSeconds>
	{
		internal XwingManager _0024self_1476;

		public comeToLife_0024354(XwingManager self_)
		{
			_0024self_1476 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1476);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class die_0024355 : GenericGenerator<WaitForSeconds>
	{
		internal XwingManager _0024self_1471;

		public die_0024355(XwingManager self_)
		{
			_0024self_1471 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1471);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class checkShields_0024356 : GenericGenerator<WaitForSeconds>
	{
		internal XwingManager _0024self_1448;

		public checkShields_0024356(XwingManager self_)
		{
			_0024self_1448 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1448);
		}
	}

	private static XwingManager instance;

	public int xwingLives;

	public int shieldHits;

	public Camera cam;

	public bool debugMode;

	public float forcePower;

	public bool applyForcePower;

	public float slowestSpeed;

	private GameObject explosionLarge;

	private Transform thisTransform;

	public GameObject lastCollider;

	private AnimatedForce af;

	private float targetFOV;

	private float alternateFOV;

	private XWingFlightControls xfc;

	private SoundEngine se;

	private float rechargeRate;

	public float depleteAmt;

	private bool canTakeHits;

	private bool didCollide;

	public float colliderSize;

	public bool doCollisionCheck;

	public bool isDead;

	public bool canR2Yeow;

	private GameObject explosionSmall;

	private bool canComeBackToLife;

	public XwingManager()
	{
		xwingLives = 3;
		shieldHits = 5;
		debugMode = false;
		forcePower = 1f;
		applyForcePower = false;
		slowestSpeed = 0.7f;
		targetFOV = 0f;
		alternateFOV = 0f;
		rechargeRate = 10f;
		canTakeHits = true;
		didCollide = false;
		colliderSize = 0.5f;
		doCollisionCheck = true;
		isDead = false;
		canR2Yeow = true;
		canComeBackToLife = true;
	}

	public static XwingManager getInstance()
	{
		if (!instance)
		{
			instance = (XwingManager)UnityEngine.Object.FindObjectOfType(typeof(XwingManager));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active XwingManager script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void init()
	{
		thisTransform = transform;
		canTakeHits = true;
		af = AnimatedForce.getInstance();
		xwingLives = XWingSettings.getInstance().livesCount;
		shieldHits = XWingSettings.getInstance().shieldHitCount;
		xfc = XWingFlightControls.getInstance();
		se = SoundEngine.getInstance();
		StartCoroutine_Auto(monitorShieldPowerUp());
	}

	public IEnumerator monitorShieldPowerUp()
	{
		return new monitorShieldPowerUp_0024217(this).GetEnumerator();
	}

	public void setFOVs()
	{
		targetFOV = XWingSettings.getInstance().getFieldOfView();
		alternateFOV = targetFOV - 10f;
	}

	public void switchBrakes(bool value)
	{
		if (applyForcePower == value && value)
		{
			return;
		}
		setFOVs();
		if (value)
		{
			if (!(forcePower < 0.2f))
			{
				applyForcePower = true;
				StartCoroutine_Auto(setForcePowerOn());
				SoundEngine.getInstance().playHeartBeat();
			}
		}
		else
		{
			setForcePowerOff();
			applyForcePower = false;
			StartCoroutine_Auto(updateForcePower());
			SoundEngine.getInstance().stopHeartBeat();
		}
	}

	public IEnumerator setForcePowerOn()
	{
		return new setForcePowerOn_0024346(this).GetEnumerator();
	}

	public void switchLevels()
	{
		switchBrakes(value: false);
		forcePower = 1f;
		SoundEngine.getInstance().stopHeartBeat();
	}

	public void setForcePowerOff()
	{
		if ((bool)af)
		{
			Time.timeScale = 1f;
			XWingFlightControls.getInstance().forwardVelocity = XWingSettings.getInstance().maxSpeed;
			SoundEngine.getInstance().setAudioSpeed(1f);
			af.forcePower = 0f;
			af.hideForce();
			XWingFlightControls.getInstance().switchBrakes(value: false);
			if ((bool)TieFlightManager.getInstance())
			{
				TieFlightManager.getInstance().applyBrakes(value: false);
			}
			StartCoroutine_Auto(returnFieldOfView());
		}
	}

	private IEnumerator expandFieldOfView()
	{
		return new expandFieldOfView_0024344(this).GetEnumerator();
	}

	private IEnumerator returnFieldOfView()
	{
		return new returnFieldOfView_0024343(this).GetEnumerator();
	}

	private IEnumerator depleteForcePower()
	{
		return new depleteForcePower_0024345(this).GetEnumerator();
	}

	private void setDepleteAmt()
	{
		if (SettingsDelegate.gameLevel < GameLevels.EXHAUST_PORT)
		{
			int difficulty = SettingsDelegate.difficulty;
			if (difficulty == DifficultySettings.EASY)
			{
				depleteAmt = 0.0025f;
			}
			else if (difficulty == DifficultySettings.MEDIUM)
			{
				depleteAmt = 0.0035f;
			}
			else if (difficulty == DifficultySettings.HARD)
			{
				depleteAmt = 0.005f;
			}
			else if (difficulty == DifficultySettings.JEDI)
			{
				depleteAmt = 0.0075f;
			}
		}
		else
		{
			float num = default(float);
			if (SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT_ARCADE)
			{
				num = DogFightArcadeSettings.getInstance().getCurrentDogFightArcadeSubLevel();
			}
			else
			{
				if (SettingsDelegate.gameLevel != GameLevels.TRENCH_RUN_ARCADE && SettingsDelegate.gameLevel != GameLevels.HAN_SOLO_ARCADE)
				{
					depleteAmt = 0.0025f;
					return;
				}
				num = TrenchRunArcadeSettings.getInstance().getCurrentTrenchRunArcadeSubLevel();
			}
			if (num < 5f)
			{
				depleteAmt = 0.0025f;
			}
			else if (!(num < 5f) && num < 10f)
			{
				depleteAmt = 0.0035f;
			}
			else if (!(num < 10f) && num < 15f)
			{
				depleteAmt = 0.005f;
			}
			else if (!(num < 15f))
			{
				depleteAmt = 0.0075f;
			}
		}
		UnityEngine.Debug.Log("========================FORCE POWER, depleteAmt: " + depleteAmt);
	}

	private IEnumerator updateForcePower()
	{
		return new updateForcePower_0024347(this).GetEnumerator();
	}

	public void OnParticleCollision(GameObject obj)
	{
		checked
		{
			if (!xfc.isDead && !debugMode && canTakeHits)
			{
				shieldHits--;
				UnityEngine.Debug.Log("\t\t\t\t### SHIELD HIT: " + shieldHits);
				StartCoroutine_Auto(checkShields());
			}
		}
	}

	public void OnTriggerEnter(Collider other)
	{
		UnityEngine.Debug.Log("============== XWING OnTriggerEnter: " + GetComponentInChildren(typeof(Collider)).gameObject.name);
		if (GameLevels.currentLevel != GameLevels.HAN_SOLO && GameLevels.currentLevel != GameLevels.HAN_SOLO_ARCADE && GameLevels.currentLevel != GameLevels.ESCAPE && !xfc.isDead && !(other == lastCollider) && !debugMode && canTakeHits && !(GameEngine.GAME_STATE != GameEngine.GAME_STATE_IS_PLAYING) && (other.gameObject.name.ToLower().IndexOf("obstacle") > -1 || other.gameObject.name.ToLower().IndexOf("cannonscontainer") > -1 || other.gameObject.name.ToLower().IndexOf("tiefighter") > -1) && ((GameLevels.currentLevel != GameLevels.DOG_FIGHT_ARCADE && GameLevels.currentLevel != GameLevels.DOG_FIGHT && GameLevels.currentLevel != GameLevels.ESCAPE) || TieFlightManager.getInstance().darthStillAlive || other.gameObject.name.ToLower().IndexOf("tieFighter_darth") <= -1))
		{
			lastCollider = other.gameObject;
			if (GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE || GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.ESCAPE)
			{
				StartCoroutine_Auto(dieDogFightStyle());
			}
			else
			{
				StartCoroutine_Auto(die());
			}
		}
	}

	public void OnCollisionEnter(Collision collisionInfo)
	{
		UnityEngine.Debug.Log("------------------------- ON COLLISION ENTER WITH XWING: " + collisionInfo.gameObject.name);
	}

	public void registerShieldHit()
	{
		checked
		{
			if (!xfc.isDead && !debugMode && canTakeHits)
			{
				shieldHits--;
				se.playXwingShieldFlak();
				UnityEngine.Debug.Log("\t\t\t\t### SHIELD HIT SURFACE CANNON: " + shieldHits);
				StartCoroutine_Auto(checkShields());
			}
		}
	}

	private IEnumerator checkShields()
	{
		return new checkShields_0024356(this).GetEnumerator();
	}

	private void playSmallExplosion()
	{
		explosionSmall = ExplosionManager.getInstance().getExplosion();
		if (GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			explosionSmall.transform.position = xfc.mainCamera.transform.position;
		}
		else
		{
			explosionSmall.transform.position = thisTransform.position;
		}
		if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE || GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			explosionSmall.transform.rotation = thisTransform.rotation;
		}
		else
		{
			explosionSmall.transform.rotation = xfc.mainCamera.transform.rotation;
		}
		explosionSmall.transform.Rotate(0f, 180f, 0f);
		if (xfc.turretMode)
		{
			explosionSmall.transform.Translate(0f, 0f, -4f);
		}
		if (xfc.cockpitView && !xfc.turretMode)
		{
			explosionSmall.transform.Translate(0f, 0f, -10f);
		}
		else
		{
			explosionSmall.transform.Translate(0f, 0f, -5f);
		}
		explosionSmall.transform.localScale = explosionSmall.transform.localScale * 1.5f;
		(explosionSmall.GetComponent("BitmapExplosion_0") as BitmapExplosion_0).animate();
	}

	public IEnumerator dieDogFightStyle()
	{
		return new dieDogFightStyle_0024352(this).GetEnumerator();
	}

	public void dieFromBackWall()
	{
		canComeBackToLife = true;
		StartCoroutine_Auto(die());
	}

	public IEnumerator die()
	{
		return new die_0024355(this).GetEnumerator();
	}

	public IEnumerator comeToLifeDogFightStyle()
	{
		return new comeToLifeDogFightStyle_0024351(this).GetEnumerator();
	}

	public IEnumerator comeToLife()
	{
		return new comeToLife_0024354(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
