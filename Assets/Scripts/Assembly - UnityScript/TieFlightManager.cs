using Boo.Lang;
using Boo.Lang.Runtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class TieFlightManager : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class startTrickleFactory_0024300 : GenericGenerator<WaitForSeconds>
	{
		internal TieFlightManager _0024self_1301;

		public startTrickleFactory_0024300(TieFlightManager self_)
		{
			_0024self_1301 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1301);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class moveToXwing_0024328 : GenericGenerator<WaitForSeconds>
	{
		internal TieFlightManager _0024self_1299;

		public moveToXwing_0024328(TieFlightManager self_)
		{
			_0024self_1299 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1299);
		}
	}

	private static TieFlightManager instance;

	public GameObject tieFighter;

	public GameObject darthTieFighter;

	public GameObject xwing;

	public int tieCount;

	public int quantity;

	public int fieldWidth;

	public float fieldHeight;

	public float fieldDepth;

	public bool debug;

	public Camera mainCamera;

	public UnityScript.Lang.Array ties;

	public UnityScript.Lang.Array tieFighters;

	public int totalTiesToShoot;

	public int totalTiesDestroyed;

	private GameObject targetParent;

	private UnityScript.Lang.Array targets;

	private Radar radar;

	private Transform thisTransform;

	private Transform xwingTransform;

	private SettingsManager sm;

	private XwingManager xm;

	private HanSoloGameManager hgm;

	private int hanSoloCreateTieCount;

	private float hanSoloWaitTime;

	private float zBack;

	private GameObject gotoGameObject;

	public bool darthStillAlive;

	private bool canDoTrickle;

	private YWing ywingToTarget;

	private int hanSoloTieToCreate;

	public bool isDestroyingAllremainingTies;

	private int hanSoloTieCounter;

	public bool hasAddedDarth;

	private TieFighter latestTieFighter;

	private Bounds tieBounds;

	public int randomRot;

	private Vector3 randomeSphere;

	public TieFlightManager()
	{
		tieCount = 5;
		debug = true;
		totalTiesToShoot = 0;
		totalTiesDestroyed = 0;
		hanSoloCreateTieCount = 1;
		hanSoloWaitTime = 5f;
		darthStillAlive = false;
		canDoTrickle = false;
		hanSoloTieToCreate = 0;
		isDestroyingAllremainingTies = false;
		hanSoloTieCounter = 0;
		hasAddedDarth = false;
		randomRot = 0;
	}

	public static TieFlightManager getInstance()
	{
		if (!instance)
		{
			instance = (TieFlightManager)UnityEngine.Object.FindObjectOfType(typeof(TieFlightManager));
			if (!instance)
			{
				UnityEngine.Debug.LogWarning("There needs to be one active TieFlightManager script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void StartTieFlightManager()
	{
		ties = new UnityScript.Lang.Array();
		tieFighters = new UnityScript.Lang.Array();
		targets = new UnityScript.Lang.Array();
		targetParent = new GameObject();
		targetParent.name = "targetParent";
		targetParent.transform.parent = transform;
		radar = Radar.getInstance();
		xm = XwingManager.getInstance();
		sm = SettingsManager.getInstance();
		if (GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			xwing = GameObject.Find("falconTieTarget");
			totalTiesToShoot = sm.dogFightLevelSettings.tieFighterCount;
		}
		else if (GameLevels.currentLevel > GameLevels.DOG_FIGHT && GameLevels.currentLevel <= GameLevels.EXHAUST_PORT)
		{
			xwing = GameObject.Find("falconTieTarget");
			totalTiesToShoot = 10000;
		}
		else if (GameLevels.currentLevel == GameLevels.DOG_FIGHT)
		{
			xwing = XWingFlightControls.getInstance().transform.gameObject;
			totalTiesToShoot = sm.dogFightLevelSettings.tieFighterCount;
		}
		else
		{
			xwing = XWingFlightControls.getInstance().transform.gameObject;
		}
		hanSoloTieCounter = 0;
		hgm = HanSoloGameManager.getInstance();
		gotoGameObject = new GameObject("gotoGameObject");
		thisTransform = transform;
		xwingTransform = xwing.transform;
		UnityEngine.Debug.Log("TotalTiesToShoot: " + totalTiesToShoot);
		totalTiesDestroyed = 0;
		setFieldSizeAndTieStartDepth();
		if (SettingsDelegate.gameLevel == GameLevels.ESCAPE)
		{
			createEscapeField();
		}
		else if (SettingsDelegate.gameLevel == GameLevels.HAN_SOLO || SettingsDelegate.gameLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			createHanSoloField();
		}
		else
		{
			createField();
		}
		if (GameLevels.currentLevel <= GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			resetField();
		}
		if (SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT_ARCADE || SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT || SettingsDelegate.gameLevel == GameLevels.ESCAPE)
		{
			notifyCreationCompleteListeners();
		}
		StartCoroutine_Auto(moveToXwing());
	}

	public void setFieldSizeAndTieStartDepth()
	{
		if (SettingsDelegate.gameLevel <= GameLevels.EXHAUST_PORT)
		{
			int difficulty = SettingsDelegate.difficulty;
			if (difficulty == DifficultySettings.EASY)
			{
				fieldWidth = 300;
				zBack = -350f;
				hanSoloCreateTieCount = 4;
				hanSoloWaitTime = 4f;
			}
			else if (difficulty == DifficultySettings.MEDIUM)
			{
				fieldWidth = 300;
				zBack = -500f;
				hanSoloCreateTieCount = 4;
				hanSoloWaitTime = 4f;
			}
			else if (difficulty == DifficultySettings.HARD)
			{
				fieldWidth = 600;
				zBack = -500f;
				hanSoloCreateTieCount = 5;
				hanSoloWaitTime = 3f;
			}
			else if (difficulty == DifficultySettings.JEDI)
			{
				fieldWidth = 600;
				zBack = -550f;
				hanSoloCreateTieCount = 5;
				hanSoloWaitTime = 3f;
			}
			return;
		}
		float num = default(float);
		if (SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			num = DogFightArcadeSettings.getInstance().getCurrentDogFightArcadeSubLevel();
		}
		else
		{
			if (SettingsDelegate.gameLevel != GameLevels.TRENCH_RUN_ARCADE && SettingsDelegate.gameLevel != GameLevels.HAN_SOLO_ARCADE)
			{
				fieldWidth = 300;
				zBack = -350f;
				hanSoloCreateTieCount = 4;
				hanSoloWaitTime = 3f;
				return;
			}
			num = TrenchRunArcadeSettings.getInstance().getCurrentTrenchRunArcadeSubLevel();
		}
		if (num < 5f)
		{
			fieldWidth = 300;
			zBack = -350f;
			hanSoloCreateTieCount = 4;
			hanSoloWaitTime = 3f;
		}
		else if (!(num < 5f) && num < 10f)
		{
			fieldWidth = 300;
			zBack = -500f;
			hanSoloCreateTieCount = 4;
			hanSoloWaitTime = 3f;
		}
		else if (!(num < 10f) && num < 15f)
		{
			fieldWidth = 600;
			zBack = -500f;
			hanSoloCreateTieCount = 5;
			hanSoloWaitTime = 3f;
		}
		else if (!(num < 15f))
		{
			fieldWidth = 600;
			zBack = -550f;
			hanSoloCreateTieCount = 5;
			hanSoloWaitTime = 3f;
		}
	}

	public int getTieCount()
	{
		return checked(totalTiesToShoot - totalTiesDestroyed);
	}

	public void deleteAllObjects()
	{
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(tieFighters);
		while (enumerator.MoveNext())
		{
			TieFighter tieFighter = (TieFighter)RuntimeServices.Coerce(enumerator.Current, typeof(TieFighter));
			UnityEngine.Object.Destroy(tieFighter);
			UnityRuntimeServices.Update(enumerator, tieFighter);
		}
		ties = new UnityScript.Lang.Array();
		tieFighters = new UnityScript.Lang.Array();
		if (GameLevels.currentLevel != GameLevels.HAN_SOLO_ARCADE)
		{
			IEnumerator enumerator2 = UnityRuntimeServices.GetEnumerator(targets);
			while (enumerator2.MoveNext())
			{
				GameObject gameObject = (GameObject)RuntimeServices.Coerce(enumerator2.Current, typeof(GameObject));
				UnityEngine.Object.Destroy(gameObject);
				UnityRuntimeServices.Update(enumerator2, gameObject);
			}
			targets = new UnityScript.Lang.Array();
		}
	}

	private IEnumerator moveToXwing()
	{
		return new moveToXwing_0024328(this).GetEnumerator();
	}

	public void updateTieSoundPitch()
	{
		if (GameEngine.GAME_STATE != GameEngine.GAME_STATE_IS_PLAYING || (tieFighters != null && tieFighters.length < 1))
		{
			return;
		}
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(tieFighters);
		while (enumerator.MoveNext())
		{
			TieFighter tieFighter = (TieFighter)RuntimeServices.Coerce(enumerator.Current, typeof(TieFighter));
			if ((bool)tieFighter.tieLaserSound && (bool)tieFighter.tieEngine && (bool)tieFighter.explosion_1)
			{
				tieFighter.tieLaserSound.pitch = SoundEngine.audioSpeed;
				UnityRuntimeServices.Update(enumerator, tieFighter);
				tieFighter.tieEngine.pitch = SoundEngine.audioSpeed;
				UnityRuntimeServices.Update(enumerator, tieFighter);
				tieFighter.explosion_1.pitch = SoundEngine.audioSpeed;
				UnityRuntimeServices.Update(enumerator, tieFighter);
			}
		}
	}

	public void applyBrakes(bool value)
	{
		if (tieFighters == null || (tieFighters != null && tieFighters.length == 0) || GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			return;
		}
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(tieFighters);
		while (enumerator.MoveNext())
		{
			TieFighter tieFighter = (TieFighter)RuntimeServices.Coerce(enumerator.Current, typeof(TieFighter));
			if (!value)
			{
				tieFighter.tieFighterMaxSpeed = SettingsManager.getInstance().dogFightLevelSettings.tieFighterSpeed;
				UnityRuntimeServices.Update(enumerator, tieFighter);
			}
			else
			{
				tieFighter.tieFighterMaxSpeed = SettingsManager.getInstance().dogFightLevelSettings.tieFighterSpeed * 0.55f;
				UnityRuntimeServices.Update(enumerator, tieFighter);
			}
		}
	}

	public void fadeOutTieEngines()
	{
		if (tieFighters.length != 0)
		{
			IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(tieFighters);
			while (enumerator.MoveNext())
			{
				TieFighter tieFighter = (TieFighter)RuntimeServices.Coerce(enumerator.Current, typeof(TieFighter));
				tieFighter.StartCoroutine_Auto(tieFighter.fadeOutEngines());
				UnityRuntimeServices.Update(enumerator, tieFighter);
			}
		}
	}

	public void doTieFixedUpdate()
	{
		if (tieFighters.length != 0 && GameEngine.canTiesFly)
		{
			IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(tieFighters);
			while (enumerator.MoveNext())
			{
				TieFighter tieFighter = (TieFighter)RuntimeServices.Coerce(enumerator.Current, typeof(TieFighter));
				tieFighter.doFixedUpdate();
				UnityRuntimeServices.Update(enumerator, tieFighter);
			}
		}
	}

	public void doTieUpdate()
	{
		if (tieFighters.length != 0 && GameEngine.canTiesFly)
		{
			IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(tieFighters);
			while (enumerator.MoveNext())
			{
				TieFighter tieFighter = (TieFighter)RuntimeServices.Coerce(enumerator.Current, typeof(TieFighter));
				tieFighter.doUpdate();
				UnityRuntimeServices.Update(enumerator, tieFighter);
			}
		}
	}

	public void doRadarUpdate()
	{
		if (!isDestroyingAllremainingTies && (bool)radar)
		{
			radar.doUpdate();
		}
	}

	public void removeTie(GameObject tieToRemove)
	{
		checked
		{
			for (int i = 0; i < ties.length; i++)
			{
				TieRadarObject tieRadarObject = (TieRadarObject)RuntimeServices.Coerce(ties[i], typeof(TieRadarObject));
				if (tieRadarObject.tieGameObject == tieToRemove)
				{
					if (tieRadarObject.tieFighter.isDarthVader)
					{
						darthStillAlive = false;
					}
					ties.RemoveAt(i);
					tieFighters.RemoveAt(i);
					LeadDetection.instance.removeHitData(tieRadarObject.tieFighter);
				}
			}
			if (totalTiesDestroyed == 0 && SettingsDelegate.gameLevel == GameLevels.ESCAPE)
			{
				SoundEngine.getInstance().StartCoroutine_Auto(SoundEngine.getInstance().playDontGetCocky());
			}
			totalTiesDestroyed++;
			if (GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE || (ties.length != 0 && (ties.length != 1 || !darthStillAlive)))
			{
				return;
			}
			if (totalTiesDestroyed == totalTiesToShoot)
			{
				if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.ESCAPE)
				{
					GameEngine.GAME_STATE = GameEngine.GAME_STATE_SWITCHING_SCENES;
					DogFightGameManager.getInstance().levelComplete(GameLevels.currentLevel);
				}
				else if (GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
				{
					DogFightGameManager.getInstance().levelComplete(GameLevels.currentLevel);
				}
			}
			else
			{
				resetField();
			}
		}
	}

	private void resetToXwing()
	{
		if ((bool)xwing)
		{
			thisTransform.position = xwing.transform.position;
		}
	}

	public void resetField()
	{
		if (GameLevels.currentLevel <= GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			resetToXwing();
		}
		createTies();
	}

	public IEnumerator startTrickleFactory()
	{
		return new startTrickleFactory_0024300(this).GetEnumerator();
	}

	public void destroyAllRemainingTies()
	{
		isDestroyingAllremainingTies = true;
		canDoTrickle = false;
		gotoGameObject.transform.position = XWingFlightControls.getInstance().falconPrefab.transform.position;
		gotoGameObject.transform.Translate(500f, 500f, -500f);
		int num = 0;
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(tieFighters);
		while (enumerator.MoveNext())
		{
			TieFighter tieFighter = (TieFighter)RuntimeServices.Coerce(enumerator.Current, typeof(TieFighter));
			tieFighter.kill(gotoGameObject);
			UnityRuntimeServices.Update(enumerator, tieFighter);
			LeadDetection.instance.removeHitData(tieFighter);
			UnityRuntimeServices.Update(enumerator, tieFighter);
			num = checked(num + 1);
		}
		tieFighters = new UnityScript.Lang.Array();
	}

	public void createTies()
	{
		int num = 0;
		float num2 = UnityEngine.Random.Range(0, 359);
		int num3 = default(int);
		int num4 = default(int);
		checked
		{
			if (GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
			{
				if (HanSoloGameManager.gameMode == HanSoloGameManager.GAME_MODE_CANNONS)
				{
					return;
				}
				num3 = hanSoloTieToCreate;
			}
			else
			{
				num4 = totalTiesToShoot - totalTiesDestroyed;
				num3 = ((tieCount <= num4) ? tieCount : num4);
				if (((bool)DogFightGameManager.getInstance() && DogFightGameManager.getInstance().isDarthInScene && !hasAddedDarth) || darthStillAlive)
				{
					num3--;
				}
			}
			int i;
			for (i = 0; i < num3; i++)
			{
				GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(this.tieFighter, Vector3.zero, Quaternion.identity);
				gameObject.layer = 15;
				num2 = UnityEngine.Random.Range(0, 359);
				gameObject.name = "tieFighter_" + i;
				latestTieFighter = (TieFighter)gameObject.GetComponent("TieFighter");
				latestTieFighter.init();
				TieRadarObject tieRadarObject = new TieRadarObject();
				tieRadarObject.tieGameObject = gameObject;
				tieRadarObject.tieTransform = gameObject.transform;
				tieRadarObject.tieFighter = latestTieFighter;
				ties.Push(tieRadarObject);
				tieFighters.Push(latestTieFighter);
				if (GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
				{
					hanSoloTieCounter++;
					gameObject.layer = 8;
					ywingToTarget = YWingManager.getInstance().getNextYWing();
					if ((hanSoloTieToCreate == 2 && (bool)ywingToTarget && i == 1) || (hanSoloTieToCreate == 3 && (bool)ywingToTarget && i == 1) || (hanSoloTieToCreate == 4 && (bool)ywingToTarget && (i == 1 || i == 2)) || (hanSoloTieToCreate == 5 && (bool)ywingToTarget && (i == 1 || i == 2)) || (hanSoloTieToCreate == 6 && (bool)ywingToTarget && (i == 1 || i == 2)))
					{
						latestTieFighter.gameObject.transform.rotation = Quaternion.identity;
						Vector3 position = ywingToTarget.transform.position;
						float x = position.x;
						Vector3 position2 = latestTieFighter.gameObject.transform.position;
						position2.x = x;
						Vector3 vector2 = latestTieFighter.gameObject.transform.position = position2;
						int num5 = 0;
						Vector3 position3 = latestTieFighter.gameObject.transform.position;
						position3.y = num5;
						Vector3 vector4 = latestTieFighter.gameObject.transform.position = position3;
						int num6 = 60;
						Vector3 position4 = latestTieFighter.gameObject.transform.position;
						position4.y = num6;
						Vector3 vector6 = latestTieFighter.gameObject.transform.position = position4;
						int num7 = (i != 1) ? 120 : 100;
						Vector3 position5 = XWingFlightControls.getInstance().falconPrefab.transform.position;
						float z = unchecked(position5.z - (float)num7);
						Vector3 position6 = latestTieFighter.gameObject.transform.position;
						position6.z = z;
						Vector3 vector8 = latestTieFighter.gameObject.transform.position = position6;
						latestTieFighter.setYWingTarget(ywingToTarget);
					}
					else
					{
						positionNewTieFighter(gameObject, num2, i, latestTieFighter);
					}
				}
				else
				{
					positionNewTieFighter(gameObject, num2, i, latestTieFighter);
				}
			}
			if ((bool)DogFightGameManager.getInstance() && DogFightGameManager.getInstance().isDarthInScene && !hasAddedDarth)
			{
				GameObject gameObject2 = (GameObject)UnityEngine.Object.Instantiate(darthTieFighter, Vector3.zero, Quaternion.identity);
				latestTieFighter = (gameObject2.GetComponent("Tiefighter") as TieFighter);
				num2 = UnityEngine.Random.Range(0, 359);
				positionNewTieFighter(gameObject2, num2, i, latestTieFighter);
				gameObject2.name = "tieFighter_darth";
				TieFighter tieFighter = (TieFighter)gameObject2.GetComponent("TieFighter");
				tieFighter.isDarthVader = true;
				tieFighter.init();
				TieRadarObject tieRadarObject2 = new TieRadarObject();
				tieRadarObject2.tieGameObject = gameObject2;
				tieRadarObject2.tieTransform = gameObject2.transform;
				tieRadarObject2.tieFighter = tieFighter;
				ties.Push(tieRadarObject2);
				tieFighters.Push(tieFighter);
				hasAddedDarth = true;
				darthStillAlive = true;
			}
			LeadDetection.instance.registerTies(tieFighters);
		}
	}

	private void positionNewTieFighter(GameObject tie, float rot, int index, TieFighter tieFighter)
	{
		tie.transform.position = xwingTransform.position;
		if (GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			if ((bool)tieFighter.currentTarget)
			{
				tie.transform.position = tieFighter.currentTarget.transform.position;
				tie.transform.LookAt(tieFighter.currentTarget.transform.position);
				tie.transform.Translate(0f, 50f, -120f);
			}
			else
			{
				tie.transform.position = XWingFlightControls.getInstance().falconPrefab.transform.position;
				randomRot = ((UnityEngine.Random.Range(0, 2) != 0) ? 150 : 210);
				tie.transform.Rotate(0f, randomRot, 0f);
				tie.transform.Translate(0f, 0f, -100f);
			}
		}
		else if (GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			tie.transform.Rotate(0f, rot, 0f);
			tie.transform.Translate(0f, UnityEngine.Random.Range(zBack * -1f, zBack), 150f);
		}
		else
		{
			randomeSphere = UnityEngine.Random.onUnitSphere;
			tie.transform.Translate(randomeSphere.x * zBack, randomeSphere.y * zBack, randomeSphere.z * zBack);
			tie.transform.Rotate(0f, rot, 0f);
		}
		Vector3 size = tieBounds.size;
		if (size.x == 0f)
		{
			tieBounds = getBounds(tie);
			tieBounds.size *= 50f;
		}
	}

	private Bounds getBounds(GameObject go)
	{
		MeshFilter meshFilter = (MeshFilter)go.GetComponentInChildren(typeof(MeshFilter));
		return meshFilter.mesh.bounds;
	}

	public UnityScript.Lang.Array getTargets(int count)
	{
		if (targets.length == 0)
		{
			if (GameLevels.currentLevel == GameLevels.ESCAPE)
			{
				createEscapeField();
			}
			else if (GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
			{
				createHanSoloField();
			}
			else
			{
				createField();
			}
		}
		int num = default(int);
		int num2 = 0;
		UnityScript.Lang.Array array = new UnityScript.Lang.Array();
		if (GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(targets);
			while (enumerator.MoveNext())
			{
				GameObject gameObject = (GameObject)RuntimeServices.Coerce(enumerator.Current, typeof(GameObject));
				array.Push(gameObject);
				UnityRuntimeServices.Update(enumerator, gameObject);
			}
			array.Push(xwing);
			return array;
		}
		UnityEngine.Debug.Log("GET TARGETS: " + count + ", targets.lenght: " + targets.length);
		for (int i = 0; i < count; i = checked(i + 1))
		{
			for (num = UnityEngine.Random.Range(0, targets.length); num == num2; num = UnityEngine.Random.Range(0, targets.length))
			{
			}
			num2 = num;
			if (num % 4 == 0 && GameLevels.currentLevel != GameLevels.HAN_SOLO && GameLevels.currentLevel != GameLevels.HAN_SOLO_ARCADE)
			{
				array.Push(xwing);
			}
			else
			{
				array.Push(targets[num]);
			}
		}
		return array;
	}

	public void createField()
	{
		if (targets.length > 0)
		{
			IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(targets);
			while (enumerator.MoveNext())
			{
				GameObject gameObject = (GameObject)RuntimeServices.Coerce(enumerator.Current, typeof(GameObject));
				UnityEngine.Object.Destroy(gameObject);
				UnityRuntimeServices.Update(enumerator, gameObject);
			}
		}
		GameObject gameObject2 = null;
		for (double num = 0.0; num < (double)quantity; num += 1.0)
		{
			if (debug)
			{
				gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				int num2 = 4;
				Vector3 localScale = gameObject2.transform.localScale;
				localScale.x = num2;
				Vector3 vector2 = gameObject2.transform.localScale = localScale;
				int num3 = 4;
				Vector3 localScale2 = gameObject2.transform.localScale;
				localScale2.y = num3;
				Vector3 vector4 = gameObject2.transform.localScale = localScale2;
				int num4 = 4;
				Vector3 localScale3 = gameObject2.transform.localScale;
				localScale3.z = num4;
				Vector3 vector6 = gameObject2.transform.localScale = localScale3;
			}
			else
			{
				gameObject2 = new GameObject();
			}
			gameObject2.name = "TieFlightTarget_" + num;
			gameObject2.transform.position = UnityEngine.Random.insideUnitSphere * fieldWidth;
			targets.Push(gameObject2);
			gameObject2.transform.parent = targetParent.transform;
		}
		targetParent.AddComponent("CombineChildren");
		targetParent.transform.position = transform.position;
		if (GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			targetParent.transform.localScale = new Vector3(0.04f, 0.07f, 0.01f);
		}
		else if (ShipModes.shipMode == ShipModes.SHIP_XWING_FALCON)
		{
			targetParent.transform.localScale = new Vector3(0.7f, 0f, 0f);
		}
	}

	public void createEscapeField()
	{
		if (targets.length > 0)
		{
			IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(targets);
			while (enumerator.MoveNext())
			{
				GameObject gameObject = (GameObject)RuntimeServices.Coerce(enumerator.Current, typeof(GameObject));
				UnityEngine.Object.Destroy(gameObject);
				UnityRuntimeServices.Update(enumerator, gameObject);
			}
		}
		GameObject gameObject2 = null;
		float num = default(float);
		float num2 = 360 / quantity;
		bool flag = false;
		for (double num3 = 0.0; num3 < (double)quantity; num3 += 1.0)
		{
			if (debug)
			{
				gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				int num4 = 4;
				Vector3 localScale = gameObject2.transform.localScale;
				localScale.x = num4;
				Vector3 vector2 = gameObject2.transform.localScale = localScale;
				int num5 = 4;
				Vector3 localScale2 = gameObject2.transform.localScale;
				localScale2.y = num5;
				Vector3 vector4 = gameObject2.transform.localScale = localScale2;
				int num6 = 4;
				Vector3 localScale3 = gameObject2.transform.localScale;
				localScale3.z = num6;
				Vector3 vector6 = gameObject2.transform.localScale = localScale3;
			}
			else
			{
				gameObject2 = new GameObject();
			}
			gameObject2.name = "TieFlightTarget_" + num3;
			gameObject2.transform.Rotate(new Vector3(0f, (float)((double)num2 * num3), 0f));
			num = ((!flag) ? (fieldHeight * -1f) : fieldHeight);
			flag = !flag;
			gameObject2.transform.Translate(new Vector3(0f, num, fieldWidth));
			targets.Push(gameObject2);
			gameObject2.transform.parent = targetParent.transform;
		}
		targetParent.AddComponent("CombineChildren");
		targetParent.transform.position = transform.position;
		if (DifficultySettings.difficulty == DifficultySettings.EASY)
		{
			targetParent.transform.localScale = new Vector3(0.29f, 0.4f, 0.04f);
		}
		else if (DifficultySettings.difficulty == DifficultySettings.MEDIUM)
		{
			targetParent.transform.localScale = new Vector3(0.29f, 0.4f, 0.04f);
		}
		else if (DifficultySettings.difficulty == DifficultySettings.HARD)
		{
			targetParent.transform.localScale = new Vector3(0.4f, 0.4f, 0.04f);
		}
		else if (DifficultySettings.difficulty == DifficultySettings.JEDI)
		{
			targetParent.transform.localScale = new Vector3(0.45f, 0.4f, 0.04f);
		}
	}

	public void createHanSoloField()
	{
		if (targets.length > 0)
		{
			IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(targets);
			while (enumerator.MoveNext())
			{
				GameObject gameObject = (GameObject)RuntimeServices.Coerce(enumerator.Current, typeof(GameObject));
				UnityEngine.Object.Destroy(gameObject);
				UnityRuntimeServices.Update(enumerator, gameObject);
			}
		}
		GameObject gameObject2 = null;
		float num = default(float);
		float num2 = (float)fieldWidth * 0.5f;
		float num3 = 360 / quantity;
		bool flag = false;
		for (double num4 = 0.0; num4 < (double)quantity; num4 += 1.0)
		{
			if (debug)
			{
				gameObject2 = GameObject.CreatePrimitive(PrimitiveType.Sphere);
				int num5 = 4;
				Vector3 localScale = gameObject2.transform.localScale;
				localScale.x = num5;
				Vector3 vector2 = gameObject2.transform.localScale = localScale;
				int num6 = 4;
				Vector3 localScale2 = gameObject2.transform.localScale;
				localScale2.y = num6;
				Vector3 vector4 = gameObject2.transform.localScale = localScale2;
				int num7 = 4;
				Vector3 localScale3 = gameObject2.transform.localScale;
				localScale3.z = num7;
				Vector3 vector6 = gameObject2.transform.localScale = localScale3;
			}
			else
			{
				gameObject2 = new GameObject();
			}
			gameObject2.name = "TieFlightTarget_" + num4;
			num = -1f;
			float x = (!flag) ? UnityEngine.Random.Range(num2 * -1f, fieldWidth * -1) : UnityEngine.Random.Range(num2, fieldWidth);
			flag = !flag;
			gameObject2.transform.Translate(new Vector3(x, num, 0f));
			targets.Push(gameObject2);
			gameObject2.transform.parent = targetParent.transform;
		}
		targetParent.AddComponent("CombineChildren");
		targetParent.transform.position = transform.position;
		targetParent.transform.localScale = new Vector3(0.45f, 1f, 1f);
	}

	private void notifyCreationCompleteListeners()
	{
		GameEngine.getInstance().handleTieFighterCreationComplete();
	}

	public void Main()
	{
	}
}
