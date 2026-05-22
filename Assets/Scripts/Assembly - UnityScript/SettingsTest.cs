using System;
using UnityEngine;

[Serializable]
public class SettingsTest : MonoBehaviour
{
	public TrenchRunLevelSettings trls;

	public ObstacleLevelSettings ols;

	public CannonsLevelSettings cls;

	public DarthVaderChaseLevelSettings dvcls;

	public ExhaustPortLevelSettings epls;

	public DogFightLevelSettings dfls;

	public DogFightArcadeSettings dfas;

	public void Start()
	{
		trls = TrenchRunLevelSettings.getInstance();
		ols = ObstacleLevelSettings.getInstance();
		cls = CannonsLevelSettings.getInstance();
		dvcls = DarthVaderChaseLevelSettings.getInstance();
		epls = ExhaustPortLevelSettings.getInstance();
		dfls = DogFightLevelSettings.getInstance();
		dfas = DogFightArcadeSettings.getInstance();
		UnityEngine.Debug.Log("TRLS: " + trls.rollInDistance + ", " + ols.obstacleCount + ", " + cls.cannonCount + ", " + dvcls.darthPositionSensitivity + ", " + epls.exhaustPortBoxColliderSize);
		UnityEngine.Debug.Log("GameLevels: " + GameLevels.DOG_FIGHT_ARCADE);
	}

	public void Main()
	{
	}
}
