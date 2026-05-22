using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class GameOverDisplay : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class show_0024278 : GenericGenerator<WaitForSeconds>
	{
		internal GameOverDisplay _0024self_1115;

		public show_0024278(GameOverDisplay self_)
		{
			_0024self_1115 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1115);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class hide_0024279 : GenericGenerator<WaitForSeconds>
	{
		internal GameOverDisplay _0024self_1109;

		public hide_0024279(GameOverDisplay self_)
		{
			_0024self_1109 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1109);
		}
	}

	private static GameOverDisplay instance;

	public GUIQuadObjDynamic dashBoard;

	public bool doShowCockpit;

	private Texture2D timesUp_img;

	private float alpha;

	public GameOverDisplay()
	{
		doShowCockpit = false;
		alpha = 0f;
	}

	public static GameOverDisplay getInstance()
	{
		if (!instance)
		{
			instance = (GameOverDisplay)UnityEngine.Object.FindObjectOfType(typeof(GameOverDisplay));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active GameOverDisplay script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void init()
	{
		dashBoard = UIManager.getInstance().addGUIObject();
		((Component)dashBoard).gameObject.name = "GamOverDisplay";
		dashBoard.mWidth = 138;
		dashBoard.mHeight = 138;
		dashBoard.mRotation = 0f;
		dashBoard.mScale = new Vector2(100.5f, 100.5f);
		dashBoard.mUV = new Vector2(886f, 924f);
		dashBoard.mLocation = new Vector2(240f, 160f);
		dashBoard.mVisible = false;
		dashBoard.CreateObject();
	}

	public void showGameOver(bool value)
	{
		doShowCockpit = value;
		if (doShowCockpit)
		{
			if ((bool)DogFightGameManager.getInstance() && DogFightGameManager.getInstance().isTimeUp)
			{
				timesUp_img = (Texture2D)Resources.Load("bitmaps/alerts/outOfTime");
			}
			StartCoroutine_Auto(show());
		}
		else if (!doShowCockpit)
		{
			StartCoroutine_Auto(hide());
		}
	}

	private void finalize()
	{
	}

	public IEnumerator hide()
	{
		return new hide_0024279(this).GetEnumerator();
	}

	public void OnGUI()
	{
		if (doShowCockpit && (bool)timesUp_img)
		{
			float a = alpha;
			Color color = GUI.color;
			color.a = a;
			Color color3 = GUI.color = color;
			GUI.BeginGroup(new Rect((float)Screen.width * 0.5f - 405f, (float)Screen.height * 0.5f - 270f, 810f, 540f));
			GUI.DrawTexture(new Rect(0f, 0f, 810f, 540f), timesUp_img);
			GUI.EndGroup();
		}
	}

	public IEnumerator show()
	{
		return new show_0024278(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
