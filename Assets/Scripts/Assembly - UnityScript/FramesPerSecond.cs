using System;
using UnityEngine;

[Serializable]
public class FramesPerSecond : MonoBehaviour
{
	public float updateInterval;

	private float accum;

	private int frames;

	private float timeleft;

	public FramesPerSecond()
	{
		updateInterval = 0.5f;
		accum = 0f;
		frames = 0;
	}

	public void Start()
	{
		timeleft = updateInterval;
	}

	public void OnGUI()
	{
		timeleft -= Time.deltaTime;
		accum += Time.timeScale / Time.deltaTime;
		checked
		{
			frames++;
		}
		GUI.Box(new Rect(190f, 5f, 100f, 20f), (accum / (float)frames).ToString("f2"));
		timeleft = updateInterval;
		accum = 0f;
		frames = 0;
	}

	public void Main()
	{
	}
}
