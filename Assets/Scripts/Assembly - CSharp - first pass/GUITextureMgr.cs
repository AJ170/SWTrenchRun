using System.Collections;
using UnityEngine;

public class GUITextureMgr : MonoBehaviour
{
	private ArrayList pTextureBuffer = new ArrayList();

	public void ResetGUI()
	{
		foreach (GUITextureObj item in pTextureBuffer)
		{
			item.Reset();
		}
	}

	public GUITextureObj GetGUITexture(int LayerNum)
	{
		int num = 0;
		for (num = 0; num < pTextureBuffer.Count; num++)
		{
			GUITextureObj gUITextureObj = (GUITextureObj)pTextureBuffer[num];
			if (!gUITextureObj.GUIActive)
			{
				gUITextureObj.GUIActive = true;
				gUITextureObj.GameObj.layer = LayerNum;
				return gUITextureObj;
			}
		}
		return null;
	}

	private void Awake()
	{
		foreach (Transform item in base.transform)
		{
			GUITextureObj value = (GUITextureObj)item.gameObject.GetComponent(typeof(GUITextureObj));
			pTextureBuffer.Add(value);
		}
	}
}
