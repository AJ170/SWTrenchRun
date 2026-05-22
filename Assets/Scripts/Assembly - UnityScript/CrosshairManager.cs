using System;
using UnityEngine;

[Serializable]
public class CrosshairManager : MonoBehaviour
{
	private static CrosshairManager instance;

	public Material mat;

	public Texture2D laserCrosshair;

	public Texture2D torpedoCrosshair;

	public static CrosshairManager getInstance()
	{
		if (!instance)
		{
			instance = (CrosshairManager)UnityEngine.Object.FindObjectOfType(typeof(CrosshairManager));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active CrosshairManager script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void Start()
	{
		mat.SetTexture("_MainTex", laserCrosshair);
	}

	public void swapCrosshairs()
	{
		if (LaserManager.MODE == LaserManager.MODE_TORPEDOES)
		{
			mat.SetTexture("_MainTex", torpedoCrosshair);
		}
		else
		{
			mat.SetTexture("_MainTex", laserCrosshair);
		}
	}

	public void Main()
	{
	}
}
