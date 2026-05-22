using System;
using UnityEngine;

[Serializable]
public class HorizontalSlider : MonoBehaviour
{
	private Texture2D ball;

	private Texture2D sliderBG;

	public bool isShowing;

	public int value;

	public GUISkin skin;

	public int guiDepth;

	private Rect ballRect;

	private Rect sliderAreaRect;

	private bool isFollowing;

	private Vector2 pos;

	public HorizontalSlider()
	{
		isShowing = false;
		guiDepth = 1;
		ballRect = new Rect(211f, 193f, 64f, 64f);
		sliderAreaRect = new Rect(132f, 220f, 220f, 10f);
		isFollowing = false;
	}

	public void Start()
	{
		hide();
	}

	public void hide()
	{
		isShowing = false;
		sliderBG = null;
		ball = null;
	}

	public void show()
	{
		sliderBG = (Texture2D)Resources.Load("bitmaps/Buttons/sliderBack");
		ball = (Texture2D)Resources.Load("bitmaps/Buttons/sliderBall");
		isShowing = true;
	}

	public void setInitialValue(int newValue)
	{
		ballRect.x = sliderAreaRect.x + (sliderAreaRect.xMax - sliderAreaRect.x) * ((float)newValue * 0.01f);
		ballRect.x -= 32f;
		pos = new Vector2(ballRect.x, ballRect.y);
		value = newValue;
	}

	public void drawGUI()
	{
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Invalid comparison between Unknown and I4
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Invalid comparison between Unknown and I4
		//IL_00f7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Invalid comparison between Unknown and I4
		if (!isShowing)
		{
			return;
		}
		GUI.skin = skin;
		GUI.depth = guiDepth;
		if (iPhoneInput.touchCount == 0)
		{
			isFollowing = false;
		}
		GUI.DrawTexture(sliderAreaRect, sliderBG);
		int i = 0;
		iPhoneTouch[] touches = iPhoneInput.touches;
		for (int length = touches.Length; i < length; i = checked(i + 1))
		{
			pos = touches[i].position;
			pos.y = 320f - pos.y;
			if (((int)touches[i].phase == 2 || (int)touches[i].phase == 1) && !isFollowing)
			{
				isFollowing = ballRect.Contains(pos);
				if (isFollowing)
				{
					break;
				}
			}
			else if ((int)touches[i].phase == 4)
			{
				isFollowing = false;
			}
		}
		if (isFollowing && iPhoneInput.touchCount > 0)
		{
			if (!(pos.x < sliderAreaRect.x) && !(pos.x > sliderAreaRect.xMax))
			{
				ballRect.x = pos.x - 32f;
				checked
				{
					value = (int)unchecked((pos.x - sliderAreaRect.x) / (sliderAreaRect.xMax - sliderAreaRect.x) * 100f);
				}
			}
			else if (pos.x < sliderAreaRect.x)
			{
				value = 0;
			}
			else if (pos.x > sliderAreaRect.xMax)
			{
				value = 100;
			}
		}
		GUI.Label(new Rect(360f, 215f, 40f, 26f), "100");
		GUI.Label(new Rect(109f, 215f, 40f, 26f), value.ToString());
		GUI.DrawTexture(ballRect, ball);
	}

	public void Main()
	{
	}
}
