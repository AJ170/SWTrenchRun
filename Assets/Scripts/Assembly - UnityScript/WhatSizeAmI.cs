using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class WhatSizeAmI : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class speedTestVector2_0024449 : GenericGenerator<object>
	{
		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024();
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class speedTest_0024450 : GenericGenerator<object>
	{
		internal WhatSizeAmI _0024self_1332;

		public speedTest_0024450(WhatSizeAmI self_)
		{
			_0024self_1332 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1332);
		}
	}

	private int d1;

	private int d2;

	public void Start()
	{
		UnityEngine.Debug.Log("Level: " + getLevelFromRank(10));
	}

	private int getLevelFromRank(int rankValue)
	{
		string text = "10";
		if (text == rankValue.ToString())
		{
			return int.Parse(text);
		}
		return -1;
	}

	public IEnumerator speedTestVector2()
	{
		return new speedTestVector2_0024449().GetEnumerator();
	}

	public IEnumerator speedTest()
	{
		return new speedTest_0024450(this).GetEnumerator();
	}

	private float getDistance(Vector2 pos1, Vector2 pos2)
	{
		checked
		{
			d1 = (int)unchecked(pos2.x - pos1.x);
			d1 = ((d1 >= 0) ? d1 : (d1 * -1));
			d2 = (int)unchecked(pos2.y - pos1.y);
			d2 = ((d2 >= 0) ? d2 : (d2 * -1));
			return d1 + d2;
		}
	}

	public void Main()
	{
	}
}
