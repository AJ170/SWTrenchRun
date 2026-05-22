using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class Iphone : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class show_0024234 : GenericGenerator<WaitForSeconds>
	{
		internal Iphone _0024self_996;

		public show_0024234(Iphone self_)
		{
			_0024self_996 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_996);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class hide_0024240 : GenericGenerator<WaitForSeconds>
	{
		internal Iphone _0024self_994;

		public hide_0024240(Iphone self_)
		{
			_0024self_994 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_994);
		}
	}

	public bool showing;

	private float alpha;

	private int sw;

	private int sh;

	public Iphone()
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
		return new hide_0024240(this).GetEnumerator();
	}

	public IEnumerator show()
	{
		return new show_0024234(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
