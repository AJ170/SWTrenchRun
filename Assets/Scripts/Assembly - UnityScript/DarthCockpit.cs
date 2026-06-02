using Boo.Lang;
using Boo.Lang.Runtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class DarthCockpit : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class hide_0024313 : GenericGenerator<WaitForSeconds>
	{
		internal DarthCockpit _0024self_1303;

		public hide_0024313(DarthCockpit self_)
		{
			_0024self_1303 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1303);
		}
	}

	private static DarthCockpit instance;

	public GameObject dashBoard;

	public GameObject crosshair;

	public bool doShowCockpit;

	public Camera mainCamera;

	public AudioSource tieExplosion_1;

	public Texture2D darthTip;

	public Texture2D crosshair_normal;

	public Texture2D crosshair_targeted;

	private GameObject currentDashBoard;

	private float alpha;

	private DarthVaderManager dvm;

	private GameObject explosion;

	private UnityScript.Lang.Array dashBoardRenderers;

	private Material crosshairMaterial;

	private float startTime;

	private bool startTestingTime;

	private float lengthOfPause;

	public GameObject gOLarge;

	public DarthCockpit()
	{
		doShowCockpit = false;
		alpha = 0f;
		startTestingTime = false;
		lengthOfPause = 4f;
	}

	public static DarthCockpit getInstance()
	{
		if (!instance)
		{
			instance = (DarthCockpit)UnityEngine.Object.FindObjectOfType(typeof(DarthCockpit));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active DarthCockpit script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void Start()
	{
		startTestingTime = false;
		dvm = DarthVaderManager.getInstance();
		explosion = ExplosionManager.getInstance().explosionLarge;
		dashBoard = (GameObject.Find("Cockpit_Darth_Chase_Prefab") as GameObject);
		crosshair = (GameObject.Find("Cockpit_Darth_Chase") as GameObject);
		UnityScript.Lang.Array obj = crosshair.GetComponent<Renderer>().materials;
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(obj);
		while (enumerator.MoveNext())
		{
			Material material = (Material)RuntimeServices.Coerce(enumerator.Current, typeof(Material));
			if (material.name.IndexOf("cockpit_darth-crosshairs") > -1)
			{
				crosshairMaterial = material;
				UnityRuntimeServices.Update(enumerator, material);
			}
		}
		gatherRenderers();
		resetForRollIn();
	}

	public void doUpdate()
	{
		if (dvm.inLock)
		{
			crosshairMaterial.SetTexture("_MainTex", crosshair_targeted);
		}
		else
		{
			crosshairMaterial.SetTexture("_MainTex", crosshair_normal);
		}
	}

	public void Update()
	{
		if (startTestingTime)
		{
			if (Input.GetMouseButtonDown(0) && ScreenInfo.windowInFocus)
			{
				startTestingTime = false;
				hideDarthTip();
			}
			else if (!(Time.realtimeSinceStartup - startTime < lengthOfPause))
			{
				startTestingTime = false;
				hideDarthTip();
			}
		}
	}

	public void showCockpit(bool value)
	{
		startTestingTime = false;
		doShowCockpit = value;
		if (doShowCockpit)
		{
			show();
		}
		else if (!doShowCockpit)
		{
			StartCoroutine(hide());
		}
	}

	private void gatherRenderers()
	{
		if ((bool)dashBoard)
		{
			dashBoardRenderers = dashBoard.GetComponentsInChildren(typeof(MeshRenderer));
		}
	}

	private void toggleRenderers(GameObject cockpit, bool value)
	{
		UnityScript.Lang.Array obj = null;
		if (cockpit == dashBoard)
		{
			obj = dashBoardRenderers;
		}
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(obj);
		while (enumerator.MoveNext())
		{
			Renderer renderer = (Renderer)RuntimeServices.Coerce(enumerator.Current, typeof(Renderer));
			renderer.enabled = value;
			UnityRuntimeServices.Update(enumerator, renderer);
		}
	}

	public void show()
	{
		dvm.inLock = false;
		showRenderer();
		if (SettingsManager.getInstance().showDarthTip && !startTestingTime)
		{
			startTime = Time.realtimeSinceStartup;
			startTestingTime = true;
		}
		else
		{
			finalizeFadeIn();
		}
	}

	public void hideRenderer()
	{
		if ((bool)dashBoard)
		{
			toggleRenderers(dashBoard, value: false);
		}
	}

	public void showRenderer()
	{
		if ((bool)dashBoard)
		{
			toggleRenderers(dashBoard, value: true);
		}
	}

	public IEnumerator hide()
	{
		return new hide_0024313(this).GetEnumerator();
	}

	private void playTieExplosion()
	{
		if (!SoundEngine.isMuted)
		{
			tieExplosion_1.Play();
		}
	}

	private void hideDarthTip()
	{
		SettingsManager.getInstance().showDarthTip = false;
		finalizeFadeIn();
	}

	public void finalizeFadeIn()
	{
		SoundEngine.getInstance().StartCoroutine(SoundEngine.getInstance().playImOnTheLeader());
	}

	public void OnGUI()
	{
		float a = alpha;
		Color color = GUI.color;
		color.a = a;
		Color color3 = GUI.color = color;
		if (SettingsManager.getInstance().showDarthTip)
		{
			GUI.DrawTexture(new Rect(0f, 0f, 810f, 540f), darthTip);
		}
	}

	public void resetForRollIn()
	{
		hideRenderer();
	}

	public void Main()
	{
	}
}
