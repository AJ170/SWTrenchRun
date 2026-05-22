using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class MoviePlayBack : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class Start_0024428 : GenericGenerator<WaitForSeconds>
	{
		internal MoviePlayBack _0024self_1044;

		public Start_0024428(MoviePlayBack self_)
		{
			_0024self_1044 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1044);
		}
	}

	public MovieTexture movie;

	public IEnumerator Start()
	{
		return new Start_0024428(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
