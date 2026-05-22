using Boo.Lang.Runtime;
using System;
using System.Collections;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class Radar : MonoBehaviour
{
	private static Radar instance;

	public static bool canShowRadar = false;

	public bool isEnabled;

	public Camera mainCamera;

	private Vector3 center;

	private Rect screenRect;

	private Rect rearScreenRect;

	private int bitmapBuffer;

	private float bitmapBuffer2;

	private Transform xwingTransform;

	private TieFlightManager tfm;

	private bool canUpdate;

	private float sw;

	private float sh;

	private Vector2 screenInfo;

	public float ratio;

	private UnityScript.Lang.Array ties;

	private TieRadarObject loopTROs;

	private TieFighter tie;

	private Vector3 localOffset;

	private float absX;

	private float absY;

	private float p;

	private float px;

	private float py;

	private float tieScale;

	private float angleView;

	private int angleDelta;

	private float scaleDelta;

	private Vector3 targetRotation;

	public float tieAngle;

	private Vector3 offscreenOffset;

	public float lperc;

	public float lpx;

	public float orthoWidth;

	public Texture2D greenRadar;

	public Texture2D redRadar;

	private float reticuleSize;

	public Radar()
	{
		isEnabled = true;
		bitmapBuffer = 8;
		canUpdate = true;
		angleView = 40f;
		angleDelta = 140;
		scaleDelta = 0.75f;
		lperc = 0f;
		lpx = 0f;
		orthoWidth = 0f;
		reticuleSize = 0f;
	}

	public static Radar getInstance()
	{
		if (!instance)
		{
			instance = (Radar)UnityEngine.Object.FindObjectOfType(typeof(Radar));
			if (!instance)
			{
				UnityEngine.Debug.LogWarning("There needs to be one active Radar script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void init()
	{
		if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE || GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			xwingTransform = XWingFlightControls.getInstance().gameObject.transform;
		}
		else
		{
			xwingTransform = XWingFlightControls.getInstance().falconPrefab.transform;
		}
		if ((bool)TieFlightManager.getInstance())
		{
			tfm = TieFlightManager.getInstance();
		}
		bitmapBuffer2 = (float)bitmapBuffer * 0.5f;
	}

	public void updateScreenRect()
	{
		screenInfo = new Vector3(ScreenInfo.width, ScreenInfo.height, 0f);
		center = new Vector3(screenInfo.x * 0.5f, screenInfo.y * 0.5f, 0f);
		screenRect = default(Rect);
		screenRect.x = 0f;
		screenRect.y = 0f;
		screenRect.xMax = ScreenInfo.width;
		screenRect.yMax = ScreenInfo.height;
		rearScreenRect = default(Rect);
		rearScreenRect.x = center.x * -1f;
		rearScreenRect.y = center.y;
		rearScreenRect.xMax = center.x;
		rearScreenRect.yMax = center.y * -1f;
		ratio = ScreenInfo.width / ScreenInfo.height;
		UnityEngine.Debug.Log("SCREEN INFO: WIDTH: " + ScreenInfo.width + ", HEIGHT: " + ScreenInfo.height + ", ratio: " + ratio);
		UnityEngine.Debug.Log("UPDATE SCREEN RECT: " + screenInfo.ToString() + ", center: " + center.ToString() + ", screenRect: " + screenRect.ToString() + ", rearScreenRect: " + rearScreenRect.ToString());
	}

	public void doUpdate()
	{
		updateTieLocations();
	}

	public void hideTieReticules()
	{
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(tfm.ties);
		while (enumerator.MoveNext())
		{
			TieRadarObject tieRadarObject = (TieRadarObject)RuntimeServices.Coerce(enumerator.Current, typeof(TieRadarObject));
			tieRadarObject.visible = false;
			UnityRuntimeServices.Update(enumerator, tieRadarObject);
		}
	}

	public void updateTieLocations()
	{
		if (screenInfo.x != ScreenInfo.width)
		{
			updateScreenRect();
		}
		ties = tfm.ties;
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(ties);
		while (enumerator.MoveNext())
		{
			object current = enumerator.Current;
			drawLocation((TieRadarObject)RuntimeServices.Coerce(current, typeof(TieRadarObject)));
			UnityRuntimeServices.Update(enumerator, current);
		}
	}

	public void drawLocation(TieRadarObject tro)
	{
		tie = tro.tieFighter;
		if (!GameEngine.canTiesFly || !canShowRadar)
		{
			tro.visible = false;
			return;
		}
		localOffset = mainCamera.WorldToScreenPoint(tro.tieTransform.position);
		if (!screenRect.Contains(new Vector2(localOffset.x, localOffset.y)))
		{
			offscreenOffset = localOffset - center;
			absX = Mathf.Abs(offscreenOffset.x);
			absY = Mathf.Abs(offscreenOffset.y);
			if (!(absX < absY * ratio))
			{
				p = rearScreenRect.xMax / absX;
			}
			else
			{
				p = rearScreenRect.y / absY;
			}
			if (localOffset.z < 0f)
			{
				offscreenOffset.x *= -1f;
				offscreenOffset.y *= -1f;
			}
			px = offscreenOffset.x * p + center.x;
			py = offscreenOffset.y * p + center.y;
			targetRotation = tro.tieTransform.position - xwingTransform.position;
			tieAngle = Vector3.Angle(xwingTransform.forward, targetRotation);
			tieScale = scaleDelta - (tieAngle - angleView) / (float)angleDelta * scaleDelta + 0.5f;
			tieScale = Mathf.Clamp(tieScale, 0.5f, 1.25f);
			tro.scale = tieScale;
			tro.visible = true;
			tro.position = new Vector2(px, py);
			tie.isInView = false;
		}
		else if (localOffset.z > 0f)
		{
			tro.visible = true;
			tro.scale = 1.25f;
			tro.position = new Vector2(localOffset.x, localOffset.y);
			tie.isInView = true;
		}
	}

	public void doOnGUI()
	{
		if (!tfm)
		{
			return;
		}
		ties = tfm.ties;
		if (ties.length <= 0)
		{
			return;
		}
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(ties);
		while (enumerator.MoveNext())
		{
			TieRadarObject tieRadarObject = (TieRadarObject)RuntimeServices.Coerce(enumerator.Current, typeof(TieRadarObject));
			if (tieRadarObject.visible && !tieRadarObject.tieFighter.isDead)
			{
				reticuleSize = 128f * tieRadarObject.scale;
				UnityRuntimeServices.Update(enumerator, tieRadarObject);
				if (tieRadarObject.tieFighter.isDarthVader)
				{
					GUI.DrawTexture(new Rect(tieRadarObject.position.x - reticuleSize * 0.5f, ScreenInfo.height - (tieRadarObject.position.y + reticuleSize * 0.5f), reticuleSize, reticuleSize), redRadar);
					UnityRuntimeServices.Update(enumerator, tieRadarObject);
				}
				else
				{
					GUI.DrawTexture(new Rect(tieRadarObject.position.x - reticuleSize * 0.5f, ScreenInfo.height - (tieRadarObject.position.y + reticuleSize * 0.5f), reticuleSize, reticuleSize), greenRadar);
					UnityRuntimeServices.Update(enumerator, tieRadarObject);
				}
			}
		}
	}

	public void Main()
	{
	}
}
