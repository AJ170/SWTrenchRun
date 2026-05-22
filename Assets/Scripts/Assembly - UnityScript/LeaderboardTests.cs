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
public class LeaderboardTests : MonoBehaviour, IEvaluationDomainProvider
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class addScore_0024426 : GenericGenerator<WWW>
	{
		internal LeaderboardTests _0024self_1022;

		public addScore_0024426(LeaderboardTests self_)
		{
			_0024self_1022 = self_;
		}

		public override IEnumerator<WWW> GetEnumerator()
		{
			return new _0024(_0024self_1022);
		}
	}

	[Serializable]
	public class EvaluationContext_0024458 : EvaluationContext
	{
		public int i;

		public Hash addedRank;

		public string tempStr;

		public UnityScript.Lang.Array ary;

		public Hash row;

		public IEnumerator ___iterator427;

		public int index;

		public bool requestedScore;

		public string data;

		public EvaluationContext_0024458(IEvaluationDomainProvider container)
			: base(container)
		{
		}
	}

	public bool isLoading;

	public string baseAddScoreURL;

	public string baseGetScoreURL;

	private bool scoreSubmitted;

	public static float score = 100f;

	public static int level = 1;

	public static int modeID = 6;

	private UnityScript.Lang.Array rows;

	private Hash playerScore;

	private UnityScript.Lang.Array rankings;

	private UnityScript.Lang.Array addRankAry;

	protected EvaluationDomain _domain460;

	public LeaderboardTests()
	{
		isLoading = false;
		baseAddScoreURL = "http://76.74.155.49:8080/starwars/addscore.jspx";
		baseGetScoreURL = "http://76.74.155.49:8080/starwars/json.jspx";
		scoreSubmitted = false;
		rows = new UnityScript.Lang.Array();
		addRankAry = new UnityScript.Lang.Array();
	}

	public void Update()
	{
		if (Input.GetMouseButton(0))
		{
			StartCoroutine_Auto(addScore());
		}
	}

	private IEnumerator addScore()
	{
		return new addScore_0024426(this).GetEnumerator();
	}

	private void parseAddLeaderboardData(string data)
	{
		parseLeaderboardData(data);
	}

	private void parseLeaderboardData(string data)
	{
		EvaluationContext_0024458 evaluationContext_0024 = new EvaluationContext_0024458(this);
		evaluationContext_0024.data = data;
		evaluationContext_0024.i = 0;
		evaluationContext_0024.data = evaluationContext_0024.data.Replace("}{", "}_0024{");
		addRankAry = evaluationContext_0024.data.Split("_0024"[0]);
		if (addRankAry.length > 0)
		{
			evaluationContext_0024.addedRank = (Hash)RuntimeServices.Coerce(Evaluator.Eval(evaluationContext_0024, (string)RuntimeServices.Coerce(addRankAry[1], typeof(string))), typeof(Hash));
			UnityEngine.Debug.Log("Rank = " + Mathf.FloorToInt(RuntimeServices.UnboxSingle(evaluationContext_0024.addedRank["rank"])));
		}
		evaluationContext_0024.i = 0;
		checked
		{
			while (evaluationContext_0024.i < addRankAry.length)
			{
				UnityEngine.Debug.Log(RuntimeServices.InvokeBinaryOperator("op_Addition", "\t\tRANK AT END: ", addRankAry[evaluationContext_0024.i]));
				evaluationContext_0024.i++;
			}
		}
	}

	public void Main()
	{
	}

	public override EvaluationDomain GetEvaluationDomain()
	{
		if (_domain460 == null)
		{
			_domain460 = new EvaluationDomain();
		}
		return _domain460;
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
