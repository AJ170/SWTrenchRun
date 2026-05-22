using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class ControlsDisplay : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class setIsWaiting_0024318 : GenericGenerator<WaitForSeconds>
	{
		internal ControlsDisplay _0024self_1086;

		public setIsWaiting_0024318(ControlsDisplay self_)
		{
			_0024self_1086 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1086);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class doFadeOut_0024319 : GenericGenerator<WaitForSeconds>
	{
		internal ControlsDisplay _0024self_1084;

		public doFadeOut_0024319(ControlsDisplay self_)
		{
			_0024self_1084 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1084);
		}
	}

	private static ControlsDisplay instance;

	public Texture2D texture;

	public static bool doShowControls = false;

	private float alpha;

	private bool doFade;

	private bool doFadeIn;

	public bool isWaiting;

	public ControlsDisplay()
	{
		alpha = 0f;
		doFade = false;
		doFadeIn = false;
		isWaiting = true;
	}

	public static ControlsDisplay getInstance()
	{
		if (!instance)
		{
			instance = (ControlsDisplay)UnityEngine.Object.FindObjectOfType(typeof(ControlsDisplay));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active ControlsDisplay script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void Start()
	{
		alpha = 0f;
	}

	public void showControls()
	{
		Radar.canShowRadar = false;
		doShowControls = true;
		doFade = false;
		alpha = 0f;
		doFadeIn = true;
		StartCoroutine_Auto(doFadeOut());
	}

	private IEnumerator doFadeOut()
	{
		return new doFadeOut_0024319(this).GetEnumerator();
	}

	private IEnumerator setIsWaiting()
	{
		return new setIsWaiting_0024318(this).GetEnumerator();
	}

	private void finalize()
	{
		GameEngine.canTiesFly = true;
		GameEngine.canDoUIUpdate = true;
		UnityEngine.Object.Destroy(this);
	}

	public void OnGUI()
	{
		if (!doShowControls)
		{
			return;
		}
		float a = alpha;
		Color color = GUI.color;
		color.a = a;
		Color color3 = GUI.color = color;
		GUI.BeginGroup(new Rect((float)Screen.width * 0.5f - 405f, (float)Screen.height * 0.5f - 270f, 810f, 540f));
		GUI.DrawTexture(new Rect(0f, 0f, 810f, 540f), texture);
		GUI.EndGroup();
		if (doFade)
		{
			alpha -= 0.025f;
			if (!(alpha > 0.02f))
			{
				alpha = 0f;
				float a2 = alpha;
				Color color4 = GUI.color;
				color4.a = a2;
				Color color6 = GUI.color = color4;
				doShowControls = false;
				finalize();
			}
		}
		else if (doFadeIn)
		{
			alpha += 0.025f;
			if (!(alpha < 0.99f))
			{
				alpha = 1f;
				float a3 = alpha;
				Color color7 = GUI.color;
				color7.a = a3;
				Color color9 = GUI.color = color7;
			}
		}
		if (Input.GetMouseButtonDown(0) && doShowControls && alpha > 0.98f)
		{
			isWaiting = false;
		}
		GUI.depth = 0;
	}

	public void Main()
	{
	}
}
