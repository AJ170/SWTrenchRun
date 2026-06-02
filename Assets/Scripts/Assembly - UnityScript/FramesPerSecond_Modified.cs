using System;
using UnityEngine;

[Serializable]
public class FramesPerSecond_Modified : MonoBehaviour
{
	private static FramesPerSecond_Modified instance;

	private static GameObject go;

	public float updateInterval;

	private float accum;

	private float frames;

	private float timeleft;

	private float output;

	public FramesPerSecond_Modified()
	{
		updateInterval = 0.5f;
		accum = 0f;
		frames = 0f;
		output = 0f;
	}

	public static FramesPerSecond_Modified getInstance()
	{
		if (!instance)
		{
			go = new GameObject();
			go.name = "FPS";
			go.AddComponent<FramesPerSecond_Modified>();
			instance = (FramesPerSecond_Modified)go.GetComponent("FramesPerSecond_Modified");
		}
		return instance;
	}

	public void Start()
	{
		timeleft = updateInterval;
	}

	public void OnGUI()
	{
		timeleft -= Time.deltaTime;
		accum += Time.timeScale / Time.deltaTime;
		frames += 1f;
		GUI.Box(new Rect((float)Screen.width * 0.5f - 50f, 25f, 100f, 20f), output.ToString("f2"));
		if (!(timeleft > 0f))
		{
			output = accum / frames;
			timeleft = updateInterval;
			accum = 0f;
			frames = 0f;
		}
	}

	public void Main()
	{
	}
}
