using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class GamePreloader : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class preloadLevel_0024433 : GenericGenerator<AsyncOperation>
	{
		internal int _0024level1261;

		public preloadLevel_0024433(int level)
		{
			_0024level1261 = level;
		}

		public override IEnumerator<AsyncOperation> GetEnumerator()
		{
			return new _0024(_0024level1261);
		}
	}

	public static IEnumerator preloadLevel(int level)
	{
		return new preloadLevel_0024433(level).GetEnumerator();
	}

	public void Main()
	{
	}
}
