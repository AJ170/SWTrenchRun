using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class SurfaceCannonDestroyed : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class destroyLater_0024423 : GenericGenerator<WaitForSeconds>
	{
		internal SurfaceCannonDestroyed _0024self_936;

		public destroyLater_0024423(SurfaceCannonDestroyed self_)
		{
			_0024self_936 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_936);
		}
	}

	public void Start()
	{
		StartCoroutine_Auto(destroyLater());
	}

	private IEnumerator destroyLater()
	{
		return new destroyLater_0024423(this).GetEnumerator();
	}

	public void killNow()
	{
		UnityEngine.Object.Destroy(gameObject);
	}

	public void Main()
	{
	}
}
