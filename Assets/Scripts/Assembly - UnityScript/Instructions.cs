using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class Instructions : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class show_0024232 : GenericGenerator<WaitForSeconds>
	{
		internal Instructions _0024self_992;

		public show_0024232(Instructions self_)
		{
			_0024self_992 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_992);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class hide_0024238 : GenericGenerator<WaitForSeconds>
	{
		internal Instructions _0024self_990;

		public hide_0024238(Instructions self_)
		{
			_0024self_990 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_990);
		}
	}

	public static string CURRENT_SECTION;

	public static string SECTION_SCORING = "sectionScoring";

	public static string SECTION_CONTROLS = "sectionControls";

	public Texture2D scoringImage;

	public Texture2D controlsImage;

	public Texture2D controlsBtnSelected;

	public Texture2D controlsBtnNotSelected;

	public Texture2D scoringBtnSelected;

	public Texture2D scoringBtnNotSelected;

	public bool showing;

	private float alpha;

	private int sw;

	private int sh;

	private bool isMouseDown;

	private float mx;

	private float my;

	private Rect scoringRect;

	private Rect controlsRect;

	public Instructions()
	{
		showing = false;
		alpha = 0f;
		sw = 810;
		sh = 540;
		isMouseDown = false;
		scoringRect = new Rect(344f, 119f, 75f, 26f);
		controlsRect = new Rect(425f, 119f, 82f, 26f);
	}

	public void Start()
	{
		CURRENT_SECTION = SECTION_SCORING;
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
			mx = mousePosition.x - ((float)Screen.width * 0.5f - 405f);
			float num = sh;
			Vector3 mousePosition2 = UnityEngine.Input.mousePosition;
			my = num - (mousePosition2.y - ((float)Screen.height * 0.5f - 270f));
			if (scoringRect.Contains(new Vector2(mx, my)) && isMouseDown)
			{
				MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
				CURRENT_SECTION = SECTION_SCORING;
			}
			else if (controlsRect.Contains(new Vector2(mx, my)) && isMouseDown)
			{
				MainMenu.getInstance().StartCoroutine_Auto(MainMenu.getInstance().playUIButton());
				CURRENT_SECTION = SECTION_CONTROLS;
			}
			GUI.BeginGroup(new Rect((float)Screen.width * 0.5f - 405f, (float)Screen.height * 0.5f - 270f, 810f, 540f));
			string cURRENT_SECTION = CURRENT_SECTION;
			if (cURRENT_SECTION == SECTION_SCORING)
			{
				GUI.DrawTexture(new Rect(0f, 0f, sw, sh), scoringImage);
				GUI.DrawTexture(new Rect(0f, 0f, sw, sh), scoringBtnSelected);
				GUI.DrawTexture(new Rect(0f, 0f, sw, sh), controlsBtnNotSelected);
			}
			else if (cURRENT_SECTION == SECTION_CONTROLS)
			{
				GUI.DrawTexture(new Rect(0f, 0f, sw, sh), controlsImage);
				GUI.DrawTexture(new Rect(0f, 0f, sw, sh), scoringBtnNotSelected);
				GUI.DrawTexture(new Rect(0f, 0f, sw, sh), controlsBtnSelected);
			}
			GUI.EndGroup();
		}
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
		return new hide_0024238(this).GetEnumerator();
	}

	public IEnumerator show()
	{
		return new show_0024232(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
