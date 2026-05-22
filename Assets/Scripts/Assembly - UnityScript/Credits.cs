using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class Credits : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class show_0024236 : GenericGenerator<WaitForSeconds>
	{
		internal Credits _0024self_974;

		public show_0024236(Credits self_)
		{
			_0024self_974 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_974);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class hide_0024242 : GenericGenerator<WaitForSeconds>
	{
		internal Credits _0024self_972;

		public hide_0024242(Credits self_)
		{
			_0024self_972 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_972);
		}
	}

	public Texture2D overlay;

	public bool showing;

	private float alpha;

	private int sw;

	private int sh;

	public Credits()
	{
		showing = false;
		alpha = 0f;
		sw = 810;
		sh = 540;
	}

	public void OnGUI()
	{
		GUI.depth = 2;
		float a = alpha;
		Color color = GUI.color;
		color.a = a;
		Color color3 = GUI.color = color;
		GUI.BeginGroup(new Rect((float)Screen.width * 0.5f - 405f, (float)Screen.height * 0.5f - 270f, 810f, 540f));
		GUI.DrawTexture(new Rect(0f, 0f, sw, sh), overlay);
		GUI.EndGroup();
		if (alpha != 0f)
		{
		}
	}

	private void finalizeHide()
	{
		alpha = 0f;
		MainMenu.getInstance().handleHideComplete();
	}

	private void finalizeShow()
	{
		alpha = 1f;
		MainMenu.getInstance().handleShowComplete();
	}

	public IEnumerator hide()
	{
		return new hide_0024242(this).GetEnumerator();
	}

	public IEnumerator show()
	{
		return new show_0024236(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
