using Boo.Lang;
using Boo.Lang.Runtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class LeadDetection : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class startLeadChecking_0024264 : GenericGenerator<WaitForSeconds>
	{
		internal LeadDetection _0024self_1131;

		public startLeadChecking_0024264(LeadDetection self_)
		{
			_0024self_1131 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1131);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class updateTieSpeed_0024270 : GenericGenerator<WaitForSeconds>
	{
		internal LeadDetection _0024self_1134;

		public updateTieSpeed_0024270(LeadDetection self_)
		{
			_0024self_1134 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1134);
		}
	}

	private Vector3 endPoint;

	public UnityScript.Lang.Array hitDatas;

	private Material lineMaterial;

	public Texture2D willHitRect;

	public Transform crossHair;

	public static LeadDetection instance;

	public double laserSpeed;

	public double tieSpeed;

	public float precision;

	public float hitSize;

	public Texture2D hiLiteTexture;

	public Texture2D lowLiteTexture;

	public Texture2D darthHiLightTexture;

	public Texture2D darthLowLightTexture;

	public Material crossHairMaterial;

	public Material darthCrossHairMaterial;

	private SettingsManager sm;

	private GameObject cockpitDarth;

	private XWingFlightControls xfc;

	public static bool willHit = false;

	private float myAlpha;

	private Camera cam;

	private Vector3 sP;

	private float mua;

	private float mub;

	private UnityScript.Lang.Array ties;

	private float EPS;

	private Vector3 p13;

	private Vector3 p43;

	private Vector3 p21;

	private float d1343;

	private float d4321;

	private float d1321;

	private float d4343;

	private float d2121;

	private float numer;

	private float denom;

	private float lRatio;

	private float hitMua;

	private float hitMub;

	private float hitSize2;

	private float precision2;

	public Color lineColor;

	public Color lineColor1;

	public Color lineColor2;

	public bool debugMode;

	public LeadDetection()
	{
		hitDatas = new UnityScript.Lang.Array(4);
		laserSpeed = 3500.0;
		tieSpeed = 1500.0;
		precision = 0.01f;
		hitSize = 25f;
		myAlpha = 0f;
		EPS = 0.1f;
		lineColor = new Color(1f, 0f, 0f, 1f);
		lineColor1 = new Color(1f, 0f, 0f, 1f);
		lineColor2 = new Color(0f, 1f, 0f, 1f);
		debugMode = false;
	}

	public void Awake()
	{
		bool flag = false;
		instance = this;
		cam = Camera.main;
		lineMaterial = new Material("Shader \"Lines/Colored Blended\" { SubShader { Pass { Blend SrcAlpha OneMinusSrcAlpha ZWrite On Cull Front Fog { Mode Off } } } }");
		lineMaterial.hideFlags = HideFlags.HideAndDontSave;
		lineMaterial.shader.hideFlags = HideFlags.HideAndDontSave;
	}

	public void Start()
	{
		precision2 = precision * precision;
		hitSize2 = hitSize * hitSize;
		sm = SettingsManager.getInstance();
		xfc = XWingFlightControls.getInstance();
		StartCoroutine(startLeadChecking());
	}

	private IEnumerator startLeadChecking()
	{
		return new startLeadChecking_0024264(this).GetEnumerator();
	}

	public void init()
	{
		if (!cockpitDarth)
		{
			cockpitDarth = GameObject.Find("Cockpit_Darth");
		}
		UnityScript.Lang.Array obj = cockpitDarth.GetComponent<Renderer>().materials;
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(obj);
		while (enumerator.MoveNext())
		{
			Material material = (Material)RuntimeServices.Coerce(enumerator.Current, typeof(Material));
			if (material.name.IndexOf("cockpit_darth-crosshairs") > -1)
			{
				darthCrossHairMaterial = material;
				UnityRuntimeServices.Update(enumerator, material);
			}
		}
	}

	public void updateLeading()
	{
		willHit = false;
		endPoint = transform.forward * (float)laserSpeed * 4f + transform.position;
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(hitDatas);
		while (enumerator.MoveNext())
		{
			HitData hitData = (HitData)RuntimeServices.Coerce(enumerator.Current, typeof(HitData));
			if (hitData == null)
			{
				break;
			}
			if (hitData.tie.isInView)
			{
				hitData.update(tieSpeed / laserSpeed * laserSpeed * 4.0);
				UnityRuntimeServices.Update(enumerator, hitData);
				willHit = LineLineIntersect(transform.position, endPoint, hitData.hitTarget.position, hitData.hitTarget2, hitData, clamp: true);
				UnityRuntimeServices.Update(enumerator, hitData);
				if (willHit)
				{
					break;
				}
			}
		}
		if (willHit)
		{
			if (ShipModes.shipMode == ShipModes.SHIP_DARTH_TIE && xfc.cockpitView)
			{
				darthCrossHairMaterial.SetTexture("_MainTex", darthHiLightTexture);
			}
			else
			{
				crossHairMaterial.SetTexture("_MainTex", hiLiteTexture);
			}
		}
		else if (ShipModes.shipMode == ShipModes.SHIP_DARTH_TIE && xfc.cockpitView)
		{
			darthCrossHairMaterial.SetTexture("_MainTex", darthLowLightTexture);
		}
		else
		{
			crossHairMaterial.SetTexture("_MainTex", lowLiteTexture);
		}
	}

	public void removeHitData(TieFighter tie)
	{
		if (hitDatas.length == 0)
		{
			return;
		}
		int num = 0;
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(hitDatas);
		while (true)
		{
			if (enumerator.MoveNext())
			{
				HitData hitData = (HitData)RuntimeServices.Coerce(enumerator.Current, typeof(HitData));
				if (tie == hitData.tie)
				{
					break;
				}
				num = checked(num + 1);
				continue;
			}
			return;
		}
		hitDatas.RemoveAt(num);
	}

	public void registerTies(UnityScript.Lang.Array ties)
	{
		this.ties = ties;
		for (int i = 0; i < ties.length; i = checked(i + 1))
		{
			hitDatas[i] = new HitData(ties[i] as TieFighter, (float)laserSpeed);
		}
	}

	public IEnumerator updateTieSpeed()
	{
		return new updateTieSpeed_0024270(this).GetEnumerator();
	}

	public bool LineLineIntersect(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, HitData hitData, bool clamp)
	{
		p13 = p1 - p3;
		p43 = p4 - p3;
		p21 = p2 - p1;
		d1343 = Vector3.Dot(p13, p43);
		d4321 = Vector3.Dot(p43, p21);
		d1321 = Vector3.Dot(p13, p21);
		d4343 = p43.x * p43.x + p43.y * p43.y + p43.z * p43.z;
		numer = d1343 * d4321 - d1321 * d4343;
		if (numer < 0f)
		{
			return false;
		}
		d2121 = p21.x * p21.x + p21.y * p21.y + p21.z * p21.z;
		denom = d2121 * d4343 - d4321 * d4321;
		if (denom < EPS && denom > EPS * -1f)
		{
			return false;
		}
		hitMua = numer / denom;
		if (clamp)
		{
			hitMua = Mathf.Clamp(hitMua, 0f, 1f);
		}
		hitMub = (d1343 + d4321 * hitMua) / d4343;
		if (hitMub < 0.05f * -1f)
		{
			return false;
		}
		if (clamp)
		{
			hitMub = Mathf.Clamp(hitMub, 0f, 1f);
		}
		hitData.pa = p1 + hitMua * p21;
		hitData.pb = p3 + hitMub * p43;
		hitData.mua = hitMua;
		hitData.mub = hitMub;
		if ((hitData.pa - hitData.pb).sqrMagnitude < hitSize2 && Mathf.Abs(hitMua - hitMub) < precision)
		{
			hitData.hasHit = true;
			return true;
		}
		hitData.hasHit = false;
		return false;
	}

	public void OnRenderObject()
	{
		if (!debugMode)
		{
			return;
		}
		lineMaterial.SetPass(0);
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(hitDatas);
		while (enumerator.MoveNext())
		{
			HitData hitData = (HitData)RuntimeServices.Coerce(enumerator.Current, typeof(HitData));
			if (hitData != null && (bool)hitData.hitTarget)
			{
				GL.Begin(1);
				GL.Color(lineColor);
				GL.Vertex(hitData.pa);
				UnityRuntimeServices.Update(enumerator, hitData);
				GL.Vertex(hitData.pb);
				UnityRuntimeServices.Update(enumerator, hitData);
				GL.End();
				GL.Begin(1);
				GL.Color(lineColor1);
				GL.Vertex(hitData.hitTarget.position);
				UnityRuntimeServices.Update(enumerator, hitData);
				GL.Vertex(hitData.hitTarget2);
				UnityRuntimeServices.Update(enumerator, hitData);
				GL.End();
			}
		}
		GL.Begin(1);
		GL.Color(lineColor2);
		GL.Vertex(transform.position);
		GL.Vertex(endPoint);
		GL.End();
	}

	public void Main()
	{
	}
}
