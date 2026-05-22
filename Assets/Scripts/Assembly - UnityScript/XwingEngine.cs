using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class XwingEngine : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class updateFlicker_0024453 : GenericGenerator<WaitForSeconds>
	{
		internal XwingEngine _0024self_1433;

		public updateFlicker_0024453(XwingEngine self_)
		{
			_0024self_1433 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1433);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class init_0024454 : GenericGenerator<WaitForSeconds>
	{
		internal XwingEngine _0024self_1431;

		public init_0024454(XwingEngine self_)
		{
			_0024self_1431 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1431);
		}
	}

	private Color clr;

	public Material mat;

	private float rAlpha;

	private float rWait;

	public void Start()
	{
		clr = mat.GetColor("_TintColor");
		StartCoroutine_Auto(init());
	}

	private IEnumerator init()
	{
		return new init_0024454(this).GetEnumerator();
	}

	private IEnumerator updateFlicker()
	{
		return new updateFlicker_0024453(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
