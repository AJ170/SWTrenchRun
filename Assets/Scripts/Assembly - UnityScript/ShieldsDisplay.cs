using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class ShieldsDisplay : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class monitorShieldsAlpha_0024214 : GenericGenerator<WaitForSeconds>
	{
		internal ShieldsDisplay _0024self_1373;

		public monitorShieldsAlpha_0024214(ShieldsDisplay self_)
		{
			_0024self_1373 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1373);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class show_0024215 : GenericGenerator<WaitForSeconds>
	{
		internal ShieldsDisplay _0024self_1377;

		public show_0024215(ShieldsDisplay self_)
		{
			_0024self_1377 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1377);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class hide_0024216 : GenericGenerator<WaitForSeconds>
	{
		internal ShieldsDisplay _0024self_1375;

		public hide_0024216(ShieldsDisplay self_)
		{
			_0024self_1375 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1375);
		}
	}

	private static ShieldsDisplay instance;

	public bool doShow;

	private Texture2D shield_1;

	private Texture2D shield_2;

	private Texture2D shield_3;

	private Texture2D shield_4;

	private Texture2D shield_5;

	private Texture2D shipTexture;

	private Texture2D shieldTexture;

	private XwingManager xm;

	private float pingPongValue;

	private int shieldValue;

	private float alpha;

	public ShieldsDisplay()
	{
		doShow = false;
		pingPongValue = 0f;
		shieldValue = 5;
		alpha = 0f;
	}

	public static ShieldsDisplay getInstance()
	{
		if (!instance)
		{
			instance = (ShieldsDisplay)UnityEngine.Object.FindObjectOfType(typeof(ShieldsDisplay));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active ShieldsDisplay script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void init()
	{
		xm = XwingManager.getInstance();
		loadImages(ShipModes.shipMode);
		shieldTexture = shield_5;
		shieldValue = 5;
		StartCoroutine_Auto(monitorShieldsAlpha());
	}

	public void OnGUI()
	{
		if (doShow)
		{
			float a = alpha;
			Color color = GUI.color;
			color.a = a;
			Color color3 = GUI.color = color;
			GUI.DrawTexture(new Rect(0f, 0f, 128f, 128f), shieldTexture);
		}
	}

	public void loadImages(int shipMode)
	{
		shield_1 = null;
		shield_2 = null;
		shield_3 = null;
		shield_4 = null;
		shield_5 = null;
		if (shipMode == ShipModes.SHIP_DARTH_TIE)
		{
			shield_1 = (Texture2D)Resources.Load("bitmaps/shields/darth_shield_1");
			shield_2 = (Texture2D)Resources.Load("bitmaps/shields/darth_shield_2");
			shield_3 = (Texture2D)Resources.Load("bitmaps/shields/darth_shield_3");
			shield_4 = (Texture2D)Resources.Load("bitmaps/shields/darth_shield_4");
			shield_5 = (Texture2D)Resources.Load("bitmaps/shields/darth_shield_5");
		}
		else if (shipMode == ShipModes.SHIP_TIE_FIGHTER)
		{
			shield_1 = (Texture2D)Resources.Load("bitmaps/shields/tie_shield_1");
			shield_2 = (Texture2D)Resources.Load("bitmaps/shields/tie_shield_2");
			shield_3 = (Texture2D)Resources.Load("bitmaps/shields/tie_shield_3");
			shield_4 = (Texture2D)Resources.Load("bitmaps/shields/tie_shield_4");
			shield_5 = (Texture2D)Resources.Load("bitmaps/shields/tie_shield_5");
		}
		else if (shipMode == ShipModes.SHIP_FALCON)
		{
			shield_1 = (Texture2D)Resources.Load("bitmaps/shields/falcon_shield_1");
			shield_2 = (Texture2D)Resources.Load("bitmaps/shields/falcon_shield_2");
			shield_3 = (Texture2D)Resources.Load("bitmaps/shields/falcon_shield_3");
			shield_4 = (Texture2D)Resources.Load("bitmaps/shields/falcon_shield_4");
			shield_5 = (Texture2D)Resources.Load("bitmaps/shields/falcon_shield_5");
		}
		else if (shipMode == ShipModes.SHIP_XWING_FALCON)
		{
			if (GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
			{
				UnityEngine.Debug.Log(0);
				shield_1 = (Texture2D)Resources.Load("bitmaps/shields/falcon_shield_1");
				shield_2 = (Texture2D)Resources.Load("bitmaps/shields/falcon_shield_2");
				shield_3 = (Texture2D)Resources.Load("bitmaps/shields/falcon_shield_3");
				shield_4 = (Texture2D)Resources.Load("bitmaps/shields/falcon_shield_4");
				shield_5 = (Texture2D)Resources.Load("bitmaps/shields/falcon_shield_5");
			}
			else
			{
				UnityEngine.Debug.Log(1);
				shield_1 = (Texture2D)Resources.Load("bitmaps/shields/xwing_shield_1");
				shield_2 = (Texture2D)Resources.Load("bitmaps/shields/xwing_shield_2");
				shield_3 = (Texture2D)Resources.Load("bitmaps/shields/xwing_shield_3");
				shield_4 = (Texture2D)Resources.Load("bitmaps/shields/xwing_shield_4");
				shield_5 = (Texture2D)Resources.Load("bitmaps/shields/xwing_shield_5");
			}
		}
		else if (shipMode == ShipModes.SHIP_YWING)
		{
			shield_1 = (Texture2D)Resources.Load("bitmaps/shields/ywing_shield_1");
			shield_2 = (Texture2D)Resources.Load("bitmaps/shields/ywing_shield_2");
			shield_3 = (Texture2D)Resources.Load("bitmaps/shields/ywing_shield_3");
			shield_4 = (Texture2D)Resources.Load("bitmaps/shields/ywing_shield_4");
			shield_5 = (Texture2D)Resources.Load("bitmaps/shields/ywing_shield_5");
		}
		else if (shipMode == ShipModes.SHIP_XWING)
		{
			UnityEngine.Debug.Log(2);
			shield_1 = (Texture2D)Resources.Load("bitmaps/shields/xwing_shield_1");
			shield_2 = (Texture2D)Resources.Load("bitmaps/shields/xwing_shield_2");
			shield_3 = (Texture2D)Resources.Load("bitmaps/shields/xwing_shield_3");
			shield_4 = (Texture2D)Resources.Load("bitmaps/shields/xwing_shield_4");
			shield_5 = (Texture2D)Resources.Load("bitmaps/shields/xwing_shield_5");
		}
		updateDisplay();
	}

	private IEnumerator monitorShieldsAlpha()
	{
		return new monitorShieldsAlpha_0024214(this).GetEnumerator();
	}

	public void updateDisplay()
	{
		if ((bool)xm)
		{
			switch (xm.shieldHits)
			{
			case 5:
				shieldValue = 5;
				shieldTexture = shield_5;
				break;
			case 4:
				shieldValue = 4;
				shieldTexture = shield_4;
				break;
			case 3:
				shieldValue = 3;
				shieldTexture = shield_3;
				break;
			case 2:
				shieldValue = 2;
				shieldTexture = shield_2;
				break;
			case 1:
				shieldValue = 1;
				shieldTexture = shield_1;
				break;
			}
		}
	}

	public void showShieldsDisplay(bool value)
	{
		if ((!(GameEngine.GAME_STATE != GameEngine.GAME_STATE_STARTING_GAME) || !(GameEngine.GAME_STATE != GameEngine.GAME_STATE_IS_PLAYING) || !(GameEngine.GAME_STATE != GameEngine.GAME_STATE_SWITCHING_SCENES) || !(GameEngine.GAME_STATE != GameEngine.GAME_STATE_GAME_OVER)) && (!(GameEngine.GAME_STATE == GameEngine.GAME_STATE_GAME_OVER) || !value))
		{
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

	private void finalize()
	{
	}

	public IEnumerator hide()
	{
		return new hide_0024216(this).GetEnumerator();
	}

	public IEnumerator show()
	{
		return new show_0024215(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
