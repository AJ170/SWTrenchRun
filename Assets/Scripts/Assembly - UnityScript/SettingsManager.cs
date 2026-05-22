using Boo.Lang.Runtime;
using System;
using UnityEngine;

[Serializable]
public class SettingsManager
{
	private static SettingsManager _instance = null;

	public TrenchRunLevelSettings trenchRunLevelSettings;

	public ObstacleLevelSettings obstacleLevelSettings;

	public HanSoloLevelSettings hanSoloLevelSettings;

	public CannonsLevelSettings cannonsLevelSettings;

	public DarthVaderChaseLevelSettings darthVaderChaseLevelSettings;

	public ExhaustPortLevelSettings exhaustPortLevelSettings;

	public DogFightLevelSettings dogFightLevelSettings;

	public DogFightArcadeSettings dogFightArcadeSettings;

	public TrenchRunArcadeSettings trenchRunArcadeSettings;

	public XWingSettings xwingSettings;

	public XWingFlightControls xfc;

	public bool controlTips;

	public bool goFullScreen;

	public bool showDarthTip;

	public float reclineAngle;

	public bool playInverted;

	public float maxReclineAngle;

	public float minReclineAngle;

	private SettingsDelegate settingsDelegate;

	public SettingsManager()
	{
		controlTips = true;
		goFullScreen = false;
		showDarthTip = false;
		reclineAngle = 0.55f;
		playInverted = false;
		maxReclineAngle = 0.75f;
		minReclineAngle = 0.25f;
	}

	public static SettingsManager getInstance()
	{
		if (RuntimeServices.EqualityOperator(_instance, null))
		{
			_instance = new SettingsManager();
			_instance.startSettingsManager();
		}
		return _instance;
	}

	public void startSettingsManager()
	{
		trenchRunLevelSettings = TrenchRunLevelSettings.getInstance();
		obstacleLevelSettings = ObstacleLevelSettings.getInstance();
		hanSoloLevelSettings = HanSoloLevelSettings.getInstance();
		cannonsLevelSettings = CannonsLevelSettings.getInstance();
		darthVaderChaseLevelSettings = DarthVaderChaseLevelSettings.getInstance();
		exhaustPortLevelSettings = ExhaustPortLevelSettings.getInstance();
		dogFightLevelSettings = DogFightLevelSettings.getInstance();
		dogFightArcadeSettings = DogFightArcadeSettings.getInstance();
		trenchRunArcadeSettings = TrenchRunArcadeSettings.getInstance();
		xwingSettings = XWingSettings.getInstance();
		xfc = XWingFlightControls.getInstance();
		settingsDelegate = new SettingsDelegate();
	}

	public void setRecline()
	{
		reclineAngle = 0.55f;
	}

	public bool initializeSettings()
	{
		GameLevels.currentLevel = SettingsDelegate.gameLevel;
		DifficultySettings.difficulty = SettingsDelegate.difficulty;
		if (SettingsDelegate.gameLevel == GameLevels.ESCAPE)
		{
			ShipModes.shipMode = ShipModes.SHIP_FALCON;
			LaserManager.getInstance().updateLaserMode(LaserManager.MODE_FALCON_LASERS);
		}
		else if (SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT)
		{
			ShipModes.shipMode = ShipModes.SHIP_XWING;
			LaserManager.getInstance().updateLaserMode(LaserManager.MODE_XWING_LASERS);
		}
		else if (SettingsDelegate.gameLevel > GameLevels.DOG_FIGHT && SettingsDelegate.gameLevel <= GameLevels.EXHAUST_PORT)
		{
			UnityEngine.Debug.Log("Should set to XWING_FALCON");
			ShipModes.shipMode = ShipModes.SHIP_XWING_FALCON;
			LaserManager.getInstance().updateLaserMode(LaserManager.MODE_XWING_LASERS);
		}
		else if (SettingsDelegate.gameLevel > GameLevels.EXHAUST_PORT && Application.isEditor)
		{
			if (SettingsDelegate.gameLevel == GameLevels.HAN_SOLO_ARCADE)
			{
				ShipModes.shipMode = ShipModes.SHIP_XWING_FALCON;
			}
			else
			{
				ShipModes.shipMode = ShipModes.SHIP_YWING;
			}
			int shipMode = ShipModes.shipMode;
			if (shipMode == ShipModes.SHIP_XWING)
			{
				LaserManager.getInstance().updateLaserMode(LaserManager.MODE_XWING_LASERS);
			}
			else if (shipMode == ShipModes.SHIP_FALCON)
			{
				LaserManager.getInstance().updateLaserMode(LaserManager.MODE_FALCON_CARGO_LASERS);
			}
			else if (shipMode == ShipModes.SHIP_DARTH_TIE)
			{
				LaserManager.getInstance().updateLaserMode(LaserManager.MODE_TIE_LASERS);
			}
			else if (shipMode == ShipModes.SHIP_TIE_FIGHTER)
			{
				LaserManager.getInstance().updateLaserMode(LaserManager.MODE_TIE_LASERS);
			}
			else if (shipMode == ShipModes.SHIP_YWING)
			{
				LaserManager.getInstance().updateLaserMode(LaserManager.MODE_YWING_LASERS);
			}
			else if (shipMode == ShipModes.SHIP_XWING_FALCON)
			{
				LaserManager.getInstance().updateLaserMode(LaserManager.MODE_XWING_LASERS);
			}
		}
		UnityEngine.Debug.Log("SETTINGS MANAGER ShipMode: " + ShipModes.shipMode + ", LaserManager.mode: " + LaserManager.MODE);
		bool prefs = settingsDelegate.getPrefs();
		GameEngine.getInstance().handleSettingsIntializeComplete();
		return prefs;
	}

	public void setGameOver(bool didQuit)
	{
		settingsDelegate.setGameOver(didQuit);
	}

	public void Main()
	{
	}
}
