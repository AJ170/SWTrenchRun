using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class AnimatedTextureUV : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class doBlink_0024424 : GenericGenerator<WaitForSeconds>
	{
		internal AnimatedTextureUV _0024self_952;

		public doBlink_0024424(AnimatedTextureUV self_)
		{
			_0024self_952 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_952);
		}
	}

	public float uOffset;

	public float vOffset;

	public float frameDelay;

	public bool isAbleToBlink;

	private float lastFrameTime;

	private Vector2 offset;

	public AnimatedTextureUV()
	{
		uOffset = 0.5f;
		vOffset = 0f;
		frameDelay = 3f;
		isAbleToBlink = true;
		lastFrameTime = 0f;
		offset = new Vector2(0f, 0f);
	}

	public void Start()
	{
		StartCoroutine_Auto(doBlink());
	}

	public IEnumerator doBlink()
	{
		return new doBlink_0024424(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
