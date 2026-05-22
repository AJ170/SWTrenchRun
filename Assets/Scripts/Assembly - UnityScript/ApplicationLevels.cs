using System;

[Serializable]
public class ApplicationLevels
{
	public static int PRELOADER = -1;

	public static int MAIN_MENU = 0;

	public static int ESCAPE = 1;

	public static int DOG_FIGHT = 2;

	public static int TRENCH_RUN = 3;

	public static int GAME_OVER = 4;

	public static int PLAY_VIDEO = 5;

	public static string getLevelName(int level)
	{
		switch (level)
		{
		case 0:
			return "LoadingScene";
		case 1:
			return "EscapeDogFight";
		case 2:
			return "SurfaceDogFight";
		case 3:
			return "TrenchScene";
		case 4:
			return "GameOverScreens";
		case 5:
			return "PlayVideo";
		default:
		{
			string result = default(string);
			return result;
		}
		}
	}

	public void Main()
	{
	}
}
