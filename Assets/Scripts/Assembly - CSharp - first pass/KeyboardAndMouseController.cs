using UnityEngine;

public class KeyboardAndMouseController : IXWingController
{
	private float width = 810f;

	private float height = 540f;

	public float swHalf;

	public float shHalf;

	public static float screenPosX;

	public static float screenPosY;

	private float rX;

	private float rY;

	private float sw;

	private float sh;

	private float px;

	private float py;

	public KeyboardAndMouseController()
	{
		swHalf = width * 0.5f;
		shHalf = height * 0.5f;
	}

	public Vector3 GetAcceleration()
	{
		sw = width;
		sh = height;
		screenPosX += UnityEngine.Input.GetAxis("Mouse X");
		screenPosX = Mathf.Clamp(screenPosX, 0f - swHalf, swHalf);
		screenPosY += UnityEngine.Input.GetAxis("Mouse Y");
		screenPosY = Mathf.Clamp(screenPosY, 0f - shHalf, shHalf);
		if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			rX = Mathf.Clamp(screenPosX, -20f, 20f);
			rY = Mathf.Clamp(screenPosY, -20f, 20f);
		}
		else
		{
			rX = screenPosX;
			rY = screenPosY;
		}
		if (rX < sw && rX > 0f - sw && rY < sh && rY > 0f - sh)
		{
			if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
			{
				px = rX / sw * 17.5f;
				py = rY / sh * 17.5f;
			}
			else
			{
				px = rX / sw * 20f;
				py = rY / sh * 20f;
			}
			return new Vector3(py, px, 0f);
		}
		return Vector3.zero;
	}

	public void Dispose()
	{
	}
}
