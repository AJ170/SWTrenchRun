using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class PlayNow : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class show_0024231 : GenericGenerator<WaitForSeconds>
	{
		internal PlayNow _0024self_1058;

		public show_0024231(PlayNow self_)
		{
			_0024self_1058 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1058);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class hide_0024237 : GenericGenerator<WaitForSeconds>
	{
		internal PlayNow _0024self_1056;

		public hide_0024237(PlayNow self_)
		{
			_0024self_1056 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1056);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class loadImages_0024429 : GenericGenerator<object>
	{
		internal PlayNow _0024self_1054;

		public loadImages_0024429(PlayNow self_)
		{
			_0024self_1054 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1054);
		}
	}

	public Texture2D transparency_img;

	public Texture2D mission_mode_img;

	public Texture2D arcade_mode_img;

	public Texture2D arcade_level_img;

	public Texture2D play_btn_img;

	public Texture2D divider_line_img;

	public Texture2D mission_desc_img;

	public Texture2D arcade_desc_img;

	public Texture2D pickShip_img;

	public Texture2D dfa_selected_img;

	public Texture2D dfa_not_selected_img;

	public Texture2D tfa_selected_img;

	public Texture2D tfa_not_selected_img;

	public Texture2D hsa_selected_img;

	public Texture2D hsa_not_selected_img;

	public Texture2D xwing_faded_img;

	public Texture2D xwing_selected_img;

	public Texture2D xwing_img;

	public Texture2D darth_faded_img;

	public Texture2D darthTie_selected_img;

	public Texture2D darth_img;

	public Texture2D ywing_faded_img;

	public Texture2D ywing_selected_img;

	public Texture2D ywing_img;

	public Texture2D tie_faded_img;

	public Texture2D tie_selected_img;

	public Texture2D tie_img;

	public Texture2D falcon_faded_img;

	public Texture2D falcon_selected_img;

	public Texture2D falcon_img;

	public Texture2D escape_selected_img;

	public Texture2D escape_not_selected_img;

	public Texture2D dog_fight_selected_img;

	public Texture2D dog_fight_not_selected_img;

	public Texture2D dog_fight_locked_img;

	public Texture2D cannons_selected_img;

	public Texture2D cannons_not_selected_img;

	public Texture2D cannons_locked_img;

	public Texture2D obstacles_selected_img;

	public Texture2D obstacles_not_selected_img;

	public Texture2D obstacles_locked_img;

	public Texture2D han_selected_img;

	public Texture2D han_not_selected_img;

	public Texture2D han_locked_img;

	public Texture2D darth_selected_img;

	public Texture2D darth_not_selected_img;

	public Texture2D darth_locked_img;

	public Texture2D exhaust_selected_img;

	public Texture2D exhaust_not_selected_img;

	public Texture2D exhaust_locked_img;

	public Texture2D small_box_img;

	public Texture2D small_line_img;

	public Texture2D easy_selected_img;

	public Texture2D easy_deselected_img;

	public Texture2D medium_selected_img;

	public Texture2D medium_deselected_img;

	public Texture2D hard_selected_img;

	public Texture2D hard_deselected_img;

	public Texture2D jedi_selected_img;

	public Texture2D jedi_deselected_img;

	public string basePath;

	public string transparency_path;

	public string arcade_mode_path;

	public string mission_mode_path;

	public string arcade_level_path;

	public string play_btn_path;

	public string divider_line_path;

	public string mission_desc_path;

	public string arcade_desc_path;

	public string pickShip_path;

	public string dfa_selected_path;

	public string dfa_not_selected_path;

	public string tfa_selected_path;

	public string tfa_not_selected_path;

	public string hsa_selected_path;

	public string hsa_not_selected_path;

	public string xwing_faded_path;

	public string xwing_selected_path;

	public string xwing_path;

	public string darth_faded_path;

	public string darthTie_selected_path;

	public string darth_path;

	public string ywing_faded_path;

	public string ywing_selected_path;

	public string ywing_path;

	public string tie_faded_path;

	public string tie_selected_path;

	public string tie_path;

	public string falcon_faded_path;

	public string falcon_selected_path;

	public string falcon_path;

	public string escape_selected_path;

	public string escape_not_selected_path;

	public string dog_fight_selected_path;

	public string dog_fight_not_selected_path;

	public string dog_fight_locked_path;

	public string cannons_selected_path;

	public string cannons_not_selected_path;

	public string cannons_locked_path;

	public string obstacles_selected_path;

	public string obstacles_not_selected_path;

	public string obstacles_locked_path;

	public string han_selected_path;

	public string han_not_selected_path;

	public string han_locked_path;

	public string darth_selected_path;

	public string darth_not_selected_path;

	public string darth_locked_path;

	public string exhaust_selected_path;

	public string exhaust_not_selected_path;

	public string exhaust_locked_path;

	public string small_box_path;

	public string small_line_path;

	public string easy_selected_path;

	public string easy_deselected_path;

	public string medium_selected_path;

	public string medium_deselected_path;

	public string hard_selected_path;

	public string hard_deselected_path;

	public string jedi_selected_path;

	public string jedi_deselected_path;

	public Rect transparencyMissionRect;

	public Rect transparencyArcadeRect;

	public Rect MissionTitleRect;

	public Rect ArcadeTitleRect;

	public Rect ArcadeLevelRect;

	public Rect missionPlayBtnRect;

	public Rect arcadePlayBtnRect;

	public Rect missionDividerLineRect;

	public Rect pickYourShipRect;

	public Rect arcadeDividerLineTopRect;

	public Rect arcadeDividerLineMiddleRect;

	public Rect arcadeDividerLineRect;

	public Rect missionModeDescRect;

	public Rect arcadeModeDescRect;

	public Rect dfa_selectedRect;

	public Rect tfa_selectedRect;

	public Rect hsa_selectedRect;

	public Rect xwingShipRect;

	public Rect darthShipRect;

	public Rect ywingShipRect;

	public Rect tieShipRect;

	public Rect falconShipRect;

	public Rect escapeRect;

	public Rect dog_fightRect;

	public Rect cannonsRect;

	public Rect obstaclesRect;

	public Rect hanRect;

	public Rect darthRect;

	public Rect exhaust_portRect;

	public Rect small_boxRect;

	private Rect currentSmallLineRect;

	public Rect small_line_easyRect;

	public Rect small_line_mediumRect;

	public Rect small_line_hardRect;

	public Rect small_line_jediRect;

	public Rect easyRect;

	public Rect mediumRect;

	public Rect hardRect;

	public Rect jediRect;

	private bool canDrawGUI;

	public int leftSliderBuffer;

	public int topSliderBuffer;

	private int difficultySelection;

	private int currentDifficulty;

	private Rect lastRect;

	public bool showing;

	private float alpha;

	private int sw;

	private int sh;

	private int level;

	private int levelTR;

	private int levelDF;

	private int levelHS;

	private int selectedMode;

	private int shipMode;

	private ArrayList btnText;

	private int MISSION_MODE;

	private int ARCADE_MODE;

	private int currentGameMode;

	private bool isMouseDown;

	private float mx;

	private float my;

	public Texture2D redTarget;

	private Rect screenRect;

	private Texture2D escapeImage;

	private Texture2D dogFightImage;

	private Texture2D cannonsImage;

	private Texture2D obstaclesImage;

	private Texture2D hanImage;

	private Texture2D darthImage;

	private Texture2D exhaustImage;

	private bool isEscapeSelected;

	private bool isDogFightSelected;

	private bool isCannonsSelected;

	private bool isObstaclesSelected;

	private bool isHanSelected;

	private bool isDarthSelected;

	private bool isExhaustSelected;

	private int selectedMissionLevel;

	private int highest;

	private int currentMode;

	private int maxLevelToShow;

	private bool isXwingSelected;

	private bool isDarthTieSelected;

	private bool isYwingSelected;

	private bool isTieSelected;

	private bool isFalconSelected;

	private Texture2D xwingToShow;

	private Texture2D darthToShow;

	private Texture2D ywingToShow;

	private Texture2D tieToShow;

	private Texture2D falconToShow;

	public PlayNow()
	{
		basePath = "bitmaps/GUI/playNow/";
		transparency_path = "transparency";
		arcade_mode_path = "arcade-mode";
		mission_mode_path = "mission-mode";
		arcade_level_path = "arcade-level";
		play_btn_path = "play-btn";
		divider_line_path = "divider-line";
		mission_desc_path = "mission-mode-description";
		arcade_desc_path = "arcade-mode-description";
		pickShip_path = "pick-your-ship";
		dfa_selected_path = "dog-fight-arcade-selected";
		dfa_not_selected_path = "dog-fight-arcade-deselected";
		tfa_selected_path = "trench-selected";
		tfa_not_selected_path = "trench-deselected";
		hsa_selected_path = "han-solo-arcade-btn-selected";
		hsa_not_selected_path = "han-solo-arcade-btn-deselected";
		xwing_faded_path = "ship-A-faded";
		xwing_selected_path = "ship-A-selected";
		xwing_path = "ship-A";
		darth_faded_path = "ship-B-faded";
		darthTie_selected_path = "ship-B-selected";
		darth_path = "ship-B";
		ywing_faded_path = "ship-C-faded";
		ywing_selected_path = "ship-C-selected";
		ywing_path = "ship-C";
		tie_faded_path = "ship-D-faded";
		tie_selected_path = "ship-D-selected";
		tie_path = "ship-D";
		falcon_faded_path = "ship-E-faded";
		falcon_selected_path = "ship-E-selected";
		falcon_path = "ship-E";
		escape_selected_path = "escape-btn-selected";
		escape_not_selected_path = "escape-btn-deselected";
		dog_fight_selected_path = "dog-fight-btn-selected";
		dog_fight_not_selected_path = "dog-fight-btn-deselected";
		dog_fight_locked_path = "dog-fight-btn-locked";
		cannons_selected_path = "cannons-btn-selected";
		cannons_not_selected_path = "cannons-btn-deselected";
		cannons_locked_path = "cannons-btn-locked";
		obstacles_selected_path = "obstacles-btn-deselected";
		obstacles_not_selected_path = "obstacles-btn-selected";
		obstacles_locked_path = "obstacles-btn-locked";
		han_selected_path = "han-solo-btn-deselected";
		han_not_selected_path = "han-solo-btn-selected";
		han_locked_path = "han-solo-btn-locked";
		darth_selected_path = "darth-vader-btn-selected";
		darth_not_selected_path = "darth-vader-btn-deselected";
		darth_locked_path = "darth-vader-btn-locked";
		exhaust_selected_path = "exhaust-port-btn-selected";
		exhaust_not_selected_path = "exhaust-port-btn-deselected";
		exhaust_locked_path = "exhaust-port-btn-locked";
		small_box_path = "small-box";
		small_line_path = "small-line";
		easy_selected_path = "easy-selected";
		easy_deselected_path = "easy-deselected";
		medium_selected_path = "medium-selected";
		medium_deselected_path = "medium-deselected";
		hard_selected_path = "hard-selected";
		hard_deselected_path = "hard-deselected";
		jedi_selected_path = "jedi-selected";
		jedi_deselected_path = "jedi-deselected";
		transparencyMissionRect = new Rect(36f, 95f, 364f, 352f);
		transparencyArcadeRect = new Rect(421f, 95f, 364f, 352f);
		MissionTitleRect = new Rect(158f, 112f, 116f, 21f);
		ArcadeTitleRect = new Rect(545f, 112f, 116f, 21f);
		ArcadeLevelRect = new Rect(558f, 227f, 95f, 10f);
		missionPlayBtnRect = new Rect(186f, 322f, 54f, 23f);
		arcadePlayBtnRect = new Rect(576f, 322f, 54f, 23f);
		missionDividerLineRect = new Rect(46f, 362f, 342f, 9f);
		pickYourShipRect = new Rect(500f, 362f, 101f, 8f);
		arcadeDividerLineTopRect = new Rect(432f, 362f, 342f, 9f);
		arcadeDividerLineMiddleRect = new Rect(432f, 362f, 342f, 9f);
		arcadeDividerLineRect = new Rect(432f, 362f, 342f, 9f);
		missionModeDescRect = new Rect(48f, 375f, 340f, 57f);
		arcadeModeDescRect = new Rect(434f, 375f, 340f, 57f);
		dfa_selectedRect = new Rect(566f, 181f, 90f, 17f);
		tfa_selectedRect = new Rect(566f, 156f, 90f, 17f);
		hsa_selectedRect = new Rect(566f, 156f, 90f, 17f);
		xwingShipRect = new Rect(566f, 156f, 68f, 62f);
		darthShipRect = new Rect(566f, 156f, 59f, 62f);
		ywingShipRect = new Rect(566f, 156f, 69f, 62f);
		tieShipRect = new Rect(566f, 156f, 58f, 62f);
		falconShipRect = new Rect(566f, 156f, 71f, 62f);
		escapeRect = new Rect(208f, 166f, 127f, 20f);
		dog_fightRect = new Rect(208f, 166f, 127f, 20f);
		cannonsRect = new Rect(208f, 189f, 127f, 20f);
		obstaclesRect = new Rect(208f, 214f, 127f, 20f);
		hanRect = new Rect(208f, 239f, 127f, 20f);
		darthRect = new Rect(208f, 239f, 127f, 20f);
		exhaust_portRect = new Rect(208f, 264f, 127f, 20f);
		small_boxRect = new Rect(193f, 150f, 159f, 149f);
		small_line_easyRect = new Rect(135f, 73f, 63f, 6f);
		small_line_mediumRect = new Rect(150f, 196f, 48f, 6f);
		small_line_hardRect = new Rect(135f, 220f, 63f, 6f);
		small_line_jediRect = new Rect(129f, 243f, 69f, 6f);
		easyRect = new Rect(82f, 167f, 90f, 17f);
		mediumRect = new Rect(82f, 190f, 90f, 17f);
		hardRect = new Rect(82f, 213f, 90f, 17f);
		jediRect = new Rect(82f, 237f, 90f, 17f);
		canDrawGUI = false;
		leftSliderBuffer = 43;
		topSliderBuffer = -30;
		showing = false;
		alpha = 0f;
		sw = 810;
		sh = 540;
		level = 1;
		levelTR = 1;
		levelDF = 1;
		levelHS = 1;
		selectedMode = 0;
		btnText = new ArrayList();
		MISSION_MODE = 0;
		ARCADE_MODE = 1;
		currentGameMode = MISSION_MODE;
		isMouseDown = false;
		screenRect = new Rect(0f, 0f, sw, sh);
		isEscapeSelected = true;
		isDogFightSelected = false;
		isCannonsSelected = false;
		isObstaclesSelected = false;
		isHanSelected = false;
		isDarthSelected = false;
		isExhaustSelected = false;
		selectedMissionLevel = 0;
		currentMode = 0;
		isXwingSelected = true;
		isDarthTieSelected = false;
		isYwingSelected = false;
		isTieSelected = false;
		isFalconSelected = false;
	}

	public void Start()
	{
		btnText.Add("Trench");
		btnText.Add("Dog Fight");
		levelTR = DataManager.getHighestTrenchRunSubLevel();
		levelDF = DataManager.getHighestDogFightSubLevel();
		levelHS = DataManager.getHighestHanSoloSubLevel();
		difficultySelection = PlayerPrefs.GetInt("difficulty");
		currentDifficulty = difficultySelection;
		int num = difficultySelection;
		if (num == DifficultySettings.EASY)
		{
			currentSmallLineRect = small_line_easyRect;
		}
		else if (num == DifficultySettings.MEDIUM)
		{
			currentSmallLineRect = small_line_mediumRect;
		}
		else if (num == DifficultySettings.HARD)
		{
			currentSmallLineRect = small_line_hardRect;
		}
		else if (num == DifficultySettings.JEDI)
		{
			currentSmallLineRect = small_line_jediRect;
		}
		lastRect = currentSmallLineRect;
		level = levelTR;
		maxLevelToShow = level;
		shipMode = ShipModes.SHIP_XWING;
		StartCoroutine_Auto(loadImages());
		UnityEngine.Debug.Log("--------------- Playnow: " + levelTR + ", " + levelDF);
	}

	private IEnumerator loadImages()
	{
		return new loadImages_0024429(this).GetEnumerator();
	}

	public void OnGUI()
	{
		if (!canDrawGUI)
		{
			return;
		}
		GUI.depth = 2;
		int num = 1;
		Color color = GUI.color;
		color.r = num;
		Color color3 = GUI.color = color;
		int num2 = 1;
		Color color4 = GUI.color;
		color4.g = num2;
		Color color6 = GUI.color = color4;
		int num3 = 1;
		Color color7 = GUI.color;
		color7.b = num3;
		Color color9 = GUI.color = color7;
		float a = alpha;
		Color color10 = GUI.color;
		color10.a = a;
		Color color12 = GUI.color = color10;
		if (alpha != 0f)
		{
			Vector3 mousePosition = UnityEngine.Input.mousePosition;
			mx = mousePosition.x - ((float)Screen.width * 0.5f - 405f);
			float num4 = sh;
			Vector3 mousePosition2 = UnityEngine.Input.mousePosition;
			my = num4 - (mousePosition2.y - ((float)Screen.height * 0.5f - 270f));
			isMouseDown = false;
			if (screenRect.Contains(new Vector2(mx, my)) && Input.GetMouseButtonUp(0))
			{
				isMouseDown = true;
			}
			if (transparencyMissionRect.Contains(new Vector2(mx, my)) && isMouseDown)
			{
				currentGameMode = MISSION_MODE;
			}
			else if (transparencyArcadeRect.Contains(new Vector2(mx, my)) && isMouseDown)
			{
				currentGameMode = ARCADE_MODE;
			}
			if (currentGameMode == ARCADE_MODE)
			{
				float r = 0.5f;
				Color color13 = GUI.color;
				color13.r = r;
				Color color15 = GUI.color = color13;
				float g = 0.5f;
				Color color16 = GUI.color;
				color16.g = g;
				Color color18 = GUI.color = color16;
				float b = 0.5f;
				Color color19 = GUI.color;
				color19.b = b;
				Color color21 = GUI.color = color19;
			}
			GUI.BeginGroup(new Rect((float)Screen.width * 0.5f - 405f, (float)Screen.height * 0.5f - 270f, 810f, 540f));
			drawMission();
			if (currentGameMode == MISSION_MODE)
			{
				float r2 = 0.5f;
				Color color22 = GUI.color;
				color22.r = r2;
				Color color24 = GUI.color = color22;
				float g2 = 0.5f;
				Color color25 = GUI.color;
				color25.g = g2;
				Color color27 = GUI.color = color25;
				float b2 = 0.5f;
				Color color28 = GUI.color;
				color28.b = b2;
				Color color30 = GUI.color = color28;
			}
			else
			{
				int num5 = 1;
				Color color31 = GUI.color;
				color31.r = num5;
				Color color33 = GUI.color = color31;
				int num6 = 1;
				Color color34 = GUI.color;
				color34.g = num6;
				Color color36 = GUI.color = color34;
				int num7 = 1;
				Color color37 = GUI.color;
				color37.b = num7;
				Color color39 = GUI.color = color37;
			}
			drawArcade();
			GUI.EndGroup();
		}
	}

	private void checkDifficultyLevelSelection()
	{
		if (easyRect.Contains(new Vector2(mx, my)) && isMouseDown)
		{
			UnityEngine.Debug.Log("click easy");
			difficultySelection = DifficultySettings.EASY;
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			resetSelectedMissions();
			selectedMissionLevel = 0;
			isEscapeSelected = true;
		}
		else if (mediumRect.Contains(new Vector2(mx, my)) && isMouseDown)
		{
			UnityEngine.Debug.Log("click medium");
			difficultySelection = DifficultySettings.MEDIUM;
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			resetSelectedMissions();
			selectedMissionLevel = 0;
			isEscapeSelected = true;
		}
		else if (hardRect.Contains(new Vector2(mx, my)) && isMouseDown)
		{
			UnityEngine.Debug.Log("click hard");
			difficultySelection = DifficultySettings.HARD;
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			resetSelectedMissions();
			selectedMissionLevel = 0;
			isEscapeSelected = true;
		}
		else if (jediRect.Contains(new Vector2(mx, my)) && isMouseDown)
		{
			UnityEngine.Debug.Log("click jedi");
			difficultySelection = DifficultySettings.JEDI;
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			resetSelectedMissions();
			selectedMissionLevel = 0;
			isEscapeSelected = true;
		}
		int num = difficultySelection;
		if (num == DifficultySettings.EASY)
		{
			currentSmallLineRect = small_line_easyRect;
			GUI.DrawTexture(easyRect, easy_selected_img);
			GUI.DrawTexture(mediumRect, medium_deselected_img);
			GUI.DrawTexture(hardRect, hard_deselected_img);
			GUI.DrawTexture(jediRect, jedi_deselected_img);
		}
		else if (num == DifficultySettings.MEDIUM)
		{
			currentSmallLineRect = small_line_mediumRect;
			GUI.DrawTexture(easyRect, easy_deselected_img);
			GUI.DrawTexture(mediumRect, medium_selected_img);
			GUI.DrawTexture(hardRect, hard_deselected_img);
			GUI.DrawTexture(jediRect, jedi_deselected_img);
		}
		else if (num == DifficultySettings.HARD)
		{
			currentSmallLineRect = small_line_hardRect;
			GUI.DrawTexture(easyRect, easy_deselected_img);
			GUI.DrawTexture(mediumRect, medium_deselected_img);
			GUI.DrawTexture(hardRect, hard_selected_img);
			GUI.DrawTexture(jediRect, jedi_deselected_img);
		}
		else if (num == DifficultySettings.JEDI)
		{
			currentSmallLineRect = small_line_jediRect;
			GUI.DrawTexture(easyRect, easy_deselected_img);
			GUI.DrawTexture(mediumRect, medium_deselected_img);
			GUI.DrawTexture(hardRect, hard_deselected_img);
			GUI.DrawTexture(jediRect, jedi_selected_img);
		}
		if (currentDifficulty != difficultySelection)
		{
			SettingsDelegate.difficulty = difficultySelection;
			PlayerPrefs.SetInt("difficulty", difficultySelection);
		}
		currentDifficulty = difficultySelection;
		drawSmallLine();
	}

	private void drawSmallLine()
	{
		GUI.DrawTexture(currentSmallLineRect, small_line_img);
	}

	private void checkMissionClickLocations(int level)
	{
		if (escapeRect.Contains(new Vector2(mx, my)))
		{
			UnityEngine.Debug.Log("click escape");
			resetSelectedMissions();
			isEscapeSelected = true;
			selectedMissionLevel = GameLevels.ESCAPE;
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
		}
		else if (dog_fightRect.Contains(new Vector2(mx, my)) && level >= 0)
		{
			UnityEngine.Debug.Log("click dogfight");
			resetSelectedMissions();
			isDogFightSelected = true;
			selectedMissionLevel = GameLevels.DOG_FIGHT;
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
		}
		else if (cannonsRect.Contains(new Vector2(mx, my)) && level >= 1)
		{
			UnityEngine.Debug.Log("click cannons");
			resetSelectedMissions();
			isCannonsSelected = true;
			selectedMissionLevel = GameLevels.CANNONS;
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
		}
		else if (obstaclesRect.Contains(new Vector2(mx, my)) && level >= 2)
		{
			UnityEngine.Debug.Log("click obstacles");
			resetSelectedMissions();
			isObstaclesSelected = true;
			selectedMissionLevel = GameLevels.OBSTACLES;
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
		}
		else if (hanRect.Contains(new Vector2(mx, my)) && level >= 3)
		{
			UnityEngine.Debug.Log("click han solo");
			resetSelectedMissions();
			isHanSelected = true;
			selectedMissionLevel = GameLevels.HAN_SOLO;
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
		}
		else if (darthRect.Contains(new Vector2(mx, my)) && level >= 4)
		{
			UnityEngine.Debug.Log("click darth");
			resetSelectedMissions();
			isDarthSelected = true;
			selectedMissionLevel = GameLevels.DARTH_VADER_CHASE;
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
		}
		else if (exhaust_portRect.Contains(new Vector2(mx, my)) && level >= 5)
		{
			UnityEngine.Debug.Log("click exhaust");
			resetSelectedMissions();
			isExhaustSelected = true;
			selectedMissionLevel = GameLevels.EXHAUST_PORT;
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
		}
	}

	private void resetSelectedMissions()
	{
		isEscapeSelected = false;
		isDogFightSelected = false;
		isCannonsSelected = false;
		isObstaclesSelected = false;
		isHanSelected = false;
		isDarthSelected = false;
		isExhaustSelected = false;
	}

	private void drawMission()
	{
		GUI.DrawTexture(transparencyMissionRect, transparency_img);
		GUI.DrawTexture(MissionTitleRect, mission_mode_img);
		GUI.DrawTexture(missionPlayBtnRect, play_btn_img);
		GUI.DrawTexture(missionDividerLineRect, divider_line_img);
		GUI.DrawTexture(missionModeDescRect, mission_desc_img);
		GUI.DrawTexture(small_boxRect, small_box_img);
		highest = DataManager.getHighestMissionlevelComplete();
		checkDifficultyLevelSelection();
		if (isMouseDown)
		{
			checkMissionClickLocations(highest);
		}
		switch (highest)
		{
		case -1:
			escapeImage = escape_selected_img;
			dogFightImage = dog_fight_locked_img;
			cannonsImage = cannons_locked_img;
			obstaclesImage = obstacles_locked_img;
			hanImage = han_locked_img;
			darthImage = darth_locked_img;
			exhaustImage = exhaust_locked_img;
			break;
		case 0:
			escapeImage = ((!isEscapeSelected) ? escape_not_selected_img : escape_selected_img);
			dogFightImage = ((!isDogFightSelected) ? dog_fight_not_selected_img : dog_fight_selected_img);
			cannonsImage = cannons_locked_img;
			obstaclesImage = obstacles_locked_img;
			hanImage = han_locked_img;
			darthImage = darth_locked_img;
			exhaustImage = exhaust_locked_img;
			break;
		case 1:
			escapeImage = ((!isEscapeSelected) ? escape_not_selected_img : escape_selected_img);
			dogFightImage = ((!isDogFightSelected) ? dog_fight_not_selected_img : dog_fight_selected_img);
			cannonsImage = ((!isCannonsSelected) ? cannons_not_selected_img : cannons_selected_img);
			obstaclesImage = obstacles_locked_img;
			hanImage = han_locked_img;
			darthImage = darth_locked_img;
			exhaustImage = exhaust_locked_img;
			break;
		case 2:
			escapeImage = ((!isEscapeSelected) ? escape_not_selected_img : escape_selected_img);
			dogFightImage = ((!isDogFightSelected) ? dog_fight_not_selected_img : dog_fight_selected_img);
			cannonsImage = ((!isCannonsSelected) ? cannons_not_selected_img : cannons_selected_img);
			obstaclesImage = ((!isObstaclesSelected) ? obstacles_not_selected_img : obstacles_selected_img);
			hanImage = han_locked_img;
			darthImage = darth_locked_img;
			exhaustImage = exhaust_locked_img;
			break;
		case 3:
			escapeImage = ((!isEscapeSelected) ? escape_not_selected_img : escape_selected_img);
			dogFightImage = ((!isDogFightSelected) ? dog_fight_not_selected_img : dog_fight_selected_img);
			cannonsImage = ((!isCannonsSelected) ? cannons_not_selected_img : cannons_selected_img);
			obstaclesImage = ((!isObstaclesSelected) ? obstacles_not_selected_img : obstacles_selected_img);
			hanImage = ((!isHanSelected) ? han_not_selected_img : han_selected_img);
			darthImage = darth_locked_img;
			exhaustImage = exhaust_locked_img;
			break;
		case 4:
			escapeImage = ((!isEscapeSelected) ? escape_not_selected_img : escape_selected_img);
			dogFightImage = ((!isDogFightSelected) ? dog_fight_not_selected_img : dog_fight_selected_img);
			cannonsImage = ((!isCannonsSelected) ? cannons_not_selected_img : cannons_selected_img);
			obstaclesImage = ((!isObstaclesSelected) ? obstacles_not_selected_img : obstacles_selected_img);
			hanImage = ((!isHanSelected) ? han_not_selected_img : han_selected_img);
			darthImage = ((!isDarthSelected) ? darth_not_selected_img : darth_selected_img);
			exhaustImage = exhaust_locked_img;
			break;
		case 5:
			escapeImage = ((!isEscapeSelected) ? escape_not_selected_img : escape_selected_img);
			dogFightImage = ((!isDogFightSelected) ? dog_fight_not_selected_img : dog_fight_selected_img);
			cannonsImage = ((!isCannonsSelected) ? cannons_not_selected_img : cannons_selected_img);
			obstaclesImage = ((!isObstaclesSelected) ? obstacles_not_selected_img : obstacles_selected_img);
			hanImage = ((!isHanSelected) ? han_not_selected_img : han_selected_img);
			darthImage = ((!isDarthSelected) ? darth_not_selected_img : darth_selected_img);
			exhaustImage = ((!isExhaustSelected) ? exhaust_not_selected_img : exhaust_selected_img);
			break;
		case 6:
			escapeImage = ((!isEscapeSelected) ? escape_not_selected_img : escape_selected_img);
			dogFightImage = ((!isDogFightSelected) ? dog_fight_not_selected_img : dog_fight_selected_img);
			cannonsImage = ((!isCannonsSelected) ? cannons_not_selected_img : cannons_selected_img);
			obstaclesImage = ((!isObstaclesSelected) ? obstacles_not_selected_img : obstacles_selected_img);
			hanImage = ((!isHanSelected) ? han_not_selected_img : han_selected_img);
			darthImage = ((!isDarthSelected) ? darth_not_selected_img : darth_selected_img);
			exhaustImage = ((!isExhaustSelected) ? exhaust_not_selected_img : exhaust_selected_img);
			break;
		}
		GUI.DrawTexture(escapeRect, escapeImage);
		GUI.DrawTexture(dog_fightRect, dogFightImage);
		GUI.DrawTexture(cannonsRect, cannonsImage);
		GUI.DrawTexture(obstaclesRect, obstaclesImage);
		GUI.DrawTexture(hanRect, hanImage);
		GUI.DrawTexture(darthRect, darthImage);
		GUI.DrawTexture(exhaust_portRect, exhaustImage);
		if (missionPlayBtnRect.Contains(new Vector2(mx, my)) && isMouseDown)
		{
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			DataManager.setStartingLevel(selectedMissionLevel);
			StartCoroutine_Auto(hide());
			MainMenu.getInstance().startGamePlay();
		}
	}

	private void drawArcade()
	{
		GUI.DrawTexture(transparencyArcadeRect, transparency_img);
		GUI.DrawTexture(ArcadeTitleRect, arcade_mode_img);
		GUI.DrawTexture(arcadePlayBtnRect, play_btn_img);
		GUI.DrawTexture(arcadeDividerLineTopRect, divider_line_img);
		GUI.DrawTexture(arcadeDividerLineMiddleRect, divider_line_img);
		GUI.DrawTexture(arcadeDividerLineRect, divider_line_img);
		GUI.DrawTexture(arcadeModeDescRect, arcade_desc_img);
		GUI.DrawTexture(ArcadeLevelRect, arcade_level_img);
		GUI.DrawTexture(pickYourShipRect, pickShip_img);
		if (tfa_selectedRect.Contains(new Vector2(mx, my)) && isMouseDown)
		{
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			resetSelectedShip();
			shipMode = ShipModes.SHIP_XWING;
			isXwingSelected = true;
			selectedMode = 0;
		}
		else if (dfa_selectedRect.Contains(new Vector2(mx, my)) && isMouseDown)
		{
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			resetSelectedShip();
			shipMode = ShipModes.SHIP_XWING;
			isXwingSelected = true;
			selectedMode = 1;
		}
		else if (hsa_selectedRect.Contains(new Vector2(mx, my)) && isMouseDown)
		{
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			resetSelectedShip();
			shipMode = ShipModes.SHIP_FALCON;
			isFalconSelected = true;
			selectedMode = 2;
		}
		switch (selectedMode)
		{
		case 0:
			GUI.DrawTexture(tfa_selectedRect, tfa_selected_img);
			GUI.DrawTexture(dfa_selectedRect, dfa_not_selected_img);
			GUI.DrawTexture(hsa_selectedRect, hsa_not_selected_img);
			break;
		case 1:
			GUI.DrawTexture(tfa_selectedRect, tfa_not_selected_img);
			GUI.DrawTexture(dfa_selectedRect, dfa_selected_img);
			GUI.DrawTexture(hsa_selectedRect, hsa_not_selected_img);
			break;
		case 2:
			GUI.DrawTexture(tfa_selectedRect, tfa_not_selected_img);
			GUI.DrawTexture(dfa_selectedRect, dfa_not_selected_img);
			GUI.DrawTexture(hsa_selectedRect, hsa_selected_img);
			break;
		}
		if (selectedMode != currentMode)
		{
			if (selectedMode == 0)
			{
				level = levelTR;
			}
			else if (selectedMode == 1)
			{
				level = levelDF;
			}
			else if (selectedMode == 2)
			{
				level = levelHS;
			}
			maxLevelToShow = level;
		}
		drawShipSelection();
		checked
		{
			GUI.Label(new Rect(435 + leftSliderBuffer, 278 + topSliderBuffer, 10f, 24f), "1");
			GUI.Label(new Rect(470 + 184 + 25 + leftSliderBuffer, 278 + topSliderBuffer, 20f, 24f), maxLevelToShow.ToString());
			if (selectedMode == 0)
			{
				level = Mathf.FloorToInt(GUI.HorizontalSlider(new Rect(474 + leftSliderBuffer, 283 + topSliderBuffer, 180f, 24f), level, 1f, levelTR));
			}
			else if (selectedMode == 1)
			{
				level = Mathf.FloorToInt(GUI.HorizontalSlider(new Rect(474 + leftSliderBuffer, 283 + topSliderBuffer, 180f, 24f), level, 1f, levelDF));
			}
			else if (selectedMode == 2)
			{
				level = Mathf.FloorToInt(GUI.HorizontalSlider(new Rect(474 + leftSliderBuffer, 283 + topSliderBuffer, 180f, 24f), level, 1f, levelHS));
			}
			currentMode = selectedMode;
			GUI.Label(new Rect(446 + 113 + leftSliderBuffer, 295 + topSliderBuffer, 60f, 24f), level.ToString());
			if (arcadePlayBtnRect.Contains(new Vector2(mx, my)) && isMouseDown)
			{
				MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
				switch (selectedMode)
				{
				case 0:
					DataManager.setStartingLevel(GameLevels.TRENCH_RUN_ARCADE);
					break;
				case 1:
					DataManager.setStartingLevel(GameLevels.DOG_FIGHT_ARCADE);
					break;
				case 2:
					DataManager.setStartingLevel(GameLevels.HAN_SOLO_ARCADE);
					break;
				}
				if (selectedMode == 0)
				{
					DataManager.setStartingTrenchRunArcadeSubLevel(level);
				}
				else if (selectedMode == 1)
				{
					DataManager.setstartingDogFightArcadeSubLevel(level);
				}
				else if (selectedMode == 2)
				{
					DataManager.setStartingHanSoloArcadeSubLevel(level);
				}
				StartCoroutine_Auto(hide());
				MainMenu.getInstance().startGamePlay();
			}
		}
	}

	private void drawShipSelection()
	{
		if (xwingShipRect.Contains(new Vector2(mx, my)) && isMouseDown && (selectedMode == 0 || selectedMode == 1))
		{
			resetSelectedShip();
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			shipMode = ShipModes.SHIP_XWING;
			isXwingSelected = true;
		}
		else if (darthShipRect.Contains(new Vector2(mx, my)) && isMouseDown && selectedMode == 1)
		{
			resetSelectedShip();
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			shipMode = ShipModes.SHIP_DARTH_TIE;
			isDarthTieSelected = true;
		}
		else if (ywingShipRect.Contains(new Vector2(mx, my)) && isMouseDown && (selectedMode == 0 || selectedMode == 1))
		{
			resetSelectedShip();
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			shipMode = ShipModes.SHIP_YWING;
			isYwingSelected = true;
		}
		else if (tieShipRect.Contains(new Vector2(mx, my)) && isMouseDown && selectedMode == 1)
		{
			resetSelectedShip();
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			shipMode = ShipModes.SHIP_TIE_FIGHTER;
			isTieSelected = true;
		}
		else if (falconShipRect.Contains(new Vector2(mx, my)) && isMouseDown)
		{
			resetSelectedShip();
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			shipMode = ShipModes.SHIP_FALCON;
			isFalconSelected = true;
		}
		PlayerPrefs.SetInt("shipIndex", shipMode);
		switch (selectedMode)
		{
		case 0:
			xwingToShow = ((!isXwingSelected) ? xwing_img : xwing_selected_img);
			darthToShow = darth_faded_img;
			ywingToShow = ((!isYwingSelected) ? ywing_img : ywing_selected_img);
			tieToShow = tie_faded_img;
			falconToShow = ((!isFalconSelected) ? falcon_img : falcon_selected_img);
			break;
		case 1:
			xwingToShow = ((!isXwingSelected) ? xwing_img : xwing_selected_img);
			darthToShow = ((!isDarthTieSelected) ? darth_img : darthTie_selected_img);
			ywingToShow = ((!isYwingSelected) ? ywing_img : ywing_selected_img);
			tieToShow = ((!isTieSelected) ? tie_img : tie_selected_img);
			falconToShow = ((!isFalconSelected) ? falcon_img : falcon_selected_img);
			break;
		case 2:
			xwingToShow = xwing_faded_img;
			darthToShow = darth_faded_img;
			ywingToShow = ywing_faded_img;
			tieToShow = tie_faded_img;
			falconToShow = falcon_selected_img;
			break;
		}
		GUI.DrawTexture(xwingShipRect, xwingToShow);
		GUI.DrawTexture(darthShipRect, darthToShow);
		GUI.DrawTexture(ywingShipRect, ywingToShow);
		GUI.DrawTexture(tieShipRect, tieToShow);
		GUI.DrawTexture(falconShipRect, falconToShow);
	}

	private void resetSelectedShip()
	{
		isXwingSelected = false;
		isDarthTieSelected = false;
		isYwingSelected = false;
		isTieSelected = false;
		isFalconSelected = false;
	}

	private void finalizeHide()
	{
		alpha = 0f;
		MainMenu.getInstance().handleHideComplete();
	}

	private void finalizeShow()
	{
		alpha = 1f;
		MainMenu.getInstance().handleShowComplete();
	}

	public IEnumerator hide()
	{
		return new hide_0024237(this).GetEnumerator();
	}

	public IEnumerator show()
	{
		return new show_0024231(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
