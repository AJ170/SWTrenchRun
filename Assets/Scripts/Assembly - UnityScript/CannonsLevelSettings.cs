using Boo.Lang.Runtime;
using System;

[Serializable]
public class CannonsLevelSettings : TrenchRunLevelSettings
{
	private static CannonsLevelSettings _instance;

	public int obstacleCount;

	public int cannonCount;

	public CannonsLevelSettings()
	{
		obstacleCount = 7;
		cannonCount = 3;
		cameraFarPlane = 500f;
	}

	public new static CannonsLevelSettings getInstance()
	{
		if (RuntimeServices.EqualityOperator(_instance, null))
		{
			_instance = new CannonsLevelSettings();
		}
		return _instance;
	}

	public override void Main()
	{
	}
}
