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
public class JSonTest : MonoBehaviour, IEvaluationDomainProvider
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class getData_0024447 : GenericGenerator<WWW>
	{
		internal JSonTest _0024self_1322;

		public getData_0024447(JSonTest self_)
		{
			_0024self_1322 = self_;
		}

		public override IEnumerator<WWW> GetEnumerator()
		{
			return new _0024(_0024self_1322);
		}
	}

	[Serializable]
	public class EvaluationContext_0024466 : EvaluationContext
	{
		public string tempStr;

		public UnityScript.Lang.Array ary;

		public int i;

		public Hash row;

		public IEnumerator ___iterator448;

		public string data;

		public EvaluationContext_0024466(IEvaluationDomainProvider container)
			: base(container)
		{
		}
	}

	private UnityScript.Lang.Array rows;

	protected EvaluationDomain _domain468;

	public JSonTest()
	{
		rows = new UnityScript.Lang.Array();
	}

	public void OnGUI()
	{
		if (GUI.Button(new Rect(5f, 5f, 100f, 25f), "get data"))
		{
			StartCoroutine_Auto(getData());
		}
	}

	private IEnumerator getData()
	{
		return new getData_0024447(this).GetEnumerator();
	}

	private void parseJSonData(string data)
	{
		EvaluationContext_0024466 evaluationContext_0024 = new EvaluationContext_0024466(this);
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
				evaluationContext_0024.___iterator448 = UnityRuntimeServices.GetEnumerator(evaluationContext_0024.row.Keys);
				while (evaluationContext_0024.___iterator448.MoveNext())
				{
					object current = evaluationContext_0024.___iterator448.Current;
					UnityEngine.Debug.Log("key:" + current + ", value: " + evaluationContext_0024.row[current]);
					UnityRuntimeServices.Update(evaluationContext_0024.___iterator448, current);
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
		if (_domain468 == null)
		{
			_domain468 = new EvaluationDomain();
		}
		return _domain468;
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
