using Boo.Lang.Runtime;
using System;

[Serializable]
public class TrenchRunLevelSettings
{
	private static TrenchRunLevelSettings _instance;

	public int rollInDistance;

	public int levelDistance;

	public float cameraFarPlane;

	public XWingSettings xWingSettings;

	public TrenchRunLevelSettings()
	{
		rollInDistance = 1;
	}

	public static TrenchRunLevelSettings getInstance()
	{
		if (RuntimeServices.EqualityOperator(_instance, null))
		{
			_instance = new TrenchRunLevelSettings();
			_instance.xWingSettings = XWingSettings.getInstance();
		}
		return _instance;
	}

	public virtual void Main()
	{
	}
}
