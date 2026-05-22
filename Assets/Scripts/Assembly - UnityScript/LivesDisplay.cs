using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class LivesDisplay : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class hide_0024348 : GenericGenerator<WaitForSeconds>
	{
		internal LivesDisplay _0024self_1369;

		public hide_0024348(LivesDisplay self_)
		{
			_0024self_1369 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1369);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class finalize_0024349 : GenericGenerator<WaitForSeconds>
	{
		internal LivesDisplay _0024self_1367;

		public finalize_0024349(LivesDisplay self_)
		{
			_0024self_1367 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1367);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class show_0024350 : GenericGenerator<WaitForSeconds>
	{
		internal LivesDisplay _0024self_1371;

		public show_0024350(LivesDisplay self_)
		{
			_0024self_1371 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1371);
		}
	}

	private static LivesDisplay instance;

	public bool doShow;

	private XwingManager xm;

	private Texture2D life_1;

	private Texture2D life_2;

	private Texture2D life_3;

	private Texture2D life_4;

	private Texture2D life_5;

	private Texture2D lifeTexture;

	private float alpha;

	public LivesDisplay()
	{
		doShow = false;
		alpha = 0f;
	}

	public static LivesDisplay getInstance()
	{
		if (!instance)
		{
			instance = (LivesDisplay)UnityEngine.Object.FindObjectOfType(typeof(LivesDisplay));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active LivesDisplay script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void init()
	{
		UnityEngine.Debug.Log("============================= LIVES DISPLAY INIT CALLED");
		xm = XwingManager.getInstance();
		loadImages();
	}

	public void OnGUI()
	{
		if (alpha != 0f && (bool)lifeTexture)
		{
			float a = alpha;
			Color color = GUI.color;
			color.a = a;
			Color color3 = GUI.color = color;
			GUI.DrawTexture(new Rect(0f, 0f, 128f, 128f), lifeTexture);
		}
	}

	private void loadImages()
	{
		life_1 = (Texture2D)Resources.Load("bitmaps/lives/life_1");
		life_2 = (Texture2D)Resources.Load("bitmaps/lives/life_2");
		life_3 = (Texture2D)Resources.Load("bitmaps/lives/life_3");
		life_4 = (Texture2D)Resources.Load("bitmaps/lives/life_4");
		life_5 = (Texture2D)Resources.Load("bitmaps/lives/life_5");
	}

	public void updateDisplay()
	{
		switch (xm.xwingLives)
		{
		case 5:
			lifeTexture = life_5;
			break;
		case 4:
			lifeTexture = life_4;
			break;
		case 3:
			lifeTexture = life_3;
			break;
		case 2:
			lifeTexture = life_2;
			break;
		case 1:
			lifeTexture = life_1;
			break;
		}
	}

	public void showLivesDisplay(bool value)
	{
		UnityEngine.Debug.Log("GAME STATE IN LIVES DISPLAY? " + GameEngine.GAME_STATE);
		if ((!(GameEngine.GAME_STATE != GameEngine.GAME_STATE_STARTING_GAME) || !(GameEngine.GAME_STATE != GameEngine.GAME_STATE_IS_PLAYING) || !(GameEngine.GAME_STATE != GameEngine.GAME_STATE_SWITCHING_SCENES) || !(GameEngine.GAME_STATE != GameEngine.GAME_STATE_GAME_OVER)) && (!(GameEngine.GAME_STATE == GameEngine.GAME_STATE_GAME_OVER) || !value))
		{
			UnityEngine.Debug.Log("Lives display showLivesDisplay: " + value);
			doShow = value;
			if (doShow)
			{
				StartCoroutine_Auto(show());
			}
			else if (!doShow)
			{
				StartCoroutine_Auto(hide());
			}
		}
	}

	private IEnumerator finalize()
	{
		return new finalize_0024349(this).GetEnumerator();
	}

	public IEnumerator hide()
	{
		return new hide_0024348(this).GetEnumerator();
	}

	public IEnumerator show()
	{
		return new show_0024350(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
