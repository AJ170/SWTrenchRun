using Boo.Lang.Runtime;
using System;
using System.Collections;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class TrenchManager : MonoBehaviour
{
	private static TrenchManager instance;

	public Camera mainCamera;

	public GameObject PlayerXwing;

	public GameObject LaserManager;

	public StateManager stateManager;

	public LevelManager levelManager;

	public SoundEngine soundEngine;

	public GameObject trenchContainer_0;

	public GameObject trenchContainer_1;

	public GameObject trenchContainer_2;

	public GameObject trenchContainer_3;

	public GameObject trenchContainer_4;

	public GameObject trenchContainer_5;

	public GameObject trenchContainer_6;

	public GameObject trenchContainer_deathRollin;

	public GameObject trenchContainer_3G;

	public TrenchContainer currentTrenchContainer;

	public TrenchContainer previousTrenchContainer;

	public UnityScript.Lang.Array trenchList;

	public UnityScript.Lang.Array trenchContainerList;

	public Material rightWall_material_3G;

	public Material leftWall_material_3G;

	private Transform xwingTransform;

	private ScoreManager sm;

	public Transform currentTrenchContainerTransform;

	public float trenchContainerLength;

	private TrenchContainer lastTrenchMoved;

	private GameObject t_check;

	private TrenchContainer tc_current;

	private TrenchContainer tc_next;

	private TrenchSectionMoveEvent e;

	public static int epCount = 1;

	private bool hasDiedAtExhaustPort;

	private int testLength;

	private bool lowerIsMore;

	private float median;

	private UnityScript.Lang.Array epDeathSections;

	public TrenchManager()
	{
		trenchList = new UnityScript.Lang.Array();
		trenchContainerList = new UnityScript.Lang.Array();
		trenchContainerLength = 222f;
		e = new TrenchSectionMoveEvent();
		hasDiedAtExhaustPort = false;
		testLength = 0;
		lowerIsMore = false;
		epDeathSections = new UnityScript.Lang.Array();
	}

	public static TrenchManager getInstance()
	{
		if (!instance)
		{
			instance = (TrenchManager)UnityEngine.Object.FindObjectOfType(typeof(TrenchManager));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active StateManager script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void init()
	{
		trenchContainer_4 = (GameObject)UnityEngine.Object.Instantiate(trenchContainer_0, trenchContainer_0.transform.position, trenchContainer_0.transform.rotation);
		trenchContainer_4.name = "trenchContainer_4";
		trenchContainer_4.transform.parent = trenchContainer_0.transform.parent;
		trenchContainer_5 = (GameObject)UnityEngine.Object.Instantiate(trenchContainer_0, trenchContainer_0.transform.position, trenchContainer_0.transform.rotation);
		trenchContainer_5.name = "trenchContainer_5";
		trenchContainer_5.transform.parent = trenchContainer_0.transform.parent;
		trenchContainer_6 = (GameObject)UnityEngine.Object.Instantiate(trenchContainer_0, trenchContainer_0.transform.position, trenchContainer_0.transform.rotation);
		trenchContainer_6.name = "trenchContainer_6";
		trenchContainer_6.transform.parent = trenchContainer_0.transform.parent;
		float zScale = TrenchContainerSettings.zScale;
		Vector3 localScale = trenchContainer_0.transform.localScale;
		localScale.z = zScale;
		Vector3 vector2 = trenchContainer_0.transform.localScale = localScale;
		trenchContainerLength = TrenchContainerSettings.trenchContainerLength;
		Vector3 localScale2 = trenchContainer_0.transform.localScale;
		float z = localScale2.z;
		Vector3 localScale3 = trenchContainer_1.transform.localScale;
		localScale3.z = z;
		Vector3 vector4 = trenchContainer_1.transform.localScale = localScale3;
		Vector3 localScale4 = trenchContainer_0.transform.localScale;
		float z2 = localScale4.z;
		Vector3 localScale5 = trenchContainer_2.transform.localScale;
		localScale5.z = z2;
		Vector3 vector6 = trenchContainer_2.transform.localScale = localScale5;
		Vector3 localScale6 = trenchContainer_0.transform.localScale;
		float z3 = localScale6.z;
		Vector3 localScale7 = trenchContainer_3.transform.localScale;
		localScale7.z = z3;
		Vector3 vector8 = trenchContainer_3.transform.localScale = localScale7;
		Vector3 localScale8 = trenchContainer_0.transform.localScale;
		float z4 = localScale8.z;
		Vector3 localScale9 = trenchContainer_4.transform.localScale;
		localScale9.z = z4;
		Vector3 vector10 = trenchContainer_4.transform.localScale = localScale9;
		Vector3 localScale10 = trenchContainer_0.transform.localScale;
		float z5 = localScale10.z;
		Vector3 localScale11 = trenchContainer_5.transform.localScale;
		localScale11.z = z5;
		Vector3 vector12 = trenchContainer_5.transform.localScale = localScale11;
		Vector3 localScale12 = trenchContainer_0.transform.localScale;
		float z6 = localScale12.z;
		Vector3 localScale13 = trenchContainer_6.transform.localScale;
		localScale13.z = z6;
		Vector3 vector14 = trenchContainer_6.transform.localScale = localScale13;
		Vector3 localScale14 = trenchContainer_0.transform.localScale;
		float z7 = localScale14.z;
		Vector3 localScale15 = trenchContainer_deathRollin.transform.localScale;
		localScale15.z = z7;
		Vector3 vector16 = trenchContainer_deathRollin.transform.localScale = localScale15;
		xwingTransform = PlayerXwing.transform;
		stateManager = StateManager.getInstance();
		levelManager = LevelManager.getInstance();
		soundEngine = SoundEngine.getInstance();
		sm = ScoreManager.getInstance();
	}

	public void createTrench()
	{
		init();
		trenchList.push(trenchContainer_0);
		trenchList.push(trenchContainer_1);
		trenchList.push(trenchContainer_2);
		trenchList.push(trenchContainer_3);
		trenchList.push(trenchContainer_4);
		trenchList.push(trenchContainer_5);
		trenchList.push(trenchContainer_6);
		trenchContainerList.Push(trenchContainer_0.GetComponent("TrenchContainer"));
		trenchContainerList.Push(trenchContainer_1.GetComponent("TrenchContainer"));
		trenchContainerList.Push(trenchContainer_2.GetComponent("TrenchContainer"));
		trenchContainerList.Push(trenchContainer_3.GetComponent("TrenchContainer"));
		trenchContainerList.Push(trenchContainer_4.GetComponent("TrenchContainer"));
		trenchContainerList.Push(trenchContainer_5.GetComponent("TrenchContainer"));
		trenchContainerList.Push(trenchContainer_6.GetComponent("TrenchContainer"));
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(trenchContainerList);
		while (enumerator.MoveNext())
		{
			TrenchContainer trenchContainer = (TrenchContainer)RuntimeServices.Coerce(enumerator.Current, typeof(TrenchContainer));
			trenchContainer.previousState = TrenchContainerSettings.UNASSIGNED;
			UnityRuntimeServices.Update(enumerator, trenchContainer);
			trenchContainer.assignedState = TrenchContainerSettings.UNASSIGNED;
			UnityRuntimeServices.Update(enumerator, trenchContainer);
		}
		StateManager.getInstance().assignTrenchContainerLevel((TrenchContainer)trenchContainer_0.GetComponent("TrenchContainer"));
		StateManager.getInstance().assignTrenchContainerLevel((TrenchContainer)trenchContainer_1.GetComponent("TrenchContainer"));
		StateManager.getInstance().assignTrenchContainerLevel((TrenchContainer)trenchContainer_2.GetComponent("TrenchContainer"));
		StateManager.getInstance().assignTrenchContainerLevel((TrenchContainer)trenchContainer_3.GetComponent("TrenchContainer"));
		if (StateManager.getInstance().getCourseLength() >= 5)
		{
			StateManager.getInstance().assignTrenchContainerLevel((TrenchContainer)trenchContainer_4.GetComponent("TrenchContainer"));
		}
		if (StateManager.getInstance().getCourseLength() >= 6)
		{
			StateManager.getInstance().assignTrenchContainerLevel((TrenchContainer)trenchContainer_5.GetComponent("TrenchContainer"));
		}
		if (StateManager.getInstance().getCourseLength() >= 7)
		{
			StateManager.getInstance().assignTrenchContainerLevel((TrenchContainer)trenchContainer_6.GetComponent("TrenchContainer"));
		}
		TrenchCreationCompleteEvent trenchCreationCompleteEvent = new TrenchCreationCompleteEvent();
		trenchCreationCompleteEvent.trenchContainer_0 = trenchContainer_0;
		trenchCreationCompleteEvent.trenchContainer_1 = trenchContainer_1;
		trenchCreationCompleteEvent.trenchContainer_2 = trenchContainer_2;
		trenchCreationCompleteEvent.trenchContainer_3 = trenchContainer_3;
		trenchCreationCompleteEvent.trenchContainer_4 = trenchContainer_4;
		trenchCreationCompleteEvent.trenchContainer_5 = trenchContainer_5;
		trenchCreationCompleteEvent.trenchContainer_6 = trenchContainer_6;
		notifiyCreationListeners(trenchCreationCompleteEvent);
	}

	public void setInitialPositionOfTrenchContainers()
	{
		float z = trenchContainerLength;
		Vector3 position = trenchContainer_1.transform.position;
		position.z = z;
		Vector3 vector2 = trenchContainer_1.transform.position = position;
		float z2 = trenchContainerLength * 2f;
		Vector3 position2 = trenchContainer_2.transform.position;
		position2.z = z2;
		Vector3 vector4 = trenchContainer_2.transform.position = position2;
		float z3 = trenchContainerLength * 3f;
		Vector3 position3 = trenchContainer_3.transform.position;
		position3.z = z3;
		Vector3 vector6 = trenchContainer_3.transform.position = position3;
		float z4 = trenchContainerLength * 4f;
		Vector3 position4 = trenchContainer_4.transform.position;
		position4.z = z4;
		Vector3 vector8 = trenchContainer_4.transform.position = position4;
		float z5 = trenchContainerLength * 5f;
		Vector3 position5 = trenchContainer_5.transform.position;
		position5.z = z5;
		Vector3 vector10 = trenchContainer_5.transform.position = position5;
		float z6 = trenchContainerLength * 6f;
		Vector3 position6 = trenchContainer_6.transform.position;
		position6.z = z6;
		Vector3 vector12 = trenchContainer_6.transform.position = position6;
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(trenchList);
		while (enumerator.MoveNext())
		{
			GameObject gameObject = (GameObject)RuntimeServices.Coerce(enumerator.Current, typeof(GameObject));
			TrenchContainer trenchContainer = (TrenchContainer)gameObject.GetComponent("TrenchContainer");
			UnityRuntimeServices.Update(enumerator, gameObject);
			TrenchSectionMoveEvent trenchSectionMoveEvent = new TrenchSectionMoveEvent();
			trenchSectionMoveEvent.trench = gameObject;
			UnityRuntimeServices.Update(enumerator, gameObject);
			trenchSectionMoveEvent.trenchContainer = trenchContainer;
			notifiyMoveListeners(trenchSectionMoveEvent);
		}
		TrenchContainer trenchContainer2 = currentTrenchContainer = (TrenchContainer)trenchContainer_0.GetComponent("TrenchContainer");
		currentTrenchContainerTransform = trenchContainer2.transform;
		notifiyStateChangeListeners(TrenchContainerSettings.TRENCH_BLANK, trenchContainer2.assignedState);
	}

	public void updateContainerAssignments()
	{
		if (GameEngine.GAME_STATE != GameEngine.GAME_STATE_SUB_LEVEL_PAUSE)
		{
			return;
		}
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(trenchList);
		while (enumerator.MoveNext())
		{
			GameObject gameObject = (GameObject)RuntimeServices.Coerce(enumerator.Current, typeof(GameObject));
			TrenchContainer trenchContainer = (TrenchContainer)gameObject.GetComponent("TrenchContainer");
			UnityRuntimeServices.Update(enumerator, gameObject);
			if (trenchContainer != tc_next && trenchContainer != tc_current)
			{
				stateManager.assignTrenchContainerLevel(trenchContainer);
				TrenchSectionMoveEvent trenchSectionMoveEvent = new TrenchSectionMoveEvent();
				trenchSectionMoveEvent.trench = gameObject;
				UnityRuntimeServices.Update(enumerator, gameObject);
				trenchSectionMoveEvent.trenchContainer = trenchContainer;
				notifiyMoveListeners(trenchSectionMoveEvent);
				UnityEngine.Debug.Log("*********************   UPDATE CONTAINERS WITH: " + trenchContainer.gameObject.name + ", assignedState: " + trenchContainer.assignedState);
			}
		}
		IEnumerator enumerator2 = UnityRuntimeServices.GetEnumerator(trenchContainerList);
		while (enumerator2.MoveNext())
		{
			TrenchContainer trenchContainer2 = (TrenchContainer)RuntimeServices.Coerce(enumerator2.Current, typeof(TrenchContainer));
			UnityEngine.Debug.Log("*********************   TRENCH CONTAINERS UPDATED WITH: " + trenchContainer2.gameObject.name + ", assignedState: " + trenchContainer2.assignedState);
			UnityRuntimeServices.Update(enumerator2, trenchContainer2);
		}
		UnityEngine.Debug.Log("Whats left in the container assignments? " + StateManager.getInstance().getCourseList());
	}

	public void doUpdate()
	{
		if (xwingTransform == null || currentTrenchContainerTransform == null)
		{
			return;
		}
		Vector3 position = xwingTransform.position;
		checked
		{
			testLength = (int)position.z;
			if (hasDiedAtExhaustPort && GameLevels.currentLevel == GameLevels.EXHAUST_PORT && StateManager.courseListDistance > 0)
			{
				Transform x = currentTrenchContainerTransform;
				if (x == (epDeathSections[0] as GameObject).transform)
				{
					float num = testLength;
					Vector3 position2 = currentTrenchContainerTransform.position;
					if (!(num < unchecked(position2.z + trenchContainerLength)))
					{
						StateManager.courseListDistance--;
						currentTrenchContainerTransform = (epDeathSections[1] as GameObject).transform;
					}
				}
				else if (x == (epDeathSections[1] as GameObject).transform)
				{
					float num2 = testLength;
					Vector3 position3 = currentTrenchContainerTransform.position;
					if (!(num2 < unchecked(position3.z + trenchContainerLength)))
					{
						StateManager.courseListDistance--;
						currentTrenchContainerTransform = (epDeathSections[2] as GameObject).transform;
					}
				}
				else if (x == (epDeathSections[2] as GameObject).transform)
				{
					float num3 = testLength;
					Vector3 position4 = currentTrenchContainerTransform.position;
					if (!(num3 < unchecked(position4.z + trenchContainerLength)))
					{
						StateManager.courseListDistance--;
					}
				}
				return;
			}
		}
		if ((bool)currentTrenchContainerTransform)
		{
			float num4 = testLength;
			Vector3 position5 = currentTrenchContainerTransform.position;
			if (!(num4 < position5.z + trenchContainerLength))
			{
				UnityEngine.Debug.Log("       ^^^^^^^^^^^^^^^^^^^^ SHOULD MOVE CONTAINER: " + currentTrenchContainer.assignedState + ", container: " + currentTrenchContainerTransform.gameObject.name);
				t_check = (GameObject)RuntimeServices.Coerce(trenchList[1], typeof(GameObject));
				tc_current = (TrenchContainer)currentTrenchContainer.GetComponent("TrenchContainer");
				tc_next = (TrenchContainer)t_check.GetComponent("TrenchContainer");
				if (tc_current.assignedState != tc_next.assignedState)
				{
					notifiyStateChangeListeners(tc_current.assignedState, tc_next.assignedState);
				}
				trenchList.push(trenchList.shift());
				Vector3 position6 = currentTrenchContainerTransform.position;
				float z = position6.z + trenchContainerLength * (float)trenchList.length;
				Vector3 position7 = currentTrenchContainerTransform.position;
				position7.z = z;
				Vector3 vector2 = currentTrenchContainerTransform.position = position7;
				tc_current.isLastInLevel = false;
				tc_current.isLastInLevel = stateManager.assignTrenchContainerLevel(currentTrenchContainer);
				e.trench = currentTrenchContainer.gameObject;
				e.trenchContainer = tc_current;
				tc_current.currentCannonContainer = null;
				tc_current.currentObstacleContainer = null;
				previousTrenchContainer = currentTrenchContainer;
				currentTrenchContainer = tc_next;
				currentTrenchContainerTransform = tc_next.transform;
				notifiyMoveListeners(e);
				notifyCurrentTrenchSectionListeners(tc_next);
				return;
			}
		}
		if ((bool)currentTrenchContainer && currentTrenchContainer.assignedState != TrenchContainerSettings.EXHAUST_PORT_SECTION && GameLevels.currentLevel != GameLevels.HAN_SOLO_ARCADE)
		{
			checkObstaclesAgainstXwingPosition();
		}
	}

	private void checkObstaclesAgainstXwingPosition()
	{
		if (currentTrenchContainer.assignedState == TrenchContainerSettings.CANNON_SECTION && currentTrenchContainer.currentCannonContainer.obstaclesList != null)
		{
			IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(currentTrenchContainer.currentCannonContainer.obstaclesList);
			while (enumerator.MoveNext())
			{
				Obstacle obstacle = (Obstacle)RuntimeServices.Coerce(enumerator.Current, typeof(Obstacle));
				Vector3 position = xwingTransform.position;
				float z = position.z;
				Vector3 position2 = obstacle.thisTransform.position;
				if (!(z > position2.z) || obstacle.hasBeenCheckedForXwing)
				{
					continue;
				}
				lowerIsMore = obstacle.lowerIsMore;
				UnityRuntimeServices.Update(enumerator, obstacle);
				median = obstacle.median;
				UnityRuntimeServices.Update(enumerator, obstacle);
				obstacle.hasBeenCheckedForXwing = true;
				UnityRuntimeServices.Update(enumerator, obstacle);
				Vector3 position3 = xwingTransform.position;
				if (position3.y > median && !lowerIsMore)
				{
					sm.updateObstaclesScore(fullScore: true, obstacle.doubleScore);
					UnityRuntimeServices.Update(enumerator, obstacle);
					continue;
				}
				Vector3 position4 = xwingTransform.position;
				if (position4.y < median && lowerIsMore)
				{
					sm.updateObstaclesScore(fullScore: true, obstacle.doubleScore);
					UnityRuntimeServices.Update(enumerator, obstacle);
					continue;
				}
				Vector3 position5 = xwingTransform.position;
				if (position5.y > median && lowerIsMore)
				{
					sm.updateObstaclesScore(fullScore: false, obstacle.doubleScore);
					UnityRuntimeServices.Update(enumerator, obstacle);
					continue;
				}
				Vector3 position6 = xwingTransform.position;
				if (position6.y < median && !lowerIsMore)
				{
					sm.updateObstaclesScore(fullScore: false, obstacle.doubleScore);
					UnityRuntimeServices.Update(enumerator, obstacle);
				}
			}
		}
		else
		{
			if ((currentTrenchContainer.assignedState != TrenchContainerSettings.OBSTACLE_SECTION && currentTrenchContainer.assignedState != TrenchContainerSettings.DARTH_VADER_CHASE_SECTION) || currentTrenchContainer.currentObstacleContainer == null || currentTrenchContainer.currentObstacleContainer.obstacles == null)
			{
				return;
			}
			IEnumerator enumerator2 = UnityRuntimeServices.GetEnumerator(currentTrenchContainer.currentObstacleContainer.obstacles);
			while (enumerator2.MoveNext())
			{
				Obstacle obstacle2 = (Obstacle)RuntimeServices.Coerce(enumerator2.Current, typeof(Obstacle));
				Vector3 position7 = xwingTransform.position;
				float z2 = position7.z;
				Vector3 position8 = obstacle2.thisTransform.position;
				if (!(z2 > position8.z) || obstacle2.hasBeenCheckedForXwing)
				{
					continue;
				}
				lowerIsMore = obstacle2.lowerIsMore;
				UnityRuntimeServices.Update(enumerator2, obstacle2);
				median = obstacle2.median;
				UnityRuntimeServices.Update(enumerator2, obstacle2);
				obstacle2.hasBeenCheckedForXwing = true;
				UnityRuntimeServices.Update(enumerator2, obstacle2);
				Vector3 position9 = xwingTransform.position;
				if (position9.y > median && !lowerIsMore)
				{
					sm.updateObstaclesScore(fullScore: true, obstacle2.doubleScore);
					UnityRuntimeServices.Update(enumerator2, obstacle2);
					continue;
				}
				Vector3 position10 = xwingTransform.position;
				if (position10.y < median && lowerIsMore)
				{
					sm.updateObstaclesScore(fullScore: true, obstacle2.doubleScore);
					UnityRuntimeServices.Update(enumerator2, obstacle2);
					continue;
				}
				Vector3 position11 = xwingTransform.position;
				if (position11.y > median && lowerIsMore)
				{
					sm.updateObstaclesScore(fullScore: false, obstacle2.doubleScore);
					UnityRuntimeServices.Update(enumerator2, obstacle2);
					continue;
				}
				Vector3 position12 = xwingTransform.position;
				if (position12.y < median && !lowerIsMore)
				{
					sm.updateObstaclesScore(fullScore: false, obstacle2.doubleScore);
					UnityRuntimeServices.Update(enumerator2, obstacle2);
				}
			}
		}
	}

	private void notifyCurrentTrenchSectionListeners(TrenchContainer tc)
	{
		levelManager.handleCurrentTrenchSection(tc);
	}

	private void notifiyCreationListeners(TrenchCreationCompleteEvent e)
	{
		GameEngine.getInstance().handleTrenchCreationComplete(e);
	}

	private void notifiyMoveListeners(TrenchSectionMoveEvent e)
	{
		UnityEngine.Debug.Log("&&&&&&&&&&&&&&&&&&&&&&  NOTIFY MOVE LISTENERS: trenchContainers assignedState: " + e.trenchContainer.assignedState);
		levelManager.handleTrenchSectionMove(e);
	}

	private void notifiyStateChangeListeners(int current, int next)
	{
		stateManager.stateChange(current, next);
		levelManager.stateChange(current, next);
		soundEngine.stateChange(current, next);
	}

	public void resetRollinAfterDeath()
	{
		if (typeof(ExhaustPortManager) != null && ExhaustPortManager.isPortInPlay && GameLevels.currentLevel == GameLevels.EXHAUST_PORT)
		{
			hasDiedAtExhaustPort = true;
			Vector3 position = ExhaustPortManager.getInstance().trenchSection.transform.position;
			float z = position.z - trenchContainerLength * 4f;
			Vector3 position2 = trenchContainer_deathRollin.transform.position;
			position2.z = z;
			Vector3 vector2 = trenchContainer_deathRollin.transform.position = position2;
			int num = 3;
			IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(trenchList);
			while (enumerator.MoveNext())
			{
				GameObject gameObject = (GameObject)RuntimeServices.Coerce(enumerator.Current, typeof(GameObject));
				if (gameObject != ExhaustPortManager.getInstance().trenchSection)
				{
					Vector3 position3 = ExhaustPortManager.getInstance().trenchSection.transform.position;
					float z2 = position3.z - trenchContainerLength * (float)num;
					Vector3 position4 = gameObject.transform.position;
					position4.z = z2;
					Vector3 vector4 = gameObject.transform.position = position4;
					UnityRuntimeServices.Update(enumerator, gameObject);
					epDeathSections.Push(gameObject);
					UnityRuntimeServices.Update(enumerator, gameObject);
					if (num == 3)
					{
						previousTrenchContainer = currentTrenchContainer;
						currentTrenchContainer = (TrenchContainer)gameObject.GetComponent("TrenchContainer");
						UnityRuntimeServices.Update(enumerator, gameObject);
						currentTrenchContainerTransform = currentTrenchContainer.transform;
					}
					UnityEngine.Debug.Log("FOUND A CONTAINER TO USE: " + gameObject.name + ", counter: " + num);
					UnityRuntimeServices.Update(enumerator, gameObject);
					num = checked(num - 1);
					if (num == 0)
					{
						break;
					}
				}
			}
		}
		else
		{
			Vector3 position5 = currentTrenchContainerTransform.position;
			float z3 = position5.z - trenchContainerLength;
			Vector3 position6 = trenchContainer_deathRollin.transform.position;
			position6.z = z3;
			Vector3 vector6 = trenchContainer_deathRollin.transform.position = position6;
		}
		CannonsManager.getInstance().resetForRollIn();
		ObstaclesManager.getInstance().resetForRollIn();
		DarthObstaclesManager.getInstance().resetForRollIn();
		XWingFlightControls.getInstance().gameObject.transform.position = Vector3.zero;
		Vector3 position7 = trenchContainer_deathRollin.transform.position;
		float z4 = position7.z;
		Vector3 position8 = XWingFlightControls.getInstance().gameObject.transform.position;
		position8.z = z4;
		Vector3 vector8 = XWingFlightControls.getInstance().gameObject.transform.position = position8;
	}

	public void resetTrench()
	{
	}

	public void Main()
	{
	}
}
