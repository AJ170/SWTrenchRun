using Boo.Lang;
using Boo.Lang.Runtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class TieFighter : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class fadeOutEngines_0024333 : GenericGenerator<WaitForSeconds>
	{
		internal TieFighter _0024self_1288;

		public fadeOutEngines_0024333(TieFighter self_)
		{
			_0024self_1288 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1288);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class doNextTargetWait_0024435 : GenericGenerator<WaitForSeconds>
	{
		internal TieFighter _0024self_1278;

		public doNextTargetWait_0024435(TieFighter self_)
		{
			_0024self_1278 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1278);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class finalizeInit_0024436 : GenericGenerator<WaitForSeconds>
	{
		internal TieFighter _0024self_1276;

		public finalizeInit_0024436(TieFighter self_)
		{
			_0024self_1276 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1276);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class setXwingTarget_0024437 : GenericGenerator<WaitForSeconds>
	{
		internal bool _0024value1281;

		internal TieFighter _0024self_1282;

		public setXwingTarget_0024437(bool value, TieFighter self_)
		{
			_0024value1281 = value;
			_0024self_1282 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024value1281, _0024self_1282);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class fireLasers_0024440 : GenericGenerator<WaitForSeconds>
	{
		internal TieFighter _0024self_1284;

		public fireLasers_0024440(TieFighter self_)
		{
			_0024self_1284 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1284);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class fadeInEngines_0024441 : GenericGenerator<WaitForSeconds>
	{
		internal AudioSource _0024source1286;

		public fadeInEngines_0024441(AudioSource source)
		{
			_0024source1286 = source;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024source1286);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class finalizeDarthDestruction_0024442 : GenericGenerator<WaitForSeconds>
	{
		internal TieFighter _0024self_1291;

		public finalizeDarthDestruction_0024442(TieFighter self_)
		{
			_0024self_1291 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1291);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class finalizeDestruction_0024443 : GenericGenerator<WaitForSeconds>
	{
		internal TieFighter _0024self_1297;

		public finalizeDestruction_0024443(TieFighter self_)
		{
			_0024self_1297 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1297);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class finalizeHanSoloFlyAwayTieDestruction_0024444 : GenericGenerator<WaitForSeconds>
	{
		internal TieFighter _0024self_1294;

		public finalizeHanSoloFlyAwayTieDestruction_0024444(TieFighter self_)
		{
			_0024self_1294 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1294);
		}
	}

	public bool isDarthVader;

	public float sensitivity;

	public float xwingTargetSensitivity;

	public float minDistance;

	public float tieFighterSpeed;

	public int hitsToDestroy;

	public GUIQuadObjDynamic gqoTarget;

	public GUIQuadObjDynamic gqoLocationArrow;

	public ParticleEmitter leftCannon;

	public ParticleEmitter rightCannon;

	public GameObject tiePrefab;

	public GameObject ywingPrefab;

	public Material yellowMaterial;

	public Camera mainCamera;

	public bool isChasingXwing;

	public float targetTieFighterAngle;

	public float tieFiringAngle;

	public AudioSource tieLaserSound;

	public AudioSource explosion_1;

	public AudioSource tieEngine;

	public bool isInView;

	public bool chaseYWing;

	public GameObject helmet;

	public bool isDead;

	public GameObject xwCannonTL;

	public GameObject xwCannonTR;

	public GameObject xwCannonBL;

	public GameObject xwCannonBR;

	private GameObject explosionLarge;

	private GameObject explosionSmall;

	private UnityScript.Lang.Array targets;

	private int currentTargetIndex;

	public GameObject currentTarget;

	private Transform currentTargetTransform;

	private bool canChangeTarget;

	private Quaternion rotationVector;

	private int hitCount;

	private Rigidbody thisRigidbody;

	private Transform thisTransform;

	private GameObject xwing;

	private Transform xwingTransform;

	private float actualSensitivity;

	private float xwingMaxSpeed;

	public float tieFighterMaxSpeed;

	private bool canTargetXwing;

	private SettingsManager sm;

	private XwingManager xm;

	private Vector2 targetRange;

	private bool isDarthHurling;

	private Transform darthTieFighter_parent_transform;

	private DogFightArcadeSettings dfas;

	private XWingFlightControls xfc;

	private GameObject falcon;

	private Transform falconTransform;

	private bool isXwing;

	private bool isYwing;

	private int rollInCount;

	private float highestTargetDistance;

	private float tempHighCheck;

	private GameObject returnTarget;

	private Vector3 tempRotTest;

	private float tempAngle;

	private float highestAngle;

	private Vector3 relativePos;

	public float distanceToFalcon;

	private float bufferDistance;

	private Vector3 targetRotation;

	public float tieAngle;

	private bool canFireLasers;

	private int shotCount;

	private YWing yWing;

	private int xwingFireCount;

	private Quaternion rotQ;

	private float actualSpeed;

	private float falconDif;

	private int finalDistance;

	private float falconSpeedRamp;

	public int targetChaseDif;

	private GameObject gOLarge;

	private GameObject gOSmall;

	public bool isFlyingAway;

	private int darthHurlTime;

	public TieFighter()
	{
		isDarthVader = false;
		sensitivity = 0.5f;
		xwingTargetSensitivity = 0.7f;
		minDistance = 10f;
		tieFighterSpeed = 1400f;
		hitsToDestroy = 3;
		isChasingXwing = false;
		targetTieFighterAngle = 30f;
		isInView = false;
		chaseYWing = false;
		isDead = false;
		currentTargetIndex = 0;
		canChangeTarget = true;
		hitCount = 0;
		canTargetXwing = false;
		targetRange = Vector2.zero;
		isDarthHurling = false;
		isXwing = false;
		isYwing = false;
		rollInCount = 0;
		bufferDistance = 175f;
		canFireLasers = true;
		shotCount = 0;
		xwingFireCount = 0;
		finalDistance = 30;
		falconSpeedRamp = 1.75f;
		targetChaseDif = 30;
		isFlyingAway = false;
		darthHurlTime = 5;
	}

	public void init()
	{
		if (GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			xwing = XWingFlightControls.getInstance().falconPrefab.transform.gameObject;
		}
		else
		{
			xwing = XWingFlightControls.getInstance().transform.gameObject;
		}
		isDead = false;
		xwingTransform = xwing.transform;
		xwingMaxSpeed = XWingSettings.getInstance().maxSpeed;
		xfc = XWingFlightControls.getInstance();
		dfas = DogFightArcadeSettings.getInstance();
		sm = SettingsManager.getInstance();
		xm = XwingManager.getInstance();
		tieFighterMaxSpeed = sm.dogFightLevelSettings.tieFighterSpeed;
		hitsToDestroy = ((!isDarthVader) ? sm.dogFightLevelSettings.tieFighterNumberOfHitsToKill : 10);
		sensitivity = ((!isDarthVader) ? sm.dogFightLevelSettings.tieFighterSensitivity : (sm.dogFightLevelSettings.tieFighterSensitivity * 1.15f));
		targetTieFighterAngle = sm.dogFightLevelSettings.tieFighterTargetingAngle;
		tieFiringAngle = sm.dogFightLevelSettings.tieFiringAngle;
		xwingTargetSensitivity = sm.dogFightLevelSettings.tieFighterAggressiveness;
		targetRange = SettingsManager.getInstance().dogFightLevelSettings.nextTieFighterTargetRange;
		if (GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			sensitivity *= 2.75f;
			tieFiringAngle = 10f;
		}
		else if (GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			falcon = xfc.falconPrefab;
			falconTransform = falcon.transform;
			tieFiringAngle = 5f;
			sensitivity *= 6f;
			sensitivity = Mathf.Max(sensitivity, 1.75f);
		}
		setupPrefabs();
		mainCamera = TieFlightManager.getInstance().mainCamera;
		thisTransform = transform;
		thisRigidbody = rigidbody;
		if (isDarthVader)
		{
			darthTieFighter_parent_transform = (GameObject.Find("DarthTieFighter_parent") as GameObject).transform;
		}
		setRollInCount();
		updateSensitivity();
		setTargets();
		if (isDarthVader)
		{
			targetRange *= 0.25f;
			currentTarget = xwing;
			currentTargetTransform = currentTarget.transform;
			updateRotationVector();
			StartCoroutine_Auto(doNextTargetWait());
		}
		else
		{
			getNextTarget();
		}
		if (GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			StartCoroutine_Auto(doNextTargetWait());
			canFireLasers = true;
			canTargetXwing = true;
		}
		else
		{
			StartCoroutine_Auto(finalizeInit());
		}
		playEngines();
	}

	private void setupPrefabs()
	{
		if (GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			if (ShipModes.shipMode == ShipModes.SHIP_TIE_FIGHTER || ShipModes.shipMode == ShipModes.SHIP_DARTH_TIE)
			{
				if ((bool)tiePrefab)
				{
					UnityEngine.Object.Destroy(tiePrefab);
				}
				if (isDarthVader)
				{
					isXwing = true;
					tieLaserSound.clip = (AudioClip)Resources.Load("sfx/X-Wing Laser Fire_0");
				}
				else
				{
					isYwing = true;
					tieLaserSound.clip = (AudioClip)Resources.Load("sfx/YWingLaser");
				}
				tieEngine.clip = (AudioClip)Resources.Load("sfx/xwing_engines_loop_0");
				explosion_1.clip = (AudioClip)Resources.Load("sfx/XWingExplosion_0");
				ParticleRenderer particleRenderer = (ParticleRenderer)leftCannon.gameObject.GetComponent("ParticleRenderer");
				if ((bool)particleRenderer)
				{
					particleRenderer.material = yellowMaterial;
				}
				if ((bool)rightCannon)
				{
					particleRenderer = (ParticleRenderer)rightCannon.gameObject.GetComponent("ParticleRenderer");
					if ((bool)particleRenderer)
					{
						particleRenderer.material = yellowMaterial;
					}
				}
			}
			else if ((bool)ywingPrefab)
			{
				UnityEngine.Object.Destroy(ywingPrefab);
			}
		}
		else if ((bool)ywingPrefab)
		{
			UnityEngine.Object.Destroy(ywingPrefab);
		}
	}

	private IEnumerator finalizeInit()
	{
		return new finalizeInit_0024436(this).GetEnumerator();
	}

	private void setRollInCount()
	{
		if (SettingsDelegate.gameLevel <= GameLevels.EXHAUST_PORT)
		{
			int difficulty = SettingsDelegate.difficulty;
			if (difficulty == DifficultySettings.EASY)
			{
				rollInCount = 7;
			}
			else if (difficulty == DifficultySettings.MEDIUM)
			{
				rollInCount = 5;
			}
			else if (difficulty == DifficultySettings.HARD)
			{
				rollInCount = 4;
			}
			else if (difficulty == DifficultySettings.JEDI)
			{
				rollInCount = 3;
			}
		}
		else if (dfas != null)
		{
			if (!(dfas.currentXwingSpeed > dfas.startingXwingSpeed * 1.5f))
			{
				rollInCount = 7;
			}
			else if (!(dfas.currentXwingSpeed > dfas.startingXwingSpeed * 2f))
			{
				rollInCount = 5;
			}
			else if (dfas.currentXwingSpeed < dfas.startingXwingSpeed * 2.5f)
			{
				rollInCount = 4;
			}
			else if (dfas.currentXwingSpeed < dfas.startingXwingSpeed * 3f)
			{
				rollInCount = 3;
			}
		}
		else
		{
			rollInCount = 3;
		}
		checked
		{
			if (SettingsManager.getInstance().controlTips)
			{
				rollInCount += 3;
			}
			UnityEngine.Debug.Log("========================TieFighter, rollInCount: " + rollInCount);
		}
	}

	public void setTargets()
	{
		int count = UnityEngine.Random.Range(8, 10);
		targets = TieFlightManager.getInstance().getTargets(count);
	}

	private void getNextTarget()
	{
		if (!isDarthHurling && !chaseYWing && !isFlyingAway)
		{
			if (GameLevels.currentLevel == GameLevels.ESCAPE)
			{
				currentTarget = getHighestAngleTarget();
			}
			else
			{
				currentTarget = (GameObject)RuntimeServices.Coerce(targets[currentTargetIndex], typeof(GameObject));
				currentTargetIndex = checked((currentTargetIndex != targets.length - 1) ? (currentTargetIndex + 1) : 0);
			}
			currentTargetTransform = currentTarget.transform;
			if (currentTarget == xwing)
			{
				StartCoroutine_Auto(setXwingTarget(value: true));
			}
			else
			{
				StartCoroutine_Auto(setXwingTarget(value: false));
			}
			updateRotationVector();
			StartCoroutine_Auto(doNextTargetWait());
		}
	}

	private IEnumerator doNextTargetWait()
	{
		return new doNextTargetWait_0024435(this).GetEnumerator();
	}

	private GameObject getFarthestTarget()
	{
		highestTargetDistance = 0f;
		returnTarget = null;
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(targets);
		while (enumerator.MoveNext())
		{
			GameObject gameObject = (GameObject)RuntimeServices.Coerce(enumerator.Current, typeof(GameObject));
			tempHighCheck = Vector3.Distance(thisTransform.position, gameObject.transform.position);
			UnityRuntimeServices.Update(enumerator, gameObject);
			if (tempHighCheck > highestTargetDistance)
			{
				returnTarget = gameObject;
				UnityRuntimeServices.Update(enumerator, gameObject);
				highestTargetDistance = tempHighCheck;
			}
		}
		return returnTarget;
	}

	private GameObject getHighestAngleTarget()
	{
		highestAngle = 0f;
		returnTarget = null;
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(targets);
		while (enumerator.MoveNext())
		{
			GameObject gameObject = (GameObject)RuntimeServices.Coerce(enumerator.Current, typeof(GameObject));
			tempRotTest = gameObject.transform.position - thisTransform.position;
			UnityRuntimeServices.Update(enumerator, gameObject);
			tempAngle = Vector3.Angle(thisTransform.forward, tempRotTest);
			if (tempAngle > highestAngle)
			{
				returnTarget = gameObject;
				UnityRuntimeServices.Update(enumerator, gameObject);
				highestAngle = tempAngle;
			}
		}
		return returnTarget;
	}

	public void setYWingTarget(YWing ywing)
	{
		currentTarget = ywing.gameObject;
		currentTargetTransform = currentTarget.transform;
		tieFiringAngle = 10f;
		chaseYWing = true;
		isChasingXwing = false;
	}

	public IEnumerator setXwingTarget(bool value)
	{
		return new setXwingTarget_0024437(value, this).GetEnumerator();
	}

	private void updateSensitivity()
	{
		if (isChasingXwing)
		{
			actualSensitivity = sensitivity * 1.5f;
		}
		else
		{
			actualSensitivity = sensitivity;
		}
	}

	private void updateRotationVector()
	{
		relativePos = currentTargetTransform.position - thisTransform.position;
		rotationVector = Quaternion.LookRotation(relativePos);
	}

	public void doFixedUpdate()
	{
		if (!isDarthHurling)
		{
			updateRotationVector();
		}
		if (!isDarthHurling)
		{
			updateRotation();
		}
		updateMovement();
	}

	public void doUpdate()
	{
		if (GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			Vector3 position = falconTransform.position;
			float z = position.z;
			Vector3 position2 = thisTransform.position;
			falconDif = z - position2.z;
			if (!chaseYWing && canChangeTarget)
			{
				getNextTarget();
			}
		}
		else if (canChangeTarget && !isChasingXwing && !isDarthHurling && !chaseYWing)
		{
			getNextTarget();
		}
		if (GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			distanceToFalcon = Vector3.Distance(thisTransform.position, xwingTransform.position);
			if (distanceToFalcon < bufferDistance)
			{
				getNextTarget();
			}
		}
		if (!isDarthHurling)
		{
			updateTargeting();
			if (canFireLasers)
			{
				StartCoroutine_Auto(fireLasers());
			}
		}
	}

	private void updateTargeting()
	{
		targetRotation = xwingTransform.position - thisTransform.position;
		tieAngle = Vector3.Angle(thisTransform.forward, targetRotation);
		if (chaseYWing || GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			return;
		}
		if (!(tieAngle > targetTieFighterAngle))
		{
			if (!isChasingXwing && !chaseYWing)
			{
				StartCoroutine_Auto(setXwingTarget(value: true));
			}
		}
		else if (isChasingXwing && !chaseYWing)
		{
			StartCoroutine_Auto(setXwingTarget(value: false));
			getNextTarget();
		}
	}

	private void setEmitterLocation(int location)
	{
		switch (location)
		{
		case 0:
			leftCannon.transform.position = xwCannonTL.transform.position;
			break;
		case 1:
			leftCannon.transform.position = xwCannonBR.transform.position;
			break;
		case 2:
			leftCannon.transform.position = xwCannonTR.transform.position;
			break;
		case 3:
			leftCannon.transform.position = xwCannonBL.transform.position;
			break;
		}
	}

	private IEnumerator fireLasers()
	{
		return new fireLasers_0024440(this).GetEnumerator();
	}

	private void playTieLaserFire()
	{
		if (!SoundEngine.isMuted && (bool)tieLaserSound && (bool)tieLaserSound.clip)
		{
			tieLaserSound.loop = false;
			tieLaserSound.Play();
		}
	}

	private void playExplosion()
	{
		UnityEngine.Debug.Log("******************************** PLAY TIE EXPLOSION: " + (explosion_1 == null));
		if (!SoundEngine.isMuted)
		{
			explosion_1.loop = false;
			explosion_1.Play();
		}
	}

	private void playEngines()
	{
		if (!SoundEngine.isMuted)
		{
			tieEngine.volume = 0f;
			StartCoroutine_Auto(fadeInEngines(tieEngine));
		}
	}

	private IEnumerator fadeInEngines(AudioSource source)
	{
		return new fadeInEngines_0024441(source).GetEnumerator();
	}

	public IEnumerator fadeOutEngines()
	{
		return new fadeOutEngines_0024333(this).GetEnumerator();
	}

	private void updateRotation()
	{
		rotQ = Quaternion.Lerp(thisTransform.rotation, rotationVector, Time.deltaTime * actualSensitivity);
		thisTransform.rotation = rotQ;
	}

	private void updateMovement()
	{
		if (GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			targetTieFighterAngle = 80f;
			actualSpeed = tieFighterMaxSpeed * 2f;
		}
		else if (!chaseYWing && (GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE))
		{
			Vector3 eulerAngles = thisTransform.eulerAngles;
			if (eulerAngles.y > 330f)
			{
				goto IL_00d6;
			}
			Vector3 eulerAngles2 = thisTransform.eulerAngles;
			if (eulerAngles2.y > 0f)
			{
				Vector3 eulerAngles3 = thisTransform.eulerAngles;
				if (eulerAngles3.y < 30f && !xfc.isDead && !xfc.applyBrakes)
				{
					goto IL_00d6;
				}
			}
			if (xfc.applyBrakes)
			{
				actualSpeed = tieFighterMaxSpeed * 0.5f;
			}
			else
			{
				actualSpeed = tieFighterMaxSpeed;
			}
		}
		else if (chaseYWing && xfc.applyBrakes)
		{
			actualSpeed = tieFighterMaxSpeed * 0.5f;
		}
		else
		{
			actualSpeed = tieFighterMaxSpeed;
			tieFighterSpeed = actualSpeed;
		}
		goto IL_024e;
		IL_00d6:
		if (!(falconDif > (float)targetChaseDif) && falconSpeedRamp > 0.05f)
		{
			falconSpeedRamp = Mathf.Lerp(falconSpeedRamp, 1f, Time.deltaTime * 2f);
		}
		else if (!(falconDif > (float)targetChaseDif) && !(falconSpeedRamp > 0.05f))
		{
			falconSpeedRamp = 1f;
		}
		else if (falconDif > (float)targetChaseDif && falconSpeedRamp < 1.65f)
		{
			falconSpeedRamp = Mathf.Lerp(falconSpeedRamp, 1.75f, Time.deltaTime * 2f);
		}
		falconSpeedRamp = Mathf.Clamp(falconSpeedRamp, 1f, 1.75f);
		actualSpeed = tieFighterMaxSpeed * falconSpeedRamp;
		goto IL_024e;
		IL_024e:
		if (isDarthHurling && isDarthVader)
		{
			actualSpeed *= 2f;
		}
		thisRigidbody.AddRelativeForce(new Vector3(0f, 0f, actualSpeed * 1000f * Time.deltaTime));
	}

	public void OnParticleCollision(GameObject obj)
	{
		if (obj.name.ToLower().IndexOf("tie") <= -1 && collider.gameObject.name.ToLower().IndexOf("xwing") <= -1 && !isDarthHurling)
		{
			ScoreManager.getInstance().updateShotsHit();
			updateHitCount();
		}
	}

	public void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.name.IndexOf("SurfaceCannonsEmitter") > -1 || GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			return;
		}
		checked
		{
			if ((GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE) && other.gameObject.name.IndexOf("wall_") > -1)
			{
				hitCount = hitsToDestroy - 1;
			}
			if (other.gameObject.name.ToLower().IndexOf("tie") <= -1)
			{
				if (other.gameObject.name.ToLower().IndexOf("xwing") > -1 && !isDarthVader)
				{
					hitCount = hitsToDestroy - 1;
				}
				updateHitCount();
			}
		}
	}

	public void updateHitCount()
	{
		if (isFlyingAway || hitCount > hitsToDestroy || isDead)
		{
			return;
		}
		checked
		{
			if (GameLevels.currentLevel == GameLevels.ESCAPE || GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
			{
				if (isDarthVader)
				{
					hitCount += 2;
				}
				else
				{
					hitCount = hitsToDestroy;
				}
			}
			else
			{
				hitCount++;
			}
			if (hitCount == hitsToDestroy)
			{
				isDead = true;
				ScoreManager.getInstance().updateTiesDestroyed();
				if ((bool)TrenchRunArcadeGameManager.getInstance())
				{
					TrenchRunArcadeGameManager.getInstance().tiesDestroyed = TrenchRunArcadeGameManager.getInstance().tiesDestroyed + 1;
				}
				if (isDarthVader || isYwing)
				{
					gOLarge = ExplosionManager.getInstance().getDetonator(0.7f);
				}
				else
				{
					gOLarge = ExplosionManager.getInstance().getTieDetonator(0.7f);
				}
				if (SoundEngine.isMuted)
				{
					DetonatorSound val = gOLarge.GetComponentInChildren(typeof(DetonatorSound)) as DetonatorSound;
					if ((bool)(UnityEngine.Object)val)
					{
						UnityEngine.Object.Destroy((UnityEngine.Object)val);
					}
				}
				gOLarge.transform.position = thisTransform.position;
				if (isDarthVader)
				{
					isDarthHurling = true;
					TieFlightManager.getInstance().removeTie(transform.gameObject);
					playExplosion();
					StartCoroutine_Auto(finalizeDarthDestruction());
				}
				else
				{
					tieEngine.Stop();
					TieFlightManager.getInstance().removeTie(transform.gameObject);
					thisTransform.localScale = Vector3.zero;
					playExplosion();
					StartCoroutine_Auto(finalizeDestruction());
				}
			}
			else
			{
				if (hitCount == hitsToDestroy - 1 && (canChangeTarget || isDarthVader))
				{
					getNextTarget();
				}
				gOSmall = ExplosionManager.getInstance().getExplosion();
				gOSmall.transform.position = thisTransform.position;
				gOSmall.transform.LookAt(xwingTransform);
				if (isDarthVader)
				{
					gOSmall.transform.localScale = gOSmall.transform.localScale * unchecked((float)hitCount * 0.15f);
				}
				else
				{
					gOSmall.transform.localScale = gOSmall.transform.localScale * hitCount;
				}
				(gOSmall.GetComponent("BitmapExplosion_0") as BitmapExplosion_0).animate();
				if (isDarthVader)
				{
					getNextTarget();
				}
			}
		}
	}

	public void kill(GameObject target)
	{
		isDead = true;
		isFlyingAway = true;
		currentTargetIndex = 0;
		targets = new UnityScript.Lang.Array();
		targets.Push(target);
		canChangeTarget = false;
		currentTarget = target;
		currentTargetTransform = currentTarget.transform;
		updateRotationVector();
		tieEngine.Stop();
		StartCoroutine_Auto(finalizeHanSoloFlyAwayTieDestruction());
	}

	private IEnumerator finalizeDarthDestruction()
	{
		return new finalizeDarthDestruction_0024442(this).GetEnumerator();
	}

	private IEnumerator finalizeHanSoloFlyAwayTieDestruction()
	{
		return new finalizeHanSoloFlyAwayTieDestruction_0024444(this).GetEnumerator();
	}

	private IEnumerator finalizeDestruction()
	{
		return new finalizeDestruction_0024443(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
