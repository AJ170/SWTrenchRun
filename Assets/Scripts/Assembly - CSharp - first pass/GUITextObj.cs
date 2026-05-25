using UnityEngine;

public class GUITextObj : MonoBehaviour
{
	public enum Animate
	{
		OneShot,
		Loop
	}

	private GameObject pObj;

	private GUIText pText;

	private bool pActive;

	public GameObject GameObj
	{
		get { return pObj; }
	}

	public GUIText TextObj
	{
		get { return pText; }
	}

	public bool GUIActive
	{
		get
		{
			return pActive;
		}
		set
		{
			pActive = value;
		}
	}

	public string Text
	{
		get
		{
			return pText.text;
		}
		set
		{
			pText.text = value;
		}
	}

	public Vector2 Location
	{
		get
		{
			return pText.pixelOffset;
		}
		set
		{
			pText.pixelOffset = value;
		}
	}

	public float LocX
	{
		get
		{
			Vector2 pixelOffset = pText.pixelOffset;
			return pixelOffset.x;
		}
		set
		{
			Vector2 pixelOffset = pText.pixelOffset;
			pixelOffset.x = value;
			pText.pixelOffset = pixelOffset;
		}
	}

	public float LocY
	{
		get
		{
			Vector2 pixelOffset = pText.pixelOffset;
			return pixelOffset.y;
		}
		set
		{
			Vector2 pixelOffset = pText.pixelOffset;
			pixelOffset.y = value;
			pText.pixelOffset = pixelOffset;
		}
	}

	public float GUIDepth
	{
		get
		{
			Vector3 position = pObj.transform.position;
			return position.z;
		}
		set
		{
			Vector3 vector2 = pObj.transform.position = new Vector3(0f, 0f, value);
		}
	}

	public Material TextMaterial
	{
		get
		{
			return pText.material;
		}
		set
		{
			pText.material = value;
		}
	}

	public bool Enabled
	{
		get
		{
			return pObj.active;
		}
		set
		{
			pObj.active = value;
		}
	}

	public void SetFormat(Font pFont, TextAlignment pAlign, TextAnchor pAnchor, float pSpacing, float pTabSize)
	{
		pText.font = pFont;
		pText.alignment = pAlign;
		pText.anchor = pAnchor;
		pText.lineSpacing = pSpacing;
		pText.tabSize = pTabSize;
	}

	public void Reset()
	{
		pActive = false;
		base.gameObject.SetActive(false);
	}

	public bool CheckHit(Vector3 Coords)
	{
		if (pText.HitTest(Coords))
		{
			return true;
		}
		return false;
	}

	public void AnimateTo(UnityEngine.Object obj, float Duration, params object[] args)
	{
	}

	public void AnimateFrom(UnityEngine.Object obj, float Duration, params object[] args)
	{
	}

	public void AnimateBy(UnityEngine.Object obj, float Duration, params object[] args)
	{
	}

	public void StartAnimation(Animate AnimateMode)
	{
		switch (AnimateMode)
		{
		}
	}

	public void StopAnimation()
	{
	}

	public void ClearAnimation()
	{
	}

	private void Awake()
	{
		pObj = base.gameObject;
		pText = (GUIText)base.gameObject.GetComponent(typeof(GUIText));
		pActive = false;
		base.gameObject.SetActive(false);
	}
}
