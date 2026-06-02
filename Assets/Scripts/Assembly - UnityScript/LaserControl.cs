using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class LaserControl : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class flyLight_0024360 : GenericGenerator<WaitForSeconds>
	{
		internal LaserControl _0024self_1354;

		public flyLight_0024360(LaserControl self_)
		{
			_0024self_1354 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1354);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class playBlast_0024361 : GenericGenerator<WaitForSeconds>
	{
		internal LaserControl _0024self_1350;

		public playBlast_0024361(LaserControl self_)
		{
			_0024self_1350 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1350);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class showLaser_0024362 : GenericGenerator<WaitForSeconds>
	{
		internal LaserControl _0024self_1348;

		public showLaser_0024362(LaserControl self_)
		{
			_0024self_1348 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1348);
		}
	}

	public GameObject xwing;

	public BoxCollider boxCollider;

	public Light laserLight;

	private Vector3 originalSize;

	private Vector3 originalCenter;

	private Vector3 originalPosition;

	private Transform xwingTransform;

	private Renderer thisRenderer;

	private Transform thisTransform;

	private XWingFlightControls xfc;

	private Transform cameraTransform;

	private Transform laserLightTransform;

	private float originalLightZ;

	private int layerMask;

	public Light blastLight;

	public bool isShowingLaser;

	private float intensity;

	private bool cancelled;

	private bool isFlyingLight;

	private bool doInteruptFlight;

	private float flightDistance;

	public LaserControl()
	{
		layerMask = ((8 << 8) | (10 << 8) | (12 << 8));
		isShowingLaser = false;
		intensity = 1.75f;
		cancelled = false;
		isFlyingLight = false;
		doInteruptFlight = false;
	}

	public void Start()
	{
		thisRenderer = transform.GetComponent<Renderer>();
		thisTransform = transform;
		resetLaser();
		initLightColor();
	}

	public void initLightColor()
	{
		if (SettingsDelegate.gameLevel != GameLevels.DOG_FIGHT && SettingsDelegate.gameLevel != GameLevels.DOG_FIGHT_ARCADE && SettingsDelegate.gameLevel != GameLevels.ESCAPE)
		{
			laserLightTransform = laserLight.transform;
			Vector3 localPosition = laserLightTransform.localPosition;
			originalLightZ = localPosition.z;
			laserLight.enabled = false;
			laserLight.range = 100f;
			laserLight.intensity = 1.75f;
			if ((bool)blastLight)
			{
				blastLight.enabled = false;
				blastLight.range = 100f;
				blastLight.intensity = 1.75f;
				Light light = blastLight;
				Color color = laserLight.color;
				float r = color.r;
				Color color2 = laserLight.color;
				float g = color2.g;
				Color color3 = laserLight.color;
				float b = color3.b;
				Color color4 = laserLight.color;
				light.color = new Color(r, g, b, color4.a);
			}
		}
	}

	public void resetLaser()
	{
		thisRenderer.enabled = false;
	}

	public IEnumerator showLaser()
	{
		return new showLaser_0024362(this).GetEnumerator();
	}

	private IEnumerator playBlast()
	{
		return new playBlast_0024361(this).GetEnumerator();
	}

	private IEnumerator flyLight()
	{
		return new flyLight_0024360(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
