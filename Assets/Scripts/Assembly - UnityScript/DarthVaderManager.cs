using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class DarthVaderManager : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class fireLasers_0024282 : GenericGenerator<WaitForSeconds>
	{
		internal DarthVaderManager _0024self_956;

		public fireLasers_0024282(DarthVaderManager self_)
		{
			_0024self_956 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_956);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class loopCheckTarget_0024283 : GenericGenerator<WaitForSeconds>
	{
		internal DarthVaderManager _0024self_958;

		public loopCheckTarget_0024283(DarthVaderManager self_)
		{
			_0024self_958 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_958);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class stillInLockCheck_0024284 : GenericGenerator<WaitForSeconds>
	{
		internal DarthVaderManager _0024self_960;

		public stillInLockCheck_0024284(DarthVaderManager self_)
		{
			_0024self_960 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_960);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class finalizeShowCockpit_0024308 : GenericGenerator<WaitForSeconds>
	{
		internal DarthVaderManager _0024self_962;

		public finalizeShowCockpit_0024308(DarthVaderManager self_)
		{
			_0024self_962 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_962);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class finalizeHideCockpit_0024309 : GenericGenerator<WaitForSeconds>
	{
		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024();
		}
	}

	private static DarthVaderManager instance;

	public GameObject xwing;

	public Camera mainCamera;

	public GameObject leftLaser;

	public GameObject rightLaser;

	public bool inLock;

	public float lockTime;

	public float targetArea;

	private Transform xwingTransform;

	private Transform cameraTransform;

	private DarthLaserControl leftLC;

	private DarthLaserControl rightLC;

	private bool canFire;

	private bool isUILoaded;

	private float timeInLock;

	private XwingManager xm;

	private SettingsManager sm;

	private int trenchContainerCount;

	private bool playedForceIsStrong;

	private XWingFlightControls xfc;

	private float sqrLen;

	private Vector3 camWorld;

	private Vector2 camV2;

	private Vector2 xwingV2;

	private int d1;

	private int d2;

	private bool isCheckingLock;

	private bool isChangingLevels;

	public DarthVaderManager()
	{
		inLock = false;
		lockTime = 0.25f;
		targetArea = 1.2f;
		canFire = true;
		isUILoaded = false;
		trenchContainerCount = 0;
		playedForceIsStrong = false;
		isCheckingLock = false;
		isChangingLevels = false;
	}

	public static DarthVaderManager getInstance()
	{
		if (!instance)
		{
			instance = (DarthVaderManager)UnityEngine.Object.FindObjectOfType(typeof(DarthVaderManager));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active DarthVaderManager script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void Start()
	{
		xwingTransform = xwing.transform;
		cameraTransform = mainCamera.transform;
		leftLC = (DarthLaserControl)leftLaser.GetComponent("DarthLaserControl");
		rightLC = (DarthLaserControl)rightLaser.GetComponent("DarthLaserControl");
		trenchContainerCount = 0;
		sm = SettingsManager.getInstance();
		xm = XwingManager.getInstance();
		xfc = XWingFlightControls.getInstance();
	}

	public void initDarthLockAndArea()
	{
		lockTime = DarthVaderChaseLevelSettings.getInstance().darthTargetLockTime;
		targetArea = DarthVaderChaseLevelSettings.getInstance().darthTargetLockArea * 2.5f;
	}

	public IEnumerator fireLasers()
	{
		return new fireLasers_0024282(this).GetEnumerator();
	}

	private IEnumerator loopCheckTarget()
	{
		return new loopCheckTarget_0024283(this).GetEnumerator();
	}

	public void checkDarthTarget()
	{
		camWorld = mainCamera.WorldToScreenPoint(xwingTransform.position);
		sqrLen = getDistance(new Vector2(camWorld.x, camWorld.y), new Vector2(ScreenInfo.swHalf, ScreenInfo.shHalf));
		if (sqrLen < targetArea && !inLock)
		{
			inLock = true;
			StartCoroutine_Auto(stillInLockCheck());
		}
		else if (!(sqrLen < targetArea) && inLock)
		{
			inLock = false;
		}
	}

	private int getDistance(Vector2 pos1, Vector2 pos2)
	{
		checked
		{
			d1 = (int)unchecked(pos2.x - pos1.x);
			d1 = ((d1 >= 0) ? d1 : (d1 * -1));
			d2 = (int)unchecked(pos2.y - pos1.y);
			d2 = ((d2 >= 0) ? d2 : (d2 * -1));
			return d1 + d2;
		}
	}

	private IEnumerator stillInLockCheck()
	{
		return new stillInLockCheck_0024284(this).GetEnumerator();
	}

	public void resetForRollIn()
	{
		playedForceIsStrong = false;
		trenchContainerCount = 0;
	}

	public void handleTrenchSectionMove(TrenchSectionMoveEvent e)
	{
		if (!playedForceIsStrong && (TrenchContainerSettings.currentSection == TrenchContainerSettings.DARTH_VADER_CHASE_SECTION || TrenchRunArcadeGameManager.getInstance().isDarthVaderChasing))
		{
			checked
			{
				trenchContainerCount++;
			}
			if (!((float)trenchContainerCount < Mathf.Floor((float)sm.darthVaderChaseLevelSettings.levelDistance * 0.5f)))
			{
				playedForceIsStrong = true;
				SoundEngine.getInstance().StartCoroutine_Auto(SoundEngine.getInstance().playTheForceIsStrongWithThisOne());
			}
		}
	}

	public void handleLevelChange(int previousLevel)
	{
		if (!isChangingLevels)
		{
			isChangingLevels = true;
			if (TrenchContainerSettings.currentSection == TrenchContainerSettings.SHOW_DARTH_VADER || TrenchContainerSettings.currentSection == TrenchContainerSettings.TRENCH_ARCADE_SUBLEVEL_START_WITH_VADER)
			{
				UIManager.getInstance().canToggleCockpit = false;
				XWingFlightControls.getInstance().switchDarthVaderView(value: true);
				StartCoroutine_Auto(finalizeShowCockpit());
			}
			else if (TrenchContainerSettings.currentSection == TrenchContainerSettings.HIDE_DARTH_VADER)
			{
				GameEngine.canUpdateDarthVader = false;
				UIManager.getInstance().hideCockpit(UIManager.COCKPIT_DARTH);
				StartCoroutine_Auto(finalizeHideCockpit());
			}
			isChangingLevels = false;
		}
	}

	private IEnumerator finalizeShowCockpit()
	{
		return new finalizeShowCockpit_0024308(this).GetEnumerator();
	}

	private IEnumerator finalizeHideCockpit()
	{
		return new finalizeHideCockpit_0024309().GetEnumerator();
	}

	public void Main()
	{
	}
}
