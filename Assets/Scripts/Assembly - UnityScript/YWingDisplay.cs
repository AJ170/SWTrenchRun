using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class YWingDisplay : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class show_0024298 : GenericGenerator<WaitForSeconds>
	{
		internal YWingDisplay _0024self_1257;

		public show_0024298(YWingDisplay self_)
		{
			_0024self_1257 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1257);
		}
	}

	private static YWingDisplay instance;

	public Texture2D defendTexture;

	protected float aT;

	public YWingDisplay()
	{
		aT = 0f;
	}

	public static YWingDisplay getInstance()
	{
		return instance;
	}

	public void OnGUI()
	{
		if (aT > 0f)
		{
			GUI.depth = 1000;
			float a = aT;
			Color color = GUI.color;
			color.a = a;
			Color color3 = GUI.color = color;
			GUI.DrawTexture(new Rect(checked(Screen.width - defendTexture.width) / 2, checked(Screen.height - defendTexture.height) / 2, defendTexture.width, defendTexture.height), defendTexture);
			int num = 1;
			Color color4 = GUI.color;
			color4.a = num;
			Color color6 = GUI.color = color4;
		}
	}

	public IEnumerator show()
	{
		return new show_0024298(this).GetEnumerator();
	}

	protected void transitionShow()
	{
	}

	public void Awake()
	{
		instance = this;
	}

	public void Update()
	{
	}

	public void Main()
	{
	}
}
