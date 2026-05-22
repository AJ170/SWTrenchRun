using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class GameDemoVideo : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class waitOnMovieEnd_0024228 : GenericGenerator<WaitForSeconds>
	{
		internal GameDemoVideo _0024self_982;

		public waitOnMovieEnd_0024228(GameDemoVideo self_)
		{
			_0024self_982 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_982);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class StartVideo_0024229 : GenericGenerator<WaitForSeconds>
	{
		internal GameDemoVideo _0024self_980;

		public StartVideo_0024229(GameDemoVideo self_)
		{
			_0024self_980 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_980);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class checkLoad_0024425 : GenericGenerator<WaitForSeconds>
	{
		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024();
		}
	}

	public bool didCancel;

	public GUITexture mainBG;

	private MovieTexture movieTexture;

	private GUITexture guiT;

	public float videoScale;

	public GameDemoVideo()
	{
		didCancel = false;
		videoScale = 0.5f;
	}

	public void Awake()
	{
		MainMenu.getInstance().gameDemoVideo = this;
		guiT = (GUITexture)gameObject.AddComponent(typeof(GUITexture));
		int num = -405;
		Rect pixelInset = guiT.pixelInset;
		float num3 = pixelInset.x = num;
		Rect rect2 = guiT.pixelInset = pixelInset;
		int num4 = -270;
		Rect pixelInset2 = guiT.pixelInset;
		float num6 = pixelInset2.y = num4;
		Rect rect4 = guiT.pixelInset = pixelInset2;
		int num7 = 810;
		Rect pixelInset3 = guiT.pixelInset;
		float num9 = pixelInset3.width = num7;
		Rect rect6 = guiT.pixelInset = pixelInset3;
		int num10 = 540;
		Rect pixelInset4 = guiT.pixelInset;
		float num12 = pixelInset4.height = num10;
		Rect rect8 = guiT.pixelInset = pixelInset4;
	}

	public void Start()
	{
	}

	public IEnumerator checkLoad()
	{
		return new checkLoad_0024425().GetEnumerator();
	}

	public IEnumerator StartVideo()
	{
		return new StartVideo_0024229(this).GetEnumerator();
	}

	private IEnumerator waitOnMovieEnd()
	{
		return new waitOnMovieEnd_0024228(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
