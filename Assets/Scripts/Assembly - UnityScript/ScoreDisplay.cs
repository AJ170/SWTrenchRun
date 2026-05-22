using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class ScoreDisplay : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class show_0024367 : GenericGenerator<WaitForSeconds>
	{
		internal ScoreDisplay _0024self_1144;

		public show_0024367(ScoreDisplay self_)
		{
			_0024self_1144 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1144);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class hide_0024368 : GenericGenerator<WaitForSeconds>
	{
		internal ScoreDisplay _0024self_1138;

		public hide_0024368(ScoreDisplay self_)
		{
			_0024self_1138 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1138);
		}
	}

	private static ScoreDisplay instance;

	public GUIQuadObjDynamic dashBoard;

	public GUIQuadObjDynamic gameTime;

	public bool doShow;

	private float alpha;

	public ScoreDisplay()
	{
		doShow = false;
		alpha = 0f;
	}

	public static ScoreDisplay getInstance()
	{
		if (!instance)
		{
			instance = (ScoreDisplay)UnityEngine.Object.FindObjectOfType(typeof(ScoreDisplay));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active ScoreDisplay script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void init()
	{
		dashBoard = UIManager.getInstance().addGUIObject();
		((Component)dashBoard).gameObject.name = "ScoreDisplay";
		dashBoard.mRotation = 0f;
		if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			dashBoard.mWidth = 247;
			dashBoard.mHeight = 37;
			dashBoard.mUV = new Vector2(0f, 366f);
			dashBoard.mLocation = new Vector2(481f - 247f * 0.5f, 305f);
		}
		else
		{
			dashBoard.mWidth = 146;
			dashBoard.mHeight = 35;
			dashBoard.mUV = new Vector2(0f, 330f);
			dashBoard.mLocation = new Vector2(481f - 146f * 0.5f, 305f);
		}
		dashBoard.mScale = new Vector2(0.59f, 0.59f);
		dashBoard.mVisible = false;
		dashBoard.mDepth = 3f;
		dashBoard.CreateObject();
	}

	public void showScoreDisplay(bool value)
	{
	}

	private void finalize()
	{
	}

	public IEnumerator hide()
	{
		return new hide_0024368(this).GetEnumerator();
	}

	public IEnumerator show()
	{
		return new show_0024367(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
