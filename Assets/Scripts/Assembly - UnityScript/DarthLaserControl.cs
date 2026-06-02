using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class DarthLaserControl : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class showLaser_0024281 : GenericGenerator<WaitForSeconds>
	{
		internal DarthLaserControl _0024self_954;

		public showLaser_0024281(DarthLaserControl self_)
		{
			_0024self_954 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_954);
		}
	}

	public Camera mainCamera;

	private Renderer thisRenderer;

	public bool isShowingLaser;

	public DarthLaserControl()
	{
		isShowingLaser = false;
	}

	public void Start()
	{
		thisRenderer = transform.GetComponent<Renderer>();
		resetLaser();
	}

	public void resetLaser()
	{
		thisRenderer.enabled = false;
	}

	public IEnumerator showLaser()
	{
		return new showLaser_0024281(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
