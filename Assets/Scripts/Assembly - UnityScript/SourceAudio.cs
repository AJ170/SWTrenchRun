using System;
using UnityEngine;

[Serializable]
public class SourceAudio
{
	public string path;

	public GameObject gameObject;

	public float time;

	public bool doFadeIn;

	public bool doFadeOut;

	public bool isIntro;

	public bool loopWhenPlayed;

	public bool isPaused;

	public SourceAudio(string path, bool audioIsIntro, bool loopWhenPlayed, bool doFadeIn, bool doFadeOut)
	{
		this.doFadeIn = false;
		this.doFadeOut = false;
		isIntro = false;
		this.loopWhenPlayed = false;
		isPaused = false;
		this.path = path;
		gameObject = new GameObject();
		gameObject.AddComponent("AudioSource");
		isIntro = audioIsIntro;
		this.loopWhenPlayed = loopWhenPlayed;
		this.doFadeIn = doFadeIn;
		this.doFadeOut = doFadeOut;
	}

	public void Main()
	{
	}
}
