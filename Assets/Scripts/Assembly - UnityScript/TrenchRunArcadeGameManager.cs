using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class TrenchRunArcadeGameManager : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class cleanupTFM_0024301 : GenericGenerator<WaitForSeconds>
	{
		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024();
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class levelComplete_0024306 : GenericGenerator<WaitForSeconds>
	{
		internal TrenchRunArcadeGameManager _0024self_1255;

		public levelComplete_0024306(TrenchRunArcadeGameManager self_)
		{
			_0024self_1255 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1255);
		}
	}

	private static TrenchRunArcadeGameManager _instance = null;

	public bool isDarthVaderChasing;

	public int tiesDestroyed;

	private SettingsManager sm;

	private TieFlightManager tfm;

	private ScoreManager scoreManager;

	private int currentSubLevel;

	public TrenchRunArcadeGameManager()
	{
		isDarthVaderChasing = false;
		tiesDestroyed = 0;
		currentSubLevel = 0;
	}

	public static TrenchRunArcadeGameManager getInstance()
	{
		if (!_instance)
		{
			_instance = (TrenchRunArcadeGameManager)UnityEngine.Object.FindObjectOfType(typeof(TrenchRunArcadeGameManager));
			if (!_instance)
			{
				UnityEngine.Debug.LogWarning("There needs to be one active TrenchRunArcadeGameManager script on a GameObject in your scene.");
			}
		}
		return _instance;
	}

	public void initializeSettings()
	{
		sm = SettingsManager.getInstance();
		scoreManager = ScoreManager.getInstance();
		sm.trenchRunArcadeSettings.resetSubLevelCountToZero();
		currentSubLevel = sm.trenchRunArcadeSettings.getCurrentTrenchRunArcadeSubLevel();
		if (SettingsDelegate.gameLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			isDarthVaderChasing = false;
			sm.dogFightArcadeSettings.startingDogFightArcadeSubLevel = sm.trenchRunArcadeSettings.startingTrenchRunArcadeSubLevel;
			sm.dogFightArcadeSettings.resetSubLevelCountToZero();
			tfm = TieFlightManager.getInstance();
			YWingManager.getInstance().enableYWings();
			HanSoloGameManager.gameMode = HanSoloGameManager.GAME_MODE_CANNONS;
			TieFlightManager.getInstance().StartCoroutine_Auto(TieFlightManager.getInstance().startTrickleFactory());
			updateMultipliersInArcadeLevel();
			tiesDestroyed = 0;
			finalizeLeadDetection();
		}
		else if (SettingsDelegate.gameLevel == GameLevels.TRENCH_RUN_ARCADE)
		{
			if (sm.trenchRunArcadeSettings.startingTrenchRunArcadeSubLevel % sm.trenchRunArcadeSettings.darthFrequency == 0)
			{
				isDarthVaderChasing = true;
				updateXwingSpeed();
				sm.trenchRunArcadeSettings.setLevelDuration();
			}
			else
			{
				isDarthVaderChasing = false;
			}
			updateMultipliersInArcadeLevel();
		}
		UnityEngine.Debug.Log("CURRENT TR/HanSolo LEVEL: " + sm.trenchRunArcadeSettings.getCurrentTrenchRunArcadeSubLevel() + ", " + sm.trenchRunArcadeSettings.startingTrenchRunArcadeSubLevel);
	}

	private void finalizeLeadDetection()
	{
		LeadDetection.instance.StartCoroutine_Auto(LeadDetection.instance.updateTieSpeed());
	}

	private IEnumerator cleanupTFM()
	{
		return new cleanupTFM_0024301().GetEnumerator();
	}

	public IEnumerator levelComplete()
	{
		return new levelComplete_0024306(this).GetEnumerator();
	}

	private void updateXwingSpeed()
	{
		float speed = sm.trenchRunArcadeSettings.startingXwingSpeed + (float)checked(currentSubLevel * sm.trenchRunArcadeSettings.xWingSpeedMultiplier);
		sm.xwingSettings.setSpeed(speed);
		sm.trenchRunArcadeSettings.currentXwingSpeed = sm.xwingSettings.maxSpeed;
		UnityEngine.Debug.Log("-------------------=========== XWING SPEED: starting: " + sm.trenchRunArcadeSettings.startingXwingSpeed + ", " + sm.trenchRunArcadeSettings.currentXwingSpeed + ", " + sm.trenchRunArcadeSettings.getCurrentTrenchRunArcadeSubLevel() + ", MULT: " + sm.trenchRunArcadeSettings.xWingSpeedMultiplier);
		XWingFlightControls.getInstance().forwardVelocity = sm.trenchRunArcadeSettings.currentXwingSpeed;
		XWingFlightControls.getInstance().brakeVelocity = sm.xwingSettings.minSpeed;
		sm.dogFightLevelSettings.tieFighterSpeed = sm.trenchRunArcadeSettings.currentXwingSpeed;
		sm.xwingSettings.updateChaseCamSettings();
		XWingFlightControls.getInstance().cameraFollowDistance = sm.xwingSettings.cameraChaseDistance;
		XWingFlightControls.getInstance().cockpitChaseDistance = sm.xwingSettings.cockpitChaseDistance;
		XWingFlightControls.getInstance().darthVaderDistance = sm.xwingSettings.darthChaseDistance;
	}

	private void updateTieFighterMultipliers()
	{
		sm.dogFightLevelSettings.tieFighterSensitivity = sm.dogFightArcadeSettings.tieFighterSensitivity + (float)currentSubLevel * sm.dogFightArcadeSettings.tieFighterSensitivityMultiplier;
		sm.dogFightLevelSettings.tieFighterSensitivity = Mathf.Clamp(sm.dogFightLevelSettings.tieFighterSensitivity, 0.1f, 0.4f);
		float num = (float)sm.dogFightArcadeSettings.getCurrentDogFightArcadeSubLevel() * sm.dogFightArcadeSettings.nextTieFighterTargetRangeMultiplier;
		num = Mathf.Max(sm.dogFightArcadeSettings.nextTieFighterTargetRange.x - num, sm.dogFightArcadeSettings.minNextTieFighterTargetRangeX);
		float num2 = (float)sm.dogFightArcadeSettings.getCurrentDogFightArcadeSubLevel() * sm.dogFightArcadeSettings.nextTieFighterTargetRangeMultiplier;
		num2 = Mathf.Max(sm.dogFightArcadeSettings.nextTieFighterTargetRange.y - num2, sm.dogFightArcadeSettings.minNextTieFighterTargetRangeY);
		sm.dogFightLevelSettings.nextTieFighterTargetRange = new Vector2(num, num2);
		checked
		{
			sm.dogFightLevelSettings.tieFighterTargetingAngle = (int)Mathf.Clamp(unchecked((float)currentSubLevel * sm.dogFightArcadeSettings.tieFighterTargetingAngleMultiplier), 45f, 120f);
			sm.dogFightLevelSettings.tieFiringAngle = currentSubLevel * 2;
			sm.dogFightLevelSettings.tieFiringAngle = Mathf.Clamp(sm.dogFightLevelSettings.tieFiringAngle, 5f, 50f);
			UnityEngine.Debug.Log("MULTIPLIERS: xwingSpeed: " + sm.dogFightArcadeSettings.currentXwingSpeed + ", targetRange: " + sm.dogFightLevelSettings.nextTieFighterTargetRange.ToString() + ", TARGETING ANGLE: " + sm.dogFightLevelSettings.tieFighterTargetingAngle + ", TIE FIRING ANGLE: " + sm.dogFightLevelSettings.tieFiringAngle);
		}
	}

	public void updateMultipliersInArcadeLevel()
	{
		currentSubLevel = sm.trenchRunArcadeSettings.getCurrentTrenchRunArcadeSubLevel();
		if (GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
		{
		}
		if (!isDarthVaderChasing)
		{
			UnityEngine.Debug.Log("DARTH NOT CHASING");
			updateXwingSpeed();
			sm.trenchRunArcadeSettings.setLevelDuration();
		}
		else
		{
			UnityEngine.Debug.Log("DARTH IS CHASING");
			sm.trenchRunArcadeSettings.darthTargetLockTime = sm.trenchRunArcadeSettings.darthTargetLockTime - Mathf.Floor(currentSubLevel / 3) * 0.01f * 2.5f;
			sm.trenchRunArcadeSettings.darthTargetLockTime = Mathf.Clamp(sm.trenchRunArcadeSettings.darthTargetLockTime, 0.3f, 0.75f);
			DarthVaderManager.getInstance().lockTime = sm.trenchRunArcadeSettings.darthTargetLockTime;
			sm.trenchRunArcadeSettings.darthTargetLockArea = sm.trenchRunArcadeSettings.darthTargetLockArea + (float)checked(currentSubLevel * 3);
			sm.trenchRunArcadeSettings.darthTargetLockArea = Mathf.Clamp(sm.trenchRunArcadeSettings.darthTargetLockArea, 50f, 150f);
			DarthVaderManager.getInstance().targetArea = sm.trenchRunArcadeSettings.darthTargetLockArea;
			UnityEngine.Debug.Log("=================NEW DARTH SETTINGS: " + sm.trenchRunArcadeSettings.darthTargetLockTime + " | area: " + sm.trenchRunArcadeSettings.darthTargetLockArea);
		}
		if (SettingsDelegate.gameLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			updateTieFighterMultipliers();
		}
		if (sm.trenchRunArcadeSettings.startingTrenchRunArcadeSubLevel == sm.trenchRunArcadeSettings.getCurrentTrenchRunArcadeSubLevel())
		{
			XwingManager.getInstance().xwingLives = sm.xwingSettings.livesCount;
		}
		else
		{
			XwingManager.getInstance().xwingLives = Mathf.Clamp(checked(XwingManager.getInstance().xwingLives + 1), 1, 5);
		}
		XwingManager.getInstance().shieldHits = sm.xwingSettings.shieldHitCount;
		XwingManager.getInstance().canR2Yeow = true;
		ShieldsDisplay.getInstance().updateDisplay();
	}

	public void Main()
	{
	}
}
