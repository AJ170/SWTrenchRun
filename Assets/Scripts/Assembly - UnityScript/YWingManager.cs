using Boo.Lang.Runtime;
using System;
using System.Collections;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class YWingManager : MonoBehaviour
{
	private static YWingManager instance;

	public UnityScript.Lang.Array ywings;

	public UnityScript.Lang.Array ywingList;

	public Texture2D ywing_green_img;

	public Texture2D ywing_orange_img;

	public Texture2D ywing_red_img;

	public Texture2D bg;

	public bool yWingsEnabled;

	private Rect ywing_0_rect;

	private Rect ywing_1_rect;

	private Rect ywing_2_rect;

	public Rect bgRect;

	private Color orange;

	private int lastYWingGivenOut;

	private int index;

	public YWingManager()
	{
		ywings = new UnityScript.Lang.Array();
		ywingList = new UnityScript.Lang.Array();
		yWingsEnabled = false;
		ywing_0_rect = new Rect(8f, 10f, 14f, 26f);
		ywing_1_rect = new Rect(8f, 41f, 14f, 26f);
		ywing_2_rect = new Rect(8f, 72f, 14f, 26f);
		bgRect = new Rect(0f, 0f, 29f, 110f);
		orange = default(Color);
		lastYWingGivenOut = 0;
	}

	public static YWingManager getInstance()
	{
		if (!instance)
		{
			instance = (YWingManager)UnityEngine.Object.FindObjectOfType(typeof(YWingManager));
			if (!instance)
			{
				UnityEngine.Debug.LogWarning("There needs to be one active YWingManager script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void Start()
	{
		orange.a = 1f;
		orange.r = 1f;
		orange.g = 0f;
		orange.b = 0f;
	}

	public void init()
	{
		ywing_green_img = (Texture2D)Resources.Load("bitmaps/ywingShields/ywingGreen");
		ywing_orange_img = (Texture2D)Resources.Load("bitmaps/ywingShields/ywingOrange");
		ywing_red_img = (Texture2D)Resources.Load("bitmaps/ywingShields/ywingRed");
		bg = (Texture2D)Resources.Load("bitmaps/ywingShields/background");
	}

	public void OnGUI()
	{
		if (!bg || !yWingsEnabled || (GameLevels.currentLevel != GameLevels.HAN_SOLO && GameLevels.currentLevel != GameLevels.HAN_SOLO_ARCADE))
		{
			return;
		}
		GUI.BeginGroup(new Rect((float)Screen.width - (bgRect.width + 2f), (float)Screen.height * 0.5f - bgRect.height * 0.5f, bgRect.width, bgRect.height));
		GUI.DrawTexture(bgRect, bg);
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(ywings);
		while (enumerator.MoveNext())
		{
			YWing yWing = (YWing)RuntimeServices.Coerce(enumerator.Current, typeof(YWing));
			string name = yWing.gameObject.name;
			UnityRuntimeServices.Update(enumerator, yWing);
			if (name == "Left_Y-WingPrefab")
			{
				setColor(yWing, ywing_2_rect);
				UnityRuntimeServices.Update(enumerator, yWing);
			}
			else if (name == "Middle_Y-WingPrefab")
			{
				setColor(yWing, ywing_1_rect);
				UnityRuntimeServices.Update(enumerator, yWing);
			}
			else if (name == "Right_Y-WingPrefab")
			{
				setColor(yWing, ywing_0_rect);
				UnityRuntimeServices.Update(enumerator, yWing);
			}
		}
		GUI.EndGroup();
	}

	private void setColor(YWing ywing, Rect ywingRect)
	{
		switch (ywing.hitCount)
		{
		case 0:
			GUI.DrawTexture(ywingRect, ywing_green_img);
			break;
		case 1:
			GUI.DrawTexture(ywingRect, ywing_orange_img);
			break;
		case 2:
			GUI.DrawTexture(ywingRect, ywing_red_img);
			break;
		}
	}

	public void addYwing(YWing ywing)
	{
		ywingList.Add(ywing);
	}

	public void enableYWings()
	{
		yWingsEnabled = true;
		ywings = new UnityScript.Lang.Array();
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(ywingList);
		while (enumerator.MoveNext())
		{
			YWing yWing = (YWing)RuntimeServices.Coerce(enumerator.Current, typeof(YWing));
			ywings.Add(yWing);
			UnityRuntimeServices.Update(enumerator, yWing);
		}
		IEnumerator enumerator2 = UnityRuntimeServices.GetEnumerator(ywings);
		while (enumerator2.MoveNext())
		{
			YWing yWing2 = (YWing)RuntimeServices.Coerce(enumerator2.Current, typeof(YWing));
			yWing2.hitCount = 0;
			UnityRuntimeServices.Update(enumerator2, yWing2);
			yWing2.GetComponent<Renderer>().enabled = true;
			UnityRuntimeServices.Update(enumerator2, yWing2);
		}
	}

	public void disableYWings()
	{
		yWingsEnabled = false;
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(ywings);
		while (enumerator.MoveNext())
		{
			YWing yWing = (YWing)RuntimeServices.Coerce(enumerator.Current, typeof(YWing));
			yWing.GetComponent<Renderer>().enabled = false;
			UnityRuntimeServices.Update(enumerator, yWing);
		}
	}

	public YWing getNextYWing()
	{
		if (ywings.length == 0)
		{
			return null;
		}
		lastYWingGivenOut = checked((lastYWingGivenOut < ywings.length - 1) ? (lastYWingGivenOut + 1) : 0);
		return ywings[lastYWingGivenOut] as YWing;
	}

	public void removeYWing(YWing ywing)
	{
		index = 0;
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(ywings);
		checked
		{
			while (true)
			{
				if (enumerator.MoveNext())
				{
					YWing x = (YWing)RuntimeServices.Coerce(enumerator.Current, typeof(YWing));
					if (x == ywing)
					{
						break;
					}
					index++;
					continue;
				}
				return;
			}
			ywings.RemoveAt(index);
		}
	}

	public void Main()
	{
	}
}
