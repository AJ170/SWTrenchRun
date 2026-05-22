using Boo.Lang.Runtime;
using System;

[Serializable]
public class ObstacleLevelSettings : TrenchRunLevelSettings
{
	private static ObstacleLevelSettings _instance;

	public int obstacleCount;

	public ObstacleLevelSettings()
	{
		obstacleCount = 7;
		cameraFarPlane = 500f;
	}

	public new static ObstacleLevelSettings getInstance()
	{
		if (RuntimeServices.EqualityOperator(_instance, null))
		{
			_instance = new ObstacleLevelSettings();
		}
		return _instance;
	}

	public override void Main()
	{
	}
}
