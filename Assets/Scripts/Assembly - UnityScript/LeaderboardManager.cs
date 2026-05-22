using Boo.Lang;
using Boo.Lang.Runtime;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityScript.Lang;
using UnityScript.Scripting;

[Serializable]
public class LeaderboardManager : MonoBehaviour, IEvaluationDomainProvider
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class hide_0024399 : GenericGenerator<WaitForSeconds>
	{
		internal LeaderboardManager _0024self_1263;

		public hide_0024399(LeaderboardManager self_)
		{
			_0024self_1263 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1263);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class show_0024400 : GenericGenerator<WaitForSeconds>
	{
		internal LeaderboardManager _0024self_1265;

		public show_0024400(LeaderboardManager self_)
		{
			_0024self_1265 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1265);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class addScore_0024401 : GenericGenerator<WWW>
	{
		internal LeaderboardManager _0024self_1270;

		public addScore_0024401(LeaderboardManager self_)
		{
			_0024self_1270 = self_;
		}

		public override IEnumerator<WWW> GetEnumerator()
		{
			return new _0024(_0024self_1270);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class getData_0024402 : GenericGenerator<WWW>
	{
		internal LeaderboardManager _0024self_1274;

		public getData_0024402(LeaderboardManager self_)
		{
			_0024self_1274 = self_;
		}

		public override IEnumerator<WWW> GetEnumerator()
		{
			return new _0024(_0024self_1274);
		}
	}

	[Serializable]
	public class EvaluationContext_0024461 : EvaluationContext
	{
		public int index;

		public string tempStr;

		public string data;

		public EvaluationContext_0024461(IEvaluationDomainProvider container)
			: base(container)
		{
		}
	}

	[Serializable]
	public class EvaluationContext_0024463 : EvaluationContext
	{
		public string tempStr;

		public UnityScript.Lang.Array ary;

		public int i;

		public Hash row;

		public IEnumerator ___iterator403;

		public string data;

		public EvaluationContext_0024463(IEvaluationDomainProvider container)
			: base(container)
		{
		}
	}

	private static LeaderboardManager instance;

	public static string VIEW_ENTER_NAME = "viewEnterName";

	public static string VIEW_ADD_SCORE_MISSION = "viewAddScoreMission";

	public static string VIEW_ADD_SCORE_ARCADE = "viewAddScoreArcade";

	public static string VIEW_LEADERBOARD_MISSION = "viewLeaderboardMission";

	public static string VIEW_LEADERBOARD_TRA = "viewLeaderboardTRA";

	public static string VIEW_LEADERBOARD_DFA = "viewLeaderboardDFA";

	public static int MODE_MISSION = 0;

	public static int MODE_TRA = 5;

	public static int MODE_DFA = 6;

	public static string currentView;

	public static float score;

	public static int level;

	public static int modeID;

	public bool showing;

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

	private float alpha;

	private int sw;

	private int sh;

	private bool isMouseDown;

	private float mx;

	private float my;

	private UnityScript.Lang.Array rows;

	private Hash playerScore;

	protected EvaluationDomain _domain465;

	public LeaderboardManager()
	{
		showing = false;
		alpha = 0f;
		sw = 810;
		sh = 540;
		isMouseDown = false;
		rows = new UnityScript.Lang.Array();
	}

	public static LeaderboardManager getInstance()
	{
		if (!instance)
		{
			instance = (LeaderboardManager)UnityEngine.Object.FindObjectOfType(typeof(LeaderboardManager));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active LeaderboardManager script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void Start()
	{
	}

	public void OnGUI()
	{
		GUI.depth = 2;
		float a = alpha;
		Color color = GUI.color;
		color.a = a;
		Color color3 = GUI.color = color;
		if (alpha != 0f)
		{
			if (Input.GetMouseButtonDown(0))
			{
				isMouseDown = true;
			}
			else if (Input.GetMouseButtonUp(0))
			{
				isMouseDown = false;
			}
			Vector3 mousePosition = UnityEngine.Input.mousePosition;
			mx = mousePosition.x;
			float num = sh;
			Vector3 mousePosition2 = UnityEngine.Input.mousePosition;
			my = num - mousePosition2.y;
		}
	}

	private void finalizeHide()
	{
		alpha = 0f;
	}

	private void finalizeShow()
	{
		alpha = 1f;
	}

	public IEnumerator hide()
	{
		return new hide_0024399(this).GetEnumerator();
	}

	public IEnumerator show()
	{
		return new show_0024400(this).GetEnumerator();
	}

	private IEnumerator addScore()
	{
		return new addScore_0024401(this).GetEnumerator();
	}

	private IEnumerator getData()
	{
		return new getData_0024402(this).GetEnumerator();
	}

	private void parseAddLeaderboardData(string data)
	{
		EvaluationContext_0024461 evaluationContext_0024 = new EvaluationContext_0024461(this);
		evaluationContext_0024.data = data;
		parseLeaderboardData(evaluationContext_0024.data);
		evaluationContext_0024.index = evaluationContext_0024.data.IndexOf("]{}");
		evaluationContext_0024.tempStr = evaluationContext_0024.data.Substring(checked(evaluationContext_0024.index + 3));
		UnityEngine.Debug.Log("RANK AFTER ADD: " + evaluationContext_0024.tempStr);
		playerScore = (Hash)RuntimeServices.Coerce(Evaluator.Eval(evaluationContext_0024, "{" + evaluationContext_0024.tempStr + "}"), typeof(Hash));
	}

	private void parseLeaderboardData(string data)
	{
		EvaluationContext_0024463 evaluationContext_0024 = new EvaluationContext_0024463(this);
		evaluationContext_0024.data = data;
		evaluationContext_0024.tempStr = evaluationContext_0024.data.Replace("[", string.Empty);
		checked
		{
			evaluationContext_0024.tempStr = evaluationContext_0024.tempStr.Substring(1, evaluationContext_0024.tempStr.IndexOf("}]") - 1);
			UnityEngine.Debug.Log("WITHOUT BRACKETS: " + evaluationContext_0024.tempStr);
			evaluationContext_0024.tempStr = evaluationContext_0024.tempStr.Replace("},{", "~");
			evaluationContext_0024.ary = evaluationContext_0024.tempStr.Split("~"[0]);
			evaluationContext_0024.i = 0;
			while (evaluationContext_0024.i < evaluationContext_0024.ary.length)
			{
				UnityEngine.Debug.Log("Array: " + evaluationContext_0024.ary[evaluationContext_0024.i]);
				evaluationContext_0024.row = (Hash)RuntimeServices.Coerce(Evaluator.Eval(evaluationContext_0024, "{" + evaluationContext_0024.ary[evaluationContext_0024.i] + "}"), typeof(Hash));
				rows.Push(evaluationContext_0024.row);
				evaluationContext_0024.___iterator403 = UnityRuntimeServices.GetEnumerator(evaluationContext_0024.row.Keys);
				while (evaluationContext_0024.___iterator403.MoveNext())
				{
					object current = evaluationContext_0024.___iterator403.Current;
					UnityEngine.Debug.Log("key:" + current + ", value: " + evaluationContext_0024.row[current]);
					UnityRuntimeServices.Update(evaluationContext_0024.___iterator403, current);
				}
				evaluationContext_0024.i++;
			}
		}
	}

	public void Main()
	{
	}

	public override EvaluationDomain GetEvaluationDomain()
	{
		if (_domain465 == null)
		{
			_domain465 = new EvaluationDomain();
		}
		return _domain465;
	}

	public override string[] GetImports()
	{
		return new string[2]
		{
			"UnityEngine",
			"System.Collections"
		};
	}
}
