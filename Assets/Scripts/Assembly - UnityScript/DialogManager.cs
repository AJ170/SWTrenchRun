using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class DialogManager : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class showDialog_0024221 : GenericGenerator<object>
	{
		internal int _0024dialogToShow1308;

		internal bool _0024isModal1309;

		public showDialog_0024221(int dialogToShow, bool isModal)
		{
			_0024dialogToShow1308 = dialogToShow;
			_0024isModal1309 = isModal;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024dialogToShow1308, _0024isModal1309);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class closeDialog_0024222 : GenericGenerator<object>
	{
		internal GameObject _0024dialog1311;

		public closeDialog_0024222(GameObject dialog)
		{
			_0024dialog1311 = dialog;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024dialog1311);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class closeCurrentDialog_0024223 : GenericGenerator<object>
	{
		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024();
		}
	}

	private static DialogManager instance;

	public static int ALERT_IE8 = 0;

	public static int alertToShow;

	public static bool isShowingAlert = false;

	public static bool isShowingModalAlert = false;

	public static GameObject currentDialog;

	public static DialogManager getInstance()
	{
		if (!instance)
		{
			GameObject gameObject = new GameObject("DialogManager");
			instance = (DialogManager)gameObject.AddComponent(typeof(DialogManager));
		}
		return instance;
	}

	public void Awake()
	{
		instance = this;
	}

	public IEnumerator showDialog(int dialogToShow, bool isModal)
	{
		return new showDialog_0024221(dialogToShow, isModal).GetEnumerator();
	}

	public IEnumerator closeDialog(GameObject dialog)
	{
		return new closeDialog_0024222(dialog).GetEnumerator();
	}

	public IEnumerator closeCurrentDialog()
	{
		return new closeCurrentDialog_0024223().GetEnumerator();
	}

	public void Main()
	{
	}
}
