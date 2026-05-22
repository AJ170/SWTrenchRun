using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class Background : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class show_0024227 : GenericGenerator<WaitForSeconds>
	{
		internal Background _0024self_970;

		public show_0024227(Background self_)
		{
			_0024self_970 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_970);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class hide_0024243 : GenericGenerator<WaitForSeconds>
	{
		internal Background _0024self_966;

		public hide_0024243(Background self_)
		{
			_0024self_966 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_966);
		}
	}

	public GUITexture overlay;

	public bool showing;

	private float alpha;

	private int sw;

	private int sh;

	public Background()
	{
		showing = false;
		alpha = 0f;
		sw = 810;
		sh = 540;
	}

	public void Start()
	{
		int num = 0;
		Color color = overlay.color;
		color.a = num;
		Color color3 = overlay.color = color;
	}

	public IEnumerator hide()
	{
		return new hide_0024243(this).GetEnumerator();
	}

	public IEnumerator show()
	{
		return new show_0024227(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
