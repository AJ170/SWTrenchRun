using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class IE8Alert : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class hide_0024445 : GenericGenerator<WaitForSeconds>
	{
		internal IE8Alert _0024self_1313;

		public hide_0024445(IE8Alert self_)
		{
			_0024self_1313 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1313);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class show_0024446 : GenericGenerator<WaitForSeconds>
	{
		internal IE8Alert _0024self_1315;

		public show_0024446(IE8Alert self_)
		{
			_0024self_1315 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1315);
		}
	}

	public static IE8Alert instance;

	public bool doShow;

	private Texture2D alert_img;

	private Texture2D blackBG_img;

	private bool imagesLoaded;

	public float alpha;

	private float counter;

	public IE8Alert()
	{
		doShow = false;
		imagesLoaded = false;
		alpha = 0f;
		counter = 0f;
	}

	public void Awake()
	{
		instance = this;
	}

	public void Start()
	{
		loadImages();
	}

	private void loadImages()
	{
		alert_img = (Resources.Load("bitmaps/alerts/IE8Alert") as Texture2D);
		blackBG_img = (Resources.Load("bitmaps/alerts/alertBG") as Texture2D);
		imagesLoaded = true;
	}

	public void OnGUI()
	{
		if (alpha == 0f || !imagesLoaded)
		{
			return;
		}
		if (Input.GetMouseButtonUp(0))
		{
			if (Time.timeScale == 0f)
			{
				finalizeHide();
			}
			else
			{
				StartCoroutine_Auto(hide());
			}
		}
		float a = alpha;
		Color color = GUI.color;
		color.a = a;
		Color color3 = GUI.color = color;
		GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), blackBG_img);
		GUI.BeginGroup(new Rect((float)Screen.width * 0.5f - 405f, (float)Screen.height * 0.5f - 270f, 810f, 540f));
		GUI.DrawTexture(new Rect(0f, 0f, 810f, 540f), alert_img);
		GUI.EndGroup();
	}

	public void showAlert(bool value)
	{
		doShow = value;
		if (doShow)
		{
			if (Time.timeScale == 0f)
			{
				alpha = 1f;
			}
			else
			{
				StartCoroutine_Auto(show());
			}
		}
		else if (Time.timeScale == 0f)
		{
			alpha = 0f;
		}
		else
		{
			StartCoroutine_Auto(hide());
		}
	}

	public void finalizeHide()
	{
		DialogManager.getInstance().StartCoroutine_Auto(DialogManager.getInstance().closeDialog(gameObject));
	}

	public IEnumerator hide()
	{
		return new hide_0024445(this).GetEnumerator();
	}

	public IEnumerator show()
	{
		return new show_0024446(this).GetEnumerator();
	}

	public void Main()
	{
	}
}
