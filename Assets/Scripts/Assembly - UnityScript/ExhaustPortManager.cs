using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class ExhaustPortManager : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class handleSlowMotion_0024365 : GenericGenerator<WaitForSeconds>
	{
		internal ExhaustPortManager _0024self_1338;

		public handleSlowMotion_0024365(ExhaustPortManager self_)
		{
			_0024self_1338 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1338);
		}
	}

	private static ExhaustPortManager instance;

	public GameObject exhaustPort;

	private int currentTrenchCount;

	private Transform xwingTransform;

	private Transform epTransform;

	private XWingFlightControls xfc;

	public static bool isSlowMotionOn = false;

	public static bool isPortInPlay = false;

	public GameObject trenchSection;

	public TrenchContainer trenchContainer;

	private bool canMonitor;

	private int distanceFromPort;

	private int timeOutOfSloMotion;

	public ExhaustPortManager()
	{
		currentTrenchCount = 0;
		canMonitor = false;
		distanceFromPort = 350;
		timeOutOfSloMotion = 5;
	}

	public static ExhaustPortManager getInstance()
	{
		if (!instance)
		{
			instance = (ExhaustPortManager)UnityEngine.Object.FindObjectOfType(typeof(ExhaustPortManager));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active ExhaustPortManager script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void Start()
	{
		xwingTransform = XWingFlightControls.getInstance().gameObject.transform;
		epTransform = exhaustPort.transform;
		xfc = XWingFlightControls.getInstance();
		setDistance();
	}

	public void resetForRollIn()
	{
		currentTrenchCount = 0;
		ExhaustPort exhaustPort = (ExhaustPort)this.exhaustPort.GetComponent("ExhaustPort");
		exhaustPort.resetPort();
		float z = TrenchManager.getInstance().trenchContainerLength * -1f * 10f;
		Vector3 position = transform.position;
		position.z = z;
		Vector3 vector2 = transform.position = position;
		canMonitor = false;
		isPortInPlay = false;
	}

	public void handleTrenchSectionMove(TrenchSectionMoveEvent e)
	{
		if (!trenchSection && e.trenchContainer.assignedState == TrenchContainerSettings.EXHAUST_PORT_SECTION && e.trenchContainer.isLastInLevel)
		{
			trenchSection = e.trench;
			trenchContainer = e.trenchContainer;
			Vector3 position = e.trench.transform.position;
			float z = position.z + TrenchManager.getInstance().trenchContainerLength;
			Vector3 position2 = transform.position;
			position2.z = z;
			Vector3 vector2 = transform.position = position2;
			canMonitor = true;
			isPortInPlay = true;
		}
	}

	public void setDistance()
	{
		int difficulty = SettingsDelegate.difficulty;
		if (difficulty == DifficultySettings.EASY)
		{
			distanceFromPort = 50;
		}
		else if (difficulty == DifficultySettings.MEDIUM)
		{
			distanceFromPort = 50;
		}
		else if (difficulty == DifficultySettings.HARD)
		{
			distanceFromPort = 150;
		}
		else if (difficulty == DifficultySettings.JEDI)
		{
			distanceFromPort = 150;
		}
	}

	public void monitorXwing()
	{
		Vector3 position = xwingTransform.position;
		float z = position.z;
		Vector3 position2 = transform.position;
		if (!(z < position2.z - (float)distanceFromPort) && !canMonitor)
		{
		}
	}

	private IEnumerator handleSlowMotion()
	{
		return new handleSlowMotion_0024365(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
