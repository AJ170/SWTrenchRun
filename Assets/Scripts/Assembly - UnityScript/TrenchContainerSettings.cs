using System;

[Serializable]
public class TrenchContainerSettings
{
	public static int UNASSIGNED = -1;

	public static int CANNON_SECTION = 0;

	public static int OBSTACLE_SECTION = 1;

	public static int HAN_SOLO_SECTION = 2;

	public static int DARTH_VADER_CHASE_SECTION = 3;

	public static int EXHAUST_PORT_SECTION = 4;

	public static int TRENCH_BLANK = 5;

	public static int SHOW_DARTH_VADER = 6;

	public static int HIDE_DARTH_VADER = 7;

	public static int TRENCH_ARCADE_SUBLEVEL_START = 8;

	public static int TRENCH_ARCADE_SUBLEVEL_END = 9;

	public static int TRENCH_ARCADE_SUBLEVEL_START_WITH_VADER = 10;

	public static int LITE_VERSION_END = 11;

	public static int HAN_SOLO_ENTER_TURRET = 12;

	public static int HAN_SOLO_EXIT_TURRET = 13;

	public static int HAN_SOLO_TRANSITION_TIES = 14;

	public static int SHOW_MISSION_LEVEL_COMPLETE = 15;

	public static int START_EXHAUST_PORT = 16;

	public static int currentSection;

	public static float zScale;

	public static float trenchContainerLength;

	public void Main()
	{
	}
}
