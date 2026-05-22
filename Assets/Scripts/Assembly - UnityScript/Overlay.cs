using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class Overlay : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class show_0024230 : GenericGenerator<WaitForSeconds>
	{
		internal Overlay _0024self_1052;

		public show_0024230(Overlay self_)
		{
			_0024self_1052 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1052);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class hide_0024244 : GenericGenerator<WaitForSeconds>
	{
		internal Overlay _0024self_1048;

		public hide_0024244(Overlay self_)
		{
			_0024self_1048 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1048);
		}
	}

	public GUITexture overlay;

	public bool showing;

	private float alpha;

	private int sw;

	private int sh;

	public Overlay()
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
		return new hide_0024244(this).GetEnumerator();
	}

	public IEnumerator show()
	{
		return new show_0024230(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
