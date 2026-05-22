using Boo.Lang.Runtime;
using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class StateManager : MonoBehaviour
{
	private static StateManager instance;

	public static bool isFinalLevel = false;

	public static int courseListDistance = 0;

	public int currentState;

	private CannonsManager cm;

	private ObstaclesManager om;

	private DarthVaderManager dvm;

	private DarthObstaclesManager dom;

	private ExhaustPortManager epm;

	private XWingFlightControls xfc;

	private TrenchRunArcadeSettings tras;

	private UIManager uim;

	private int currentLevelTimeCount;

	private int checkTime;

	private string previousLevel;

	private UnityScript.Lang.Array courseList;

	private int courseLength;

	private int rollInCount;

	private int missionLevelNotificationCount;

	private bool courseIsBlanks;

	public StateManager()
	{
		currentLevelTimeCount = 0;
		checkTime = 0;
		courseList = new UnityScript.Lang.Array();
		courseLength = 0;
		rollInCount = 0;
		missionLevelNotificationCount = 0;
		courseIsBlanks = false;
	}

	public static StateManager getInstance()
	{
		if (!instance)
		{
			instance = (StateManager)UnityEngine.Object.FindObjectOfType(typeof(StateManager));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active StateManager script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void init()
	{
		isFinalLevel = false;
		setCurrentState(TrenchContainerSettings.TRENCH_BLANK);
		if (GameLevels.currentLevel != GameLevels.DOG_FIGHT && GameLevels.currentLevel != GameLevels.DOG_FIGHT_ARCADE && GameLevels.currentLevel != GameLevels.ESCAPE)
		{
			cm = CannonsManager.getInstance();
			om = ObstaclesManager.getInstance();
			dvm = DarthVaderManager.getInstance();
			dom = DarthObstaclesManager.getInstance();
			epm = ExhaustPortManager.getInstance();
			xfc = XWingFlightControls.getInstance();
			tras = TrenchRunArcadeSettings.getInstance();
			uim = UIManager.getInstance();
			if (GameLevels.currentLevel != GameLevels.TRENCH_RUN_ARCADE && GameLevels.currentLevel == GameLevels.EXHAUST_PORT)
			{
				isFinalLevel = true;
			}
		}
	}

	public UnityScript.Lang.Array getCourseList()
	{
		return courseList;
	}

	public int getCourseLength()
	{
		int num = 0;
		int num2 = 0;
		int currentLevel = GameLevels.currentLevel;
		if (currentLevel == GameLevels.TRENCH_RUN_ARCADE)
		{
			return courseLength;
		}
		if (currentLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			return courseLength;
		}
		checked
		{
			if (currentLevel == GameLevels.CANNONS)
			{
				for (num2 = 0; num2 < courseList.length; num2++)
				{
					if (RuntimeServices.EqualityOperator(courseList[num2], GameLevels.CANNONS))
					{
						num++;
					}
				}
				return num;
			}
			if (currentLevel == GameLevels.OBSTACLES)
			{
				for (num2 = 0; num2 < courseList.length; num2++)
				{
					if (RuntimeServices.EqualityOperator(courseList[num2], GameLevels.OBSTACLES))
					{
						num++;
					}
				}
				return num;
			}
			if (currentLevel == GameLevels.HAN_SOLO)
			{
				for (num2 = 0; num2 < courseList.length; num2++)
				{
					if (RuntimeServices.EqualityOperator(courseList[num2], GameLevels.HAN_SOLO))
					{
						num++;
					}
				}
				return num;
			}
			if (currentLevel == GameLevels.DARTH_VADER_CHASE)
			{
				for (num2 = 0; num2 < courseList.length; num2++)
				{
					if (RuntimeServices.EqualityOperator(courseList[num2], GameLevels.DARTH_VADER_CHASE))
					{
						num++;
					}
				}
				return num;
			}
			if (currentLevel == GameLevels.EXHAUST_PORT)
			{
				for (num2 = 0; num2 < courseList.length; num2++)
				{
					if (RuntimeServices.EqualityOperator(courseList[num2], GameLevels.EXHAUST_PORT))
					{
						num++;
					}
				}
				return num;
			}
			int result = default(int);
			return result;
		}
	}

	public void createCourse()
	{
		if (GameLevels.currentLevel == GameLevels.TRENCH_RUN_ARCADE || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			createArcadeCourseList(GameLevels.currentLevel);
		}
		else
		{
			createCourseList(GameLevels.currentLevel);
		}
	}

	private void setCurrentState(int state)
	{
		currentState = state;
		TrenchContainerSettings.currentSection = state;
	}

	private void setRollInCount()
	{
		checked
		{
			if (SettingsDelegate.gameLevel <= GameLevels.EXHAUST_PORT)
			{
				int difficulty = SettingsDelegate.difficulty;
				if (difficulty == DifficultySettings.EASY)
				{
					rollInCount = ((!SettingsManager.getInstance().controlTips) ? 2 : 3);
					missionLevelNotificationCount = 1;
				}
				else if (difficulty == DifficultySettings.MEDIUM)
				{
					rollInCount = ((!SettingsManager.getInstance().controlTips) ? 3 : 4);
					missionLevelNotificationCount = 2;
				}
				else if (difficulty == DifficultySettings.HARD)
				{
					rollInCount = ((!SettingsManager.getInstance().controlTips) ? 4 : 6);
					missionLevelNotificationCount = 3;
				}
				else if (difficulty == DifficultySettings.JEDI)
				{
					rollInCount = ((!SettingsManager.getInstance().controlTips) ? 5 : 8);
					missionLevelNotificationCount = 4;
				}
			}
			else
			{
				float num = default(float);
				if (SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT_ARCADE)
				{
					num = DogFightArcadeSettings.getInstance().getCurrentDogFightArcadeSubLevel();
				}
				else
				{
					if (SettingsDelegate.gameLevel != GameLevels.TRENCH_RUN_ARCADE && SettingsDelegate.gameLevel != GameLevels.HAN_SOLO_ARCADE)
					{
						rollInCount = ((!SettingsManager.getInstance().controlTips) ? 3 : 4);
						return;
					}
					num = TrenchRunArcadeSettings.getInstance().getCurrentTrenchRunArcadeSubLevel();
				}
				if (num < 5f)
				{
					rollInCount = ((!SettingsManager.getInstance().controlTips) ? 2 : 3);
				}
				else if (!(num < 5f) && num < 10f)
				{
					rollInCount = ((!SettingsManager.getInstance().controlTips) ? 3 : 4);
				}
				else if (!(num < 10f) && num < 15f)
				{
					rollInCount = ((!SettingsManager.getInstance().controlTips) ? 4 : 6);
				}
				else if (!(num < 15f))
				{
					rollInCount = ((!SettingsManager.getInstance().controlTips) ? 5 : 8);
				}
				else if (!(num < 20f))
				{
					rollInCount = (int)unchecked((!SettingsManager.getInstance().controlTips) ? (num - 16f) : (num - 12f));
				}
			}
			UnityEngine.Debug.Log("========================STATE MANAGER, CREATE COURSE UPDATE rollInCount: " + rollInCount);
		}
	}

	private void createCourseList(int setToLevel)
	{
		UnityEngine.Debug.Log("Create course list: " + setToLevel);
		courseList = new UnityScript.Lang.Array();
		setRollInCount();
		int num = 0;
		checked
		{
			if (setToLevel != GameLevels.HAN_SOLO)
			{
				for (num = 0; num < rollInCount; num++)
				{
					courseList.Push(TrenchContainerSettings.TRENCH_BLANK);
				}
			}
			if (setToLevel == GameLevels.CANNONS)
			{
				for (num = 0; num < SettingsManager.getInstance().cannonsLevelSettings.levelDistance; num++)
				{
					courseList.Push(TrenchContainerSettings.CANNON_SECTION);
				}
				courseList.Push(TrenchContainerSettings.SHOW_MISSION_LEVEL_COMPLETE);
				for (num = 0; num < missionLevelNotificationCount; num++)
				{
					courseList.Push(TrenchContainerSettings.TRENCH_BLANK);
				}
			}
			if (setToLevel <= GameLevels.OBSTACLES)
			{
				for (num = 0; num < SettingsManager.getInstance().obstacleLevelSettings.levelDistance; num++)
				{
					courseList.Push(TrenchContainerSettings.OBSTACLE_SECTION);
				}
				courseList.Push(TrenchContainerSettings.SHOW_MISSION_LEVEL_COMPLETE);
				for (num = 0; num < missionLevelNotificationCount; num++)
				{
					courseList.Push(TrenchContainerSettings.TRENCH_BLANK);
				}
			}
			if (setToLevel <= GameLevels.HAN_SOLO)
			{
				courseList.Push(TrenchContainerSettings.HAN_SOLO_ENTER_TURRET);
				for (num = 0; num < SettingsManager.getInstance().hanSoloLevelSettings.levelDistance; num++)
				{
					if (num == Mathf.FloorToInt(unchecked((float)SettingsManager.getInstance().hanSoloLevelSettings.levelDistance * 0.5f)))
					{
						courseList.Push(TrenchContainerSettings.HAN_SOLO_TRANSITION_TIES);
					}
					else
					{
						courseList.Push(TrenchContainerSettings.HAN_SOLO_SECTION);
					}
				}
				courseList.Push(TrenchContainerSettings.HAN_SOLO_EXIT_TURRET);
				courseList.Push(TrenchContainerSettings.SHOW_MISSION_LEVEL_COMPLETE);
				for (num = 0; num < rollInCount; num++)
				{
					courseList.Push(TrenchContainerSettings.TRENCH_BLANK);
				}
			}
			if (SettingsDelegate.lite_version)
			{
				courseList.Push(TrenchContainerSettings.LITE_VERSION_END);
			}
			else
			{
				if (setToLevel <= GameLevels.DARTH_VADER_CHASE)
				{
					courseList.Push(TrenchContainerSettings.TRENCH_BLANK);
					courseList.Push(TrenchContainerSettings.SHOW_DARTH_VADER);
					courseList.Push(TrenchContainerSettings.TRENCH_BLANK);
					if (SettingsManager.getInstance().showDarthTip)
					{
						for (num = 0; num < rollInCount; num++)
						{
							courseList.Push(TrenchContainerSettings.TRENCH_BLANK);
						}
					}
					for (num = 0; num < SettingsManager.getInstance().darthVaderChaseLevelSettings.levelDistance; num++)
					{
						courseList.Push(TrenchContainerSettings.DARTH_VADER_CHASE_SECTION);
					}
					courseList.Push(TrenchContainerSettings.HIDE_DARTH_VADER);
					courseList.Push(TrenchContainerSettings.TRENCH_BLANK);
					courseList.Push(TrenchContainerSettings.TRENCH_BLANK);
					courseList.Push(TrenchContainerSettings.SHOW_MISSION_LEVEL_COMPLETE);
				}
				if (setToLevel <= GameLevels.EXHAUST_PORT)
				{
					courseList.Push(TrenchContainerSettings.START_EXHAUST_PORT);
					for (num = 0; num < SettingsManager.getInstance().exhaustPortLevelSettings.levelDistance; num++)
					{
						courseList.Push(TrenchContainerSettings.EXHAUST_PORT_SECTION);
					}
				}
			}
			courseIsBlanks = false;
			courseLength = courseList.length;
			courseListDistance = courseLength + 6;
			UnityEngine.Debug.Log("courseList: " + courseList.ToString());
		}
	}

	private void createArcadeCourseList(int setToLevel)
	{
		courseList = new UnityScript.Lang.Array();
		setRollInCount();
		int num = 0;
		checked
		{
			if (unchecked(TrenchRunArcadeSettings.getInstance().getCurrentTrenchRunArcadeSubLevel() % TrenchRunArcadeSettings.getInstance().darthFrequency) == 0 && GameLevels.currentLevel != GameLevels.HAN_SOLO_ARCADE)
			{
				for (num = 0; num < rollInCount; num++)
				{
					courseList.Push(TrenchContainerSettings.TRENCH_BLANK);
				}
				courseList.Push(TrenchContainerSettings.TRENCH_ARCADE_SUBLEVEL_START_WITH_VADER);
				if (SettingsManager.getInstance().showDarthTip)
				{
					for (num = 0; num < rollInCount; num++)
					{
						courseList.Push(TrenchContainerSettings.TRENCH_BLANK);
					}
				}
				else
				{
					courseList.Push(TrenchContainerSettings.TRENCH_BLANK);
				}
			}
			else
			{
				courseList.Push(TrenchContainerSettings.TRENCH_ARCADE_SUBLEVEL_START);
				for (num = 0; num < 4; num++)
				{
					courseList.Push(TrenchContainerSettings.TRENCH_BLANK);
				}
			}
			if (SettingsDelegate.gameLevel == GameLevels.HAN_SOLO_ARCADE)
			{
				int num2 = 14 + TrenchRunArcadeSettings.getInstance().getCurrentTrenchRunArcadeSubLevel();
				UnityEngine.Debug.Log("CREATE HAN SOLO COURSE: cannonCount: " + TrenchRunArcadeSettings.getInstance().getCannonDistance() + ", obstacleCount: " + unchecked(TrenchRunArcadeSettings.getInstance().getObstacleDistance() * 3f));
				for (num = 0; (float)num < unchecked((float)num2 * 0.5f); num++)
				{
					courseList.Push(TrenchContainerSettings.HAN_SOLO_SECTION);
				}
				courseList.Push(TrenchContainerSettings.HAN_SOLO_TRANSITION_TIES);
				for (num = 0; (float)num < unchecked((float)num2 * 0.5f + 7f); num++)
				{
					courseList.Push(TrenchContainerSettings.HAN_SOLO_SECTION);
				}
			}
			else
			{
				for (num = 0; (float)num < TrenchRunArcadeSettings.getInstance().getCannonDistance(); num++)
				{
					courseList.Push(TrenchContainerSettings.CANNON_SECTION);
				}
				for (num = 0; (float)num < TrenchRunArcadeSettings.getInstance().getObstacleDistance(); num++)
				{
					courseList.Push(TrenchContainerSettings.OBSTACLE_SECTION);
				}
			}
			if (unchecked(TrenchRunArcadeSettings.getInstance().getCurrentTrenchRunArcadeSubLevel() % TrenchRunArcadeSettings.getInstance().darthFrequency) == 0 && GameLevels.currentLevel != GameLevels.HAN_SOLO_ARCADE)
			{
				courseList.Push(TrenchContainerSettings.HIDE_DARTH_VADER);
			}
			courseList.Push(TrenchContainerSettings.TRENCH_ARCADE_SUBLEVEL_END);
			if (TrenchRunArcadeSettings.getInstance().getCurrentTrenchRunArcadeSubLevel() > 7)
			{
				for (num = 0; num < SettingsManager.getInstance().trenchRunArcadeSettings.levelTransitionDistance; num++)
				{
					courseList.Push(TrenchContainerSettings.TRENCH_BLANK);
				}
			}
			else if (courseList.length < 7)
			{
				int num3 = 7 - courseList.length;
				for (num = 0; num < num3; num++)
				{
					courseList.Push(TrenchContainerSettings.TRENCH_BLANK);
				}
			}
			courseIsBlanks = false;
			courseLength = courseList.length;
			courseListDistance = courseLength + 6;
		}
		UnityEngine.Debug.Log("ARCADE courseList: courseLength: " + courseListDistance + ", courseList: " + courseList.ToString() + ", DARTH?: " + TrenchRunArcadeSettings.getInstance().getCurrentTrenchRunArcadeSubLevel() % TrenchRunArcadeSettings.getInstance().darthFrequency);
		TrenchManager.getInstance().updateContainerAssignments();
	}

	private void createCourseBlanks()
	{
		courseList = new UnityScript.Lang.Array();
		courseIsBlanks = true;
		int num = 0;
		for (num = 0; num < 200; num = checked(num + 1))
		{
			courseList.Push(TrenchContainerSettings.TRENCH_BLANK);
		}
		UnityEngine.Debug.Log("-------------- BLANKS CREATED: " + courseList.length);
	}

	public bool assignTrenchContainerLevel(TrenchContainer tc)
	{
		tc.previousState = tc.assignedState;
		if (courseList.length == 0)
		{
			tc.assignedState = TrenchContainerSettings.TRENCH_BLANK;
		}
		else
		{
			tc.assignedState = RuntimeServices.UnboxInt32(courseList.Shift());
		}
		checked
		{
			if (courseListDistance >= 1)
			{
				courseListDistance--;
			}
			else
			{
				courseListDistance = 0;
			}
			if (courseList.length == 0)
			{
				UnityEngine.Debug.Log("\t\t\tLAST TRENCH SECTION ASSIGNED: " + GameLevels.currentLevel);
				if (SettingsDelegate.gameLevel != GameLevels.TRENCH_RUN_ARCADE && SettingsDelegate.gameLevel != GameLevels.HAN_SOLO_ARCADE && GameLevels.currentLevel == GameLevels.EXHAUST_PORT)
				{
					UnityEngine.Debug.Log("\t\t\tSHOULD CREATE ANOTHER EXHAUST PORT LIST");
				}
				return true;
			}
			if (!RuntimeServices.EqualityOperator(tc.assignedState, courseList[0]))
			{
				return true;
			}
			return false;
		}
		IL_010b:
		goto IL_0117;
		IL_0117:
		bool result;
		return result;
		IL_00de:
		goto IL_0117;
	}

	public void stateChange(int previous, int current)
	{
		UnityEngine.Debug.Log("\t\tLEVEL CHANGE: " + previous + " | " + current);
		if (previous == TrenchContainerSettings.TRENCH_BLANK)
		{
			UnityEngine.Debug.Log("\t\tROLL IN COMPLETE");
		}
		if (current == TrenchContainerSettings.TRENCH_BLANK)
		{
			UnityEngine.Debug.Log("\t\tROLL IN STARTED");
		}
		if (GameLevels.currentLevel == GameLevels.TRENCH_RUN_ARCADE || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
		{
			if (current == TrenchContainerSettings.TRENCH_ARCADE_SUBLEVEL_END)
			{
				TrenchRunArcadeGameManager.getInstance().StartCoroutine_Auto(TrenchRunArcadeGameManager.getInstance().levelComplete());
				createArcadeCourseList(GameLevels.currentLevel);
			}
		}
		else if (previous == TrenchContainerSettings.EXHAUST_PORT_SECTION)
		{
			UnityEngine.Debug.Log("\t\t\tGAME OVER");
		}
		else if (previous == TrenchContainerSettings.LITE_VERSION_END)
		{
			UnityEngine.Debug.Log("====================GAME OVER FOR LITE VERSION");
			GameEngine.getInstance().StartCoroutine_Auto(GameEngine.getInstance().handleMissionGameOver(didHitExhaustPort: false));
		}
		setCurrentState(current);
		notifyLevelChangeListeners(previous);
	}

	public void notifyLevelChangeListeners(int previousLevel)
	{
		UnityEngine.Debug.Log("============================== NOTIFY LEVEL CHANGE: " + GameLevels.currentLevel);
		LevelManager.getInstance().levelComplete(GameLevels.currentLevel);
		xfc.handleLevelChange(previousLevel);
		dvm.handleLevelChange(previousLevel);
		uim.handleLevelChange(previousLevel);
	}

	public void notifyRolIinCompleteListeners()
	{
	}

	public void resetOnDeath()
	{
	}

	public void Main()
	{
	}
}
