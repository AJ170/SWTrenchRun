using Boo.Lang;
using Boo.Lang.Runtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Xml;
using UnityEngine;
using UnityScript.Lang;
using UnityScript.Scripting;

[Serializable]
public class Leaderboard : MonoBehaviour, IEvaluationDomainProvider
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class show_0024235 : GenericGenerator<WaitForSeconds>
	{
		internal Leaderboard _0024self_1017;

		public show_0024235(Leaderboard self_)
		{
			_0024self_1017 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1017);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class hide_0024241 : GenericGenerator<WaitForSeconds>
	{
		internal Leaderboard _0024self_1015;

		public hide_0024241(Leaderboard self_)
		{
			_0024self_1015 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1015);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class resolveBaseURL_0024248 : GenericGenerator<WWW>
	{
		internal Leaderboard _0024self_1002;

		public resolveBaseURL_0024248(Leaderboard self_)
		{
			_0024self_1002 = self_;
		}

		public override IEnumerator<WWW> GetEnumerator()
		{
			return new _0024(_0024self_1002);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class getScore_0024250 : GenericGenerator<WWW>
	{
		internal int _0024modeToGet1012;

		internal Leaderboard _0024self_1013;

		public getScore_0024250(int modeToGet, Leaderboard self_)
		{
			_0024modeToGet1012 = modeToGet;
			_0024self_1013 = self_;
		}

		public override IEnumerator<WWW> GetEnumerator()
		{
			return new _0024(_0024modeToGet1012, _0024self_1013);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class addScore_0024261 : GenericGenerator<WWW>
	{
		internal Leaderboard _0024self_1007;

		public addScore_0024261(Leaderboard self_)
		{
			_0024self_1007 = self_;
		}

		public override IEnumerator<WWW> GetEnumerator()
		{
			return new _0024(_0024self_1007);
		}
	}

	[Serializable]
	public class EvaluationContext_0024455 : EvaluationContext
	{
		public string tempStr;

		public UnityScript.Lang.Array ary;

		public int i;

		public Hash row;

		public IEnumerator ___iterator262;

		public int index;

		public Hash rank;

		public string data;

		public EvaluationContext_0024455(IEvaluationDomainProvider container)
			: base(container)
		{
		}
	}

	public static string VIEW_ENTER_NAME = "viewEnterName";

	public static string VIEW_ADD_SCORE_MISSION = "viewAddScoreMission";

	public static string VIEW_ADD_SCORE_ARCADE = "viewAddScoreArcade";

	public static string VIEW_LEADERBOARD_MISSION = "viewLeaderboardMission";

	public static string VIEW_LEADERBOARD_TRA = "viewLeaderboardTRA";

	public static string VIEW_LEADERBOARD_DFA = "viewLeaderboardDFA";

	public static string VIEW_LEADERBOARD_HSA = "viewLeaderboardHSA";

	public static int MODE_MISSION = 0;

	public static int MODE_TRA = 5;

	public static int MODE_DFA = 6;

	public static int MODE_HSA = 7;

	public static string currentView;

	public static float score;

	public static int level;

	public static int modeID;

	public static string baseAddScoreURL = "http://209.20.75.96:8080/starwars/addscore.jspx";

	public static string baseGetScoreURL = "http://209.20.75.96:8080/starwars/json.jspx";

	public bool showing;

	public Texture2D enterNameBG;

	public Texture2D addMissionScoreBG;

	public Texture2D addArcadeScoreBG;

	public Texture2D missionLeaderboardBG;

	public Texture2D arcadeLeaderboardBG;

	public Texture2D mission_Selected;

	public Texture2D mission_NotSelected;

	public Texture2D TRA_Selected;

	public Texture2D TRA_NotSelected;

	public Texture2D DFA_Selected;

	public Texture2D DFA_NotSelected;

	public Texture2D HSA_Selected;

	public Texture2D HSA_NotSelected;

	public Texture2D loadingTexture;

	public GUISkin fontRow;

	public GUISkin fontM22;

	public GUISkin fontM24;

	public GUISkin fontAddedScore;

	public GUIStyle scoreStyle;

	public GUIStyle levelStyle;

	public GUIStyle playerStyle;

	public GUIStyle playerMissionStyle;

	public GUIStyle addScoreStyle;

	public GUIStyle addLevelStyle;

	public GUIStyle addPlayerStyle;

	public GUIStyle rankStyle;

	private float alpha;

	private int sw;

	private int sh;

	private bool isMouseDown;

	private bool isMouseReleased;

	private float mx;

	private float my;

	private Rect fullRect;

	private Rect missionButtonRect;

	private Rect TRAButtonRect;

	private Rect DFAButtonRect;

	private Rect HSAButtonRect;

	private UnityScript.Lang.Array rows;

	private bool isLoading;

	private int charCounter;

	private Rect startingRow_viewScores;

	private int viewNormalLeft;

	private int viewNormalTop;

	private int rowSpacer;

	private Rect addedScoreRect;

	public Rect addedRankRect;

	private Rect submitNameRect;

	private Rect txtNameRect;

	private string userNameEntered;

	private bool showNameAlert;

	private bool scoreSubmitted;

	private bool requestedScore;

	private Hash addedRank;

	private Hash playerScore;

	private UnityScript.Lang.Array rankings;

	private UnityScript.Lang.Array addRankAry;

	protected EvaluationDomain _domain457;

	public Leaderboard()
	{
		showing = false;
		alpha = 0f;
		sw = 810;
		sh = 540;
		isMouseDown = false;
		isMouseReleased = false;
		fullRect = new Rect(0f, 0f, sw, sh);
		missionButtonRect = new Rect(267f, 117f, 85f, 26f);
		TRAButtonRect = new Rect(372f, 117f, 85f, 26f);
		DFAButtonRect = new Rect(475f, 117f, 85f, 26f);
		HSAButtonRect = new Rect(579f, 117f, 85f, 26f);
		rows = new UnityScript.Lang.Array();
		isLoading = false;
		charCounter = 0;
		startingRow_viewScores = new Rect(150f, 196f, 159f, 20f);
		viewNormalLeft = 180;
		viewNormalTop = 194;
		rowSpacer = 21;
		addedScoreRect = new Rect(157f, 246f, 119f, 24f);
		addedRankRect = new Rect(196f, 327f, 100f, 24f);
		submitNameRect = new Rect(521f, 269f, 77f, 23f);
		txtNameRect = new Rect(322f, 217f, 381f, 36f);
		userNameEntered = "Enter Name";
		showNameAlert = false;
		scoreSubmitted = false;
		requestedScore = false;
		addRankAry = new UnityScript.Lang.Array();
	}

	public void Start()
	{
		UnityEngine.Debug.Log("Leaderboard.Start()");
		StartCoroutine_Auto(resolveBaseURL());
	}

	public IEnumerator resolveBaseURL()
	{
		return new resolveBaseURL_0024248(this).GetEnumerator();
	}

	private XmlDocument parseXML(string data)
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.LoadXml(data);
		xmlDocument.PreserveWhitespace = true;
		return xmlDocument;
	}

	public void Update()
	{
		if (Extensions.get_length(Input.inputString) < 1)
		{
			return;
		}
		int num = default(int);
		char c = default(char);
		charCounter = -1;
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(userNameEntered);
		checked
		{
			while (enumerator.MoveNext())
			{
				object current = enumerator.Current;
				num = Convert.ToInt32(current);
				UnityRuntimeServices.Update(enumerator, current);
				charCounter++;
				UnityEngine.Debug.Log("ascii Code? " + current + ", " + num);
				UnityRuntimeServices.Update(enumerator, current);
				if (!RuntimeServices.EqualityOperator(current, "\b") && !RuntimeServices.EqualityOperator(current, "\n") && num != 10 && (((num < 65 || num > 122) && (num < 48 || num > 57)) || num == 91 || num == 93 || num == 92 || num == 94 || num == 96 || num == 32) && userNameEntered.Length > 0)
				{
					userNameEntered = userNameEntered.Substring(0, charCounter) + userNameEntered.Substring(charCounter + 1);
				}
			}
		}
	}

	public void OnGUI()
	{
		GUI.depth = 2;
		float a = alpha;
		Color color = GUI.color;
		color.a = a;
		Color color3 = GUI.color = color;
		if (alpha == 0f)
		{
			return;
		}
		if (Input.GetMouseButtonDown(0) && ScreenInfo.windowInFocus)
		{
			isMouseDown = true;
		}
		else if (Input.GetMouseButtonUp(0) || !ScreenInfo.windowInFocus)
		{
			if (ScreenInfo.windowInFocus && isMouseDown)
			{
				isMouseReleased = true;
			}
			isMouseDown = false;
		}
		Vector3 mousePosition = UnityEngine.Input.mousePosition;
		mx = mousePosition.x - ((float)Screen.width * 0.5f - 405f);
		float num = sh;
		Vector3 mousePosition2 = UnityEngine.Input.mousePosition;
		my = num - (mousePosition2.y - ((float)Screen.height * 0.5f - 270f));
		if (missionButtonRect.Contains(new Vector2(mx, my)) && isMouseReleased)
		{
			currentView = VIEW_LEADERBOARD_MISSION;
			StartCoroutine_Auto(getScore(MODE_MISSION));
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			isMouseReleased = true;
		}
		if (TRAButtonRect.Contains(new Vector2(mx, my)) && isMouseReleased)
		{
			currentView = VIEW_LEADERBOARD_TRA;
			StartCoroutine_Auto(getScore(MODE_TRA));
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			isMouseReleased = true;
		}
		if (DFAButtonRect.Contains(new Vector2(mx, my)) && isMouseReleased)
		{
			currentView = VIEW_LEADERBOARD_DFA;
			StartCoroutine_Auto(getScore(MODE_DFA));
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			isMouseReleased = true;
		}
		if (HSAButtonRect.Contains(new Vector2(mx, my)) && isMouseReleased)
		{
			currentView = VIEW_LEADERBOARD_HSA;
			StartCoroutine_Auto(getScore(MODE_HSA));
			MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
			isMouseReleased = true;
		}
		isMouseReleased = false;
		GUI.BeginGroup(new Rect((float)Screen.width * 0.5f - 405f, (float)Screen.height * 0.5f - 270f, 810f, 540f));
		string a2 = currentView;
		if (a2 == VIEW_ENTER_NAME)
		{
			drawEnterName();
		}
		else if (a2 == VIEW_ADD_SCORE_MISSION)
		{
			GUI.DrawTexture(fullRect, mission_NotSelected);
			GUI.DrawTexture(fullRect, TRA_NotSelected);
			GUI.DrawTexture(fullRect, DFA_NotSelected);
			GUI.DrawTexture(fullRect, HSA_NotSelected);
			drawLeaderboardAddMission();
			if (rows.length > 0)
			{
				drawMissionAddRows();
			}
		}
		else if (a2 == VIEW_ADD_SCORE_ARCADE)
		{
			GUI.DrawTexture(fullRect, mission_NotSelected);
			GUI.DrawTexture(fullRect, TRA_NotSelected);
			GUI.DrawTexture(fullRect, DFA_NotSelected);
			GUI.DrawTexture(fullRect, HSA_NotSelected);
			drawLeaderboardAddArcade();
			if (rows.length > 0)
			{
				drawArcadeAddRows();
			}
		}
		else if (a2 == VIEW_LEADERBOARD_MISSION)
		{
			GUI.DrawTexture(fullRect, mission_Selected);
			GUI.DrawTexture(fullRect, TRA_NotSelected);
			GUI.DrawTexture(fullRect, DFA_NotSelected);
			GUI.DrawTexture(fullRect, HSA_NotSelected);
			drawLeaderboardMission();
			if (rows.length > 0)
			{
				drawMissionRows();
			}
		}
		else if (a2 == VIEW_LEADERBOARD_DFA)
		{
			GUI.DrawTexture(fullRect, mission_NotSelected);
			GUI.DrawTexture(fullRect, TRA_NotSelected);
			GUI.DrawTexture(fullRect, DFA_Selected);
			GUI.DrawTexture(fullRect, HSA_NotSelected);
			drawLeaderboardArcade();
			if (rows.length > 0)
			{
				drawArcadeRows();
			}
		}
		else if (a2 == VIEW_LEADERBOARD_TRA)
		{
			GUI.DrawTexture(fullRect, mission_NotSelected);
			GUI.DrawTexture(fullRect, TRA_Selected);
			GUI.DrawTexture(fullRect, DFA_NotSelected);
			GUI.DrawTexture(fullRect, HSA_NotSelected);
			drawLeaderboardArcade();
			if (rows.length > 0)
			{
				drawArcadeRows();
			}
		}
		else if (a2 == VIEW_LEADERBOARD_HSA)
		{
			GUI.DrawTexture(fullRect, mission_NotSelected);
			GUI.DrawTexture(fullRect, TRA_NotSelected);
			GUI.DrawTexture(fullRect, DFA_NotSelected);
			GUI.DrawTexture(fullRect, HSA_Selected);
			drawLeaderboardArcade();
			if (rows.length > 0)
			{
				drawArcadeRows();
			}
		}
		if (isLoading)
		{
			GUI.DrawTexture(new Rect(0f, 0f, sw, sh), loadingTexture);
		}
		GUI.EndGroup();
	}

	private void drawMissionRows()
	{
		GUI.skin = fontRow;
		int num = 0;
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(rows);
		checked
		{
			while (enumerator.MoveNext())
			{
				Hash hash = (Hash)RuntimeServices.Coerce(enumerator.Current, typeof(Hash));
				IEnumerator enumerator2 = UnityRuntimeServices.GetEnumerator(hash.Keys);
				UnityRuntimeServices.Update(enumerator, hash);
				while (enumerator2.MoveNext())
				{
					object current = enumerator2.Current;
					if (RuntimeServices.EqualityOperator(current, "score"))
					{
						string text = Mathf.FloorToInt(RuntimeServices.UnboxSingle(hash[current])).ToString("n0");
						UnityRuntimeServices.Update(enumerator, hash);
						UnityRuntimeServices.Update(enumerator2, current);
						GUI.Label(new Rect(viewNormalLeft, viewNormalTop + num * rowSpacer, 159f, 20f), text, scoreStyle);
					}
					else if (RuntimeServices.EqualityOperator(current, "name"))
					{
						string s = hash[current].ToString();
						UnityRuntimeServices.Update(enumerator, hash);
						UnityRuntimeServices.Update(enumerator2, current);
						GUI.Label(new Rect(viewNormalLeft + 205, viewNormalTop + num * rowSpacer, 159f, 20f), WWW.UnEscapeURL(s), playerMissionStyle);
					}
				}
				num++;
				if (num == 10)
				{
					break;
				}
			}
		}
	}

	private void drawMissionAddRows()
	{
		GUI.skin = fontRow;
		int num = 0;
		int num2 = default(int);
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(rows);
		checked
		{
			while (enumerator.MoveNext())
			{
				Hash hash = (Hash)RuntimeServices.Coerce(enumerator.Current, typeof(Hash));
				IEnumerator enumerator2 = UnityRuntimeServices.GetEnumerator(hash.Keys);
				UnityRuntimeServices.Update(enumerator, hash);
				while (enumerator2.MoveNext())
				{
					object current = enumerator2.Current;
					if (RuntimeServices.EqualityOperator(current, "score"))
					{
						string text = Mathf.FloorToInt(RuntimeServices.UnboxSingle(hash[current])).ToString("n0");
						UnityRuntimeServices.Update(enumerator, hash);
						UnityRuntimeServices.Update(enumerator2, current);
						GUI.Label(new Rect(viewNormalLeft + 225, viewNormalTop + num * rowSpacer, 159f, 24f), text, addScoreStyle);
					}
					else if (RuntimeServices.EqualityOperator(current, "name"))
					{
						string s = hash[current].ToString();
						UnityRuntimeServices.Update(enumerator, hash);
						UnityRuntimeServices.Update(enumerator2, current);
						GUI.Label(new Rect(viewNormalLeft + 300, viewNormalTop + num * rowSpacer, 159f, 24f), WWW.UnEscapeURL(s), addPlayerStyle);
					}
				}
				num++;
				if (num == 10)
				{
					break;
				}
			}
			num2 = Mathf.FloorToInt(RuntimeServices.UnboxSingle(addedRank["rank"]));
			GUI.skin = fontAddedScore;
			GUI.Label(addedScoreRect, score.ToString("n0"));
			GUI.Label(addedRankRect, num2.ToString("n0"), rankStyle);
		}
	}

	private void drawArcadeRows()
	{
		GUI.skin = fontRow;
		int num = 0;
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(rows);
		checked
		{
			while (enumerator.MoveNext())
			{
				Hash hash = (Hash)RuntimeServices.Coerce(enumerator.Current, typeof(Hash));
				IEnumerator enumerator2 = UnityRuntimeServices.GetEnumerator(hash.Keys);
				UnityRuntimeServices.Update(enumerator, hash);
				while (enumerator2.MoveNext())
				{
					object current = enumerator2.Current;
					if (RuntimeServices.EqualityOperator(current, "score"))
					{
						string text = Mathf.FloorToInt(RuntimeServices.UnboxSingle(hash[current])).ToString("n0");
						UnityRuntimeServices.Update(enumerator, hash);
						UnityRuntimeServices.Update(enumerator2, current);
						GUI.Label(new Rect(viewNormalLeft, viewNormalTop + num * rowSpacer, 159f, 24f), text, scoreStyle);
					}
					else if (RuntimeServices.EqualityOperator(current, "rank"))
					{
						int rankValue = RuntimeServices.UnboxInt32(hash[current]);
						UnityRuntimeServices.Update(enumerator, hash);
						UnityRuntimeServices.Update(enumerator2, current);
						GUI.Label(text: getLevelFromRank(rankValue).ToString(), position: new Rect(viewNormalLeft + 205, viewNormalTop + num * rowSpacer, 159f, 24f), style: levelStyle);
					}
					else if (RuntimeServices.EqualityOperator(current, "name"))
					{
						string s = hash[current].ToString();
						UnityRuntimeServices.Update(enumerator, hash);
						UnityRuntimeServices.Update(enumerator2, current);
						GUI.Label(new Rect(viewNormalLeft + 335, viewNormalTop + num * rowSpacer, 159f, 24f), WWW.UnEscapeURL(s), playerStyle);
					}
				}
				num++;
				if (num == 10)
				{
					break;
				}
			}
		}
	}

	private void drawArcadeAddRows()
	{
		GUI.skin = fontRow;
		int num = 0;
		int num2 = default(int);
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(rows);
		checked
		{
			while (enumerator.MoveNext())
			{
				Hash hash = (Hash)RuntimeServices.Coerce(enumerator.Current, typeof(Hash));
				IEnumerator enumerator2 = UnityRuntimeServices.GetEnumerator(hash.Keys);
				UnityRuntimeServices.Update(enumerator, hash);
				while (enumerator2.MoveNext())
				{
					object current = enumerator2.Current;
					if (RuntimeServices.EqualityOperator(current, "score"))
					{
						string text = Mathf.FloorToInt(RuntimeServices.UnboxSingle(hash[current])).ToString("n0");
						UnityRuntimeServices.Update(enumerator, hash);
						UnityRuntimeServices.Update(enumerator2, current);
						GUI.Label(new Rect(viewNormalLeft + 225, viewNormalTop + num * rowSpacer, 159f, 24f), text, addScoreStyle);
					}
					else if (RuntimeServices.EqualityOperator(current, "rank"))
					{
						int rankValue = RuntimeServices.UnboxInt32(hash[current]);
						UnityRuntimeServices.Update(enumerator, hash);
						UnityRuntimeServices.Update(enumerator2, current);
						GUI.Label(text: getLevelFromRank(rankValue).ToString(), position: new Rect(viewNormalLeft + 300, viewNormalTop + num * rowSpacer, 159f, 24f), style: addLevelStyle);
					}
					else if (RuntimeServices.EqualityOperator(current, "name"))
					{
						string s = hash[current].ToString();
						UnityRuntimeServices.Update(enumerator, hash);
						UnityRuntimeServices.Update(enumerator2, current);
						GUI.Label(new Rect(viewNormalLeft + 340, viewNormalTop + num * rowSpacer, 159f, 24f), WWW.UnEscapeURL(s), addPlayerStyle);
					}
				}
				num++;
				if (num == 10)
				{
					break;
				}
			}
			num2 = Mathf.FloorToInt(RuntimeServices.UnboxSingle(addedRank["rank"]));
			GUI.skin = fontAddedScore;
			GUI.Label(addedScoreRect, score.ToString("n0"));
			GUI.Label(addedRankRect, num2.ToString("n0"), rankStyle);
		}
	}

	private int getLevelFromRank(int rankValue)
	{
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(rankings);
		while (enumerator.MoveNext())
		{
			Hash hash = (Hash)RuntimeServices.Coerce(enumerator.Current, typeof(Hash));
			IEnumerator enumerator2 = UnityRuntimeServices.GetEnumerator(hash.Keys);
			UnityRuntimeServices.Update(enumerator, hash);
			while (enumerator2.MoveNext())
			{
				object current = enumerator2.Current;
				if (RuntimeServices.EqualityOperator(current, rankValue.ToString()))
				{
					int result = int.Parse((string)RuntimeServices.Coerce(hash[current], typeof(string)));
					UnityRuntimeServices.Update(enumerator, hash);
					UnityRuntimeServices.Update(enumerator2, current);
					return result;
				}
			}
		}
		int result2 = default(int);
		return result2;
	}

	private void drawLeaderboardAddMission()
	{
		GUI.DrawTexture(fullRect, addMissionScoreBG);
	}

	private void drawLeaderboardAddArcade()
	{
		GUI.DrawTexture(fullRect, addArcadeScoreBG);
	}

	private void drawLeaderboardMission()
	{
		GUI.DrawTexture(fullRect, missionLeaderboardBG);
	}

	private void drawLeaderboardArcade()
	{
		GUI.DrawTexture(fullRect, arcadeLeaderboardBG);
	}

	private void drawEnterName()
	{
		GUI.DrawTexture(new Rect(0f, 0f, sw, sh), enterNameBG);
		GUI.skin = fontM24;
		userNameEntered = GUI.TextField(txtNameRect, userNameEntered, 10);
		if (txtNameRect.Contains(new Vector2(mx, my)) && isMouseDown && userNameEntered == "Enter Name")
		{
			userNameEntered = string.Empty;
		}
		if ((submitNameRect.Contains(new Vector2(mx, my)) && isMouseDown) || UnityEngine.Input.GetKeyUp(KeyCode.Return))
		{
			if (userNameEntered.Length < 1)
			{
				showNameAlert = true;
			}
			else
			{
				StartCoroutine_Auto(addScore());
			}
		}
		if (showNameAlert)
		{
			GUI.skin = fontM22;
			if (GUI.Button(new Rect((float)sw * 0.5f - 150f, (float)sh * 0.5f - 100f, 300f, 200f), "Please enter a valid\nplayer name"))
			{
				showNameAlert = false;
			}
		}
	}

	private IEnumerator addScore()
	{
		return new addScore_0024261(this).GetEnumerator();
	}

	private IEnumerator getScore(int modeToGet)
	{
		return new getScore_0024250(modeToGet, this).GetEnumerator();
	}

	private void parseAddLeaderboardData(string data)
	{
		parseLeaderboardData(data);
	}

	private void parseLeaderboardData(string data)
	{
		EvaluationContext_0024455 evaluationContext_0024 = new EvaluationContext_0024455(this);
		evaluationContext_0024.data = data;
		evaluationContext_0024.data = evaluationContext_0024.data.Replace("}{", "}_0024{");
		addRankAry = evaluationContext_0024.data.Split("_0024"[0]);
		if (addRankAry.length == 2)
		{
			addedRank = (Hash)RuntimeServices.Coerce(Evaluator.Eval(evaluationContext_0024, (string)RuntimeServices.Coerce(addRankAry[1], typeof(string))), typeof(Hash));
			evaluationContext_0024.data = (string)RuntimeServices.Coerce(addRankAry[0], typeof(string));
		}
		evaluationContext_0024.tempStr = evaluationContext_0024.data.Replace("[", string.Empty);
		checked
		{
			evaluationContext_0024.tempStr = evaluationContext_0024.tempStr.Substring(1, evaluationContext_0024.tempStr.IndexOf("}]") - 1);
			UnityEngine.Debug.Log("WITHOUT BRACKETS: " + evaluationContext_0024.tempStr);
			evaluationContext_0024.tempStr = evaluationContext_0024.tempStr.Replace("},{", "~");
			evaluationContext_0024.ary = evaluationContext_0024.tempStr.Split("~"[0]);
			evaluationContext_0024.i = 0;
			evaluationContext_0024.i = 0;
			while (evaluationContext_0024.i < evaluationContext_0024.ary.length)
			{
				UnityEngine.Debug.Log("Array: " + evaluationContext_0024.ary[evaluationContext_0024.i]);
				evaluationContext_0024.row = (Hash)RuntimeServices.Coerce(Evaluator.Eval(evaluationContext_0024, "{" + evaluationContext_0024.ary[evaluationContext_0024.i] + "}"), typeof(Hash));
				rows.Push(evaluationContext_0024.row);
				evaluationContext_0024.___iterator262 = UnityRuntimeServices.GetEnumerator(evaluationContext_0024.row.Keys);
				while (evaluationContext_0024.___iterator262.MoveNext())
				{
					object current = evaluationContext_0024.___iterator262.Current;
					UnityEngine.Debug.Log("key:" + current + ", value: " + evaluationContext_0024.row[current]);
					UnityRuntimeServices.Update(evaluationContext_0024.___iterator262, current);
				}
				evaluationContext_0024.i++;
			}
			evaluationContext_0024.index = evaluationContext_0024.data.IndexOf("]{");
			evaluationContext_0024.tempStr = evaluationContext_0024.data.Substring(evaluationContext_0024.index + 1);
			evaluationContext_0024.tempStr = evaluationContext_0024.tempStr.Replace(",", "};{");
			evaluationContext_0024.ary = evaluationContext_0024.tempStr.Split(";"[0]);
			UnityEngine.Debug.Log("RANK AFTER ADD: " + evaluationContext_0024.tempStr);
			evaluationContext_0024.i = 0;
			while (evaluationContext_0024.i < evaluationContext_0024.ary.length)
			{
				UnityEngine.Debug.Log("\t\trank: " + evaluationContext_0024.ary[evaluationContext_0024.i]);
				evaluationContext_0024.rank = (Hash)RuntimeServices.Coerce(Evaluator.Eval(evaluationContext_0024, (string)RuntimeServices.Coerce(evaluationContext_0024.ary[evaluationContext_0024.i], typeof(string))), typeof(Hash));
				rankings.Push(evaluationContext_0024.rank);
				evaluationContext_0024.i++;
			}
			requestedScore = false;
		}
	}

	private void finalizeHide()
	{
		alpha = 0f;
		MainMenu.getInstance().handleHideComplete();
		rows = new UnityScript.Lang.Array();
		rankings = new UnityScript.Lang.Array();
	}

	private void finalizeShow()
	{
		alpha = 1f;
		MainMenu.getInstance().handleShowComplete();
		string a = currentView;
		if (a == VIEW_ENTER_NAME)
		{
			scoreSubmitted = false;
		}
		else if (a == VIEW_LEADERBOARD_MISSION)
		{
			StartCoroutine_Auto(getScore(MODE_MISSION));
		}
	}

	public IEnumerator hide()
	{
		return new hide_0024241(this).GetEnumerator();
	}

	public IEnumerator show()
	{
		return new show_0024235(this).GetEnumerator();
	}

	public void Main()
	{
	}

	public override EvaluationDomain GetEvaluationDomain()
	{
		if (_domain457 == null)
		{
			_domain457 = new EvaluationDomain();
		}
		return _domain457;
	}

	public override string[] GetImports()
	{
		return new string[3]
		{
			"System.Xml",
			"UnityEngine",
			"System.Collections"
		};
	}
}
