using Boo.Lang.Runtime;
using System;

[Serializable]
public class HanSoloLevelSettings : TrenchRunLevelSettings
{
	private static HanSoloLevelSettings _instance;

	public HanSoloLevelSettings()
	{
		cameraFarPlane = 500f;
	}

	public new static HanSoloLevelSettings getInstance()
	{
		if (RuntimeServices.EqualityOperator(_instance, null))
		{
			_instance = new HanSoloLevelSettings();
		}
		return _instance;
	}

	public override void Main()
	{
	}
}
