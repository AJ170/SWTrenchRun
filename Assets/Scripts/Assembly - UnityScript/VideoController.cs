using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class VideoController : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class waitOnMovieEnd_0024430 : GenericGenerator<WaitForSeconds>
	{
		internal VideoController _0024self_1082;

		public waitOnMovieEnd_0024430(VideoController self_)
		{
			_0024self_1082 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1082);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class StartVideo_0024431 : GenericGenerator<WaitForSeconds>
	{
		internal VideoController _0024self_1080;

		public StartVideo_0024431(VideoController self_)
		{
			_0024self_1080 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1080);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class checkLoad_0024432 : GenericGenerator<object>
	{
		internal VideoController _0024self_1066;

		public checkLoad_0024432(VideoController self_)
		{
			_0024self_1066 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1066);
		}
	}

	public GameObject failure;

	public GameObject success;

	private MovieTexture movieTexture;

	private bool didCancel;

	private GUITexture guiT;

	public float successScale;

	public float failureScale;

	public VideoController()
	{
		didCancel = false;
		successScale = 0.5f;
		failureScale = 0.5f;
	}

	public void Awake()
	{
	}

	public void OnGUI()
	{
		if (Input.GetMouseButtonDown(0))
		{
			didCancel = true;
			movieTexture.Stop();
		}
	}

	public void Start()
	{
		StartCoroutine_Auto(checkLoad());
	}

	public IEnumerator checkLoad()
	{
		return new checkLoad_0024432(this).GetEnumerator();
	}

	public IEnumerator StartVideo()
	{
		return new StartVideo_0024431(this).GetEnumerator();
	}

	private IEnumerator waitOnMovieEnd()
	{
		return new waitOnMovieEnd_0024430(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
