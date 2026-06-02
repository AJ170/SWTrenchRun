using Boo.Lang.Runtime;
using System;
using System.Collections;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class XwingCockpit : MonoBehaviour
{
	private static XwingCockpit instance;

	public GameObject dashBoard;

	public GameObject falconDashBoard;

	public bool doShowCockpit;

	private XWingFlightControls xfc;

	private UnityScript.Lang.Array dashBoardRenderers;

	private UnityScript.Lang.Array falconDashBoardRenderers;

	public XwingCockpit()
	{
		doShowCockpit = false;
	}

	public static XwingCockpit getInstance()
	{
		if (!instance)
		{
			instance = (XwingCockpit)UnityEngine.Object.FindObjectOfType(typeof(XwingCockpit));
			if (!instance)
			{
				UnityEngine.Debug.LogWarning("There needs to be one active XwingCockpit script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void init()
	{
		xfc = XWingFlightControls.getInstance();
		if (ShipModes.shipMode == ShipModes.SHIP_DARTH_TIE)
		{
			dashBoard = (GameObject.Find("Cockpit_Darth_Prefab") as GameObject);
			if ((bool)GameObject.Find("Cockpit_XWing_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_XWing_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_Tie_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_Tie_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_Falcon_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_Falcon_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_YWing_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_YWing_Prefab"));
			}
		}
		else if (ShipModes.shipMode == ShipModes.SHIP_TIE_FIGHTER)
		{
			dashBoard = (GameObject.Find("Cockpit_Tie_Prefab") as GameObject);
			if ((bool)GameObject.Find("Cockpit_Darth_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_Darth_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_XWing_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_XWing_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_Falcon_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_Falcon_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_YWing_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_YWing_Prefab"));
			}
		}
		else if (ShipModes.shipMode == ShipModes.SHIP_FALCON)
		{
			dashBoard = (GameObject.Find("Cockpit_Falcon_Prefab") as GameObject);
			falconDashBoard = (GameObject.Find("Cockpit_FalconTurret_Prefab") as GameObject);
			if ((bool)GameObject.Find("Cockpit_Darth_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_Darth_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_Tie_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_Tie_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_XWing_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_XWing_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_YWing_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_YWing_Prefab"));
			}
			if (GameLevels.currentLevel != GameLevels.ESCAPE && (bool)GameObject.Find("Cockpit_FalconTurret_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_FalconTurret_Prefab"));
			}
		}
		else if (ShipModes.shipMode == ShipModes.SHIP_XWING_FALCON)
		{
			dashBoard = (GameObject.Find("Cockpit_XWing_Prefab") as GameObject);
			falconDashBoard = (GameObject.Find("Cockpit_FalconTurret_Prefab") as GameObject);
			if ((bool)GameObject.Find("Cockpit_Darth_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_Darth_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_Tie_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_Tie_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_Falcon_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_Falcon_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_YWing_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_YWing_Prefab"));
			}
		}
		else if (ShipModes.shipMode == ShipModes.SHIP_XWING)
		{
			dashBoard = (GameObject.Find("Cockpit_XWing_Prefab") as GameObject);
			if ((bool)GameObject.Find("Cockpit_Darth_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_Darth_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_Tie_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_Tie_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_FalconTurret_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_FalconTurret_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_Falcon_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_Falcon_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_YWing_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_YWing_Prefab"));
			}
		}
		else if (ShipModes.shipMode == ShipModes.SHIP_YWING)
		{
			dashBoard = (GameObject.Find("Cockpit_YWing_Prefab") as GameObject);
			if ((bool)GameObject.Find("Cockpit_Darth_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_Darth_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_Tie_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_Tie_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_FalconTurret_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_FalconTurret_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_Falcon_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_Falcon_Prefab"));
			}
			if ((bool)GameObject.Find("Cockpit_XWing_Prefab"))
			{
				UnityEngine.Object.Destroy(GameObject.Find("Cockpit_XWing_Prefab"));
			}
		}
		if (!dashBoard)
		{
			UnityEngine.Debug.Log("DASHBOARD EXIST? :" + dashBoard);
		}
		gatherRenderers();
		resetForRollin();
	}

	public void resetForRollin()
	{
		hide();
	}

	public void showCockpit(bool value)
	{
		doShowCockpit = value;
		if (doShowCockpit)
		{
			show();
		}
		else if (!doShowCockpit)
		{
			hide();
		}
	}

	private void gatherRenderers()
	{
		if ((bool)dashBoard)
		{
			dashBoardRenderers = dashBoard.GetComponentsInChildren(typeof(MeshRenderer));
		}
		if ((bool)falconDashBoard)
		{
			falconDashBoardRenderers = falconDashBoard.GetComponentsInChildren(typeof(MeshRenderer));
		}
	}

	private void toggleRenderers(GameObject cockpit, bool value)
	{
		UnityScript.Lang.Array array = null;
		if (cockpit == dashBoard)
		{
			array = dashBoardRenderers;
		}
		else if (cockpit == falconDashBoard)
		{
			array = falconDashBoardRenderers;
		}
		UnityEngine.Debug.Log("TOGGLE COCKPITS: " + array.length + ", value: " + value);
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(array);
		while (enumerator.MoveNext())
		{
			Renderer renderer = (Renderer)RuntimeServices.Coerce(enumerator.Current, typeof(Renderer));
			renderer.enabled = value;
			UnityRuntimeServices.Update(enumerator, renderer);
		}
	}

	public void hide()
	{
		if (ShipModes.shipMode == ShipModes.SHIP_DARTH_TIE)
		{
			CrosshairManager.getInstance().gameObject.GetComponent<Renderer>().enabled = true;
		}
		UnityEngine.Debug.Log("HIDE CALLED IN XWING COCKPITS: " + (dashBoard == null) + ", falconDash? " + (falconDashBoard == null));
		if ((bool)dashBoard)
		{
			UnityEngine.Debug.Log(0);
			toggleRenderers(dashBoard, value: false);
		}
		if ((bool)falconDashBoard)
		{
			UnityEngine.Debug.Log(1);
			toggleRenderers(falconDashBoard, value: false);
		}
	}

	public void show()
	{
		if (ShipModes.shipMode == ShipModes.SHIP_DARTH_TIE)
		{
			CrosshairManager.getInstance().gameObject.GetComponent<Renderer>().enabled = false;
		}
		if (!xfc.turretMode)
		{
			if ((bool)dashBoard)
			{
				toggleRenderers(dashBoard, value: true);
			}
		}
		else if ((bool)falconDashBoard)
		{
			toggleRenderers(falconDashBoard, value: true);
		}
	}

	public void Main()
	{
	}
}
