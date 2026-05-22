using System.Collections;
using UnityEngine;

public class GUITextMgr : MonoBehaviour
{
	private ArrayList pTextBuffer = new ArrayList();

	public void ResetGUI()
	{
		foreach (GUITextObj item in pTextBuffer)
		{
			item.Reset();
		}
	}

	public GUITextObj GetGUIText(int LayerNum)
	{
		int num = 0;
		for (num = 0; num < pTextBuffer.Count; num++)
		{
			GUITextObj gUITextObj = (GUITextObj)pTextBuffer[num];
			if (!gUITextObj.GUIActive)
			{
				gUITextObj.GUIActive = true;
				gUITextObj.GameObj.layer = LayerNum;
				return gUITextObj;
			}
		}
		return null;
	}

	private void Awake()
	{
		foreach (Transform item in base.transform)
		{
			GUITextObj value = (GUITextObj)item.gameObject.GetComponent(typeof(GUITextObj));
			pTextBuffer.Add(value);
		}
	}
}
