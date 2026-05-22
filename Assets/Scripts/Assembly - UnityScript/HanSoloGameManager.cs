using Boo.Lang;
using Boo.Lang.Runtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class HanSoloGameManager : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class setToTies_0024292 : GenericGenerator<WaitForSeconds>
	{
		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024();
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class testTies_0024293 : GenericGenerator<WaitForSeconds>
	{
		internal HanSoloGameManager _0024self_1117;

		public testTies_0024293(HanSoloGameManager self_)
		{
			_0024self_1117 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1117);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class startGameModeMonitor_0024296 : GenericGenerator<WaitForSeconds>
	{
		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024();
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class startCannonFactory_0024297 : GenericGenerator<WaitForSeconds>
	{
		internal HanSoloGameManager _0024self_1127;

		public startCannonFactory_0024297(HanSoloGameManager self_)
		{
			_0024self_1127 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1127);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class handleTrenchSectionMove_0024299 : GenericGenerator<WaitForSeconds>
	{
		internal HanSoloGameManager _0024self_1129;

		public handleTrenchSectionMove_0024299(HanSoloGameManager self_)
		{
			_0024self_1129 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1129);
		}
	}

	private static HanSoloGameManager instance;

	public static int GAME_MODE_CANNONS = 0;

	public static int GAME_MODE_TIES = 1;

	public static int GAME_MODE_SUBLEVEL_PAUSE = 2;

	public static int gameMode;

	public UnityScript.Lang.Array activeCannons;

	public bool isStarted;

	public GameObject floorCannon;

	private Transform falconTransform;

	private TrenchContainer latestContainer;

	private float trenchContainerLength;

	private float cannonWaitTime;

	private XWingFlightControls xfc;

	private CannonsManager cm;

	private UnityScript.Lang.Array ary;

	private GameObject nextCannon;

	private int counter;

	public HanSoloGameManager()
	{
		activeCannons = new UnityScript.Lang.Array();
		isStarted = false;
		counter = 0;
	}

	public static HanSoloGameManager getInstance()
	{
		if (!instance)
		{
			instance = (HanSoloGameManager)UnityEngine.Object.FindObjectOfType(typeof(HanSoloGameManager));
			if (!instance)
			{
				UnityEngine.Debug.LogWarning("There needs to be one active HanSoloGameManager script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void init()
	{
		cm = CannonsManager.getInstance();
		falconTransform = XWingFlightControls.getInstance().falconPrefab.transform;
		xfc = XWingFlightControls.getInstance();
		gameMode = GAME_MODE_CANNONS;
	}

	private IEnumerator testTies()
	{
		return new testTies_0024293(this).GetEnumerator();
	}

	public void doUpdate()
	{
	}

	public void destroyAllCannons()
	{
		ary = GameObject.FindGameObjectsWithTag("SurfaceCannon");
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(ary);
		while (enumerator.MoveNext())
		{
			GameObject gameObject = (GameObject)RuntimeServices.Coerce(enumerator.Current, typeof(GameObject));
			UnityEngine.Object.Destroy(gameObject);
			UnityRuntimeServices.Update(enumerator, gameObject);
		}
		ary = GameObject.FindGameObjectsWithTag("SurfaceCannonDestroyed");
		IEnumerator enumerator2 = UnityRuntimeServices.GetEnumerator(ary);
		while (enumerator2.MoveNext())
		{
			GameObject gameObject2 = (GameObject)RuntimeServices.Coerce(enumerator2.Current, typeof(GameObject));
			UnityEngine.Object.Destroy(gameObject2);
			UnityRuntimeServices.Update(enumerator2, gameObject2);
		}
	}

	public IEnumerator startGameModeMonitor()
	{
		return new startGameModeMonitor_0024296().GetEnumerator();
	}

	public IEnumerator startCannonFactory()
	{
		return new startCannonFactory_0024297(this).GetEnumerator();
	}

	private IEnumerator setToTies()
	{
		return new setToTies_0024292().GetEnumerator();
	}

	public IEnumerator handleTrenchSectionMove(TrenchContainer tc)
	{
		return new handleTrenchSectionMove_0024299(this).GetEnumerator();
	}

	public void setValuesBasedOnDifficulty()
	{
		if (SettingsDelegate.gameLevel <= GameLevels.EXHAUST_PORT)
		{
			int difficulty = SettingsDelegate.difficulty;
			if (difficulty == DifficultySettings.EASY)
			{
				cannonWaitTime = 8f;
			}
			else if (difficulty == DifficultySettings.MEDIUM)
			{
				cannonWaitTime = 10f;
			}
			else if (difficulty == DifficultySettings.HARD)
			{
				cannonWaitTime = 16f;
			}
			else if (difficulty == DifficultySettings.JEDI)
			{
				cannonWaitTime = 18f;
			}
			return;
		}
		float num = default(float);
		if (SettingsDelegate.gameLevel == GameLevels.TRENCH_RUN_ARCADE || SettingsDelegate.gameLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			num = TrenchRunArcadeSettings.getInstance().getCurrentTrenchRunArcadeSubLevel();
			if (num < 5f)
			{
				cannonWaitTime = 5f;
			}
			else if (!(num < 5f) && num < 10f)
			{
				cannonWaitTime = 5f;
			}
			else if (!(num < 10f) && num < 15f)
			{
				cannonWaitTime = 5f;
			}
			else if (!(num < 15f))
			{
				cannonWaitTime = 5f;
			}
			UnityEngine.Debug.Log("currentLevel: " + num + ", cannonWaitTime: " + cannonWaitTime);
		}
		else
		{
			cannonWaitTime = 10f;
		}
	}

	public void Main()
	{
	}
}
