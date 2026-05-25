using UnityEngine;

public class GUITextureObj : MonoBehaviour
{
	public enum Animate
	{
		OneShot,
		Loop
	}

	private GameObject pObj;

	private GUITexture pTexture;

	private bool pActive;

	public GameObject GameObj
	{
		get { return pObj; }
	}

	public GUITexture TextureObj
	{
		get { return pTexture; }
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

	public Texture Image
	{
		get
		{
			return pTexture.texture;
		}
		set
		{
			pTexture.texture = value;
		}
	}

	public Rect Location
	{
		get
		{
			return pTexture.pixelInset;
		}
		set
		{
			pTexture.pixelInset = value;
		}
	}

	public float LocX
	{
		get
		{
			return pTexture.pixelInset.x;
		}
		set
		{
			Rect pixelInset = pTexture.pixelInset;
			pixelInset.x = value;
			pTexture.pixelInset = pixelInset;
		}
	}

	public float LocY
	{
		get
		{
			return pTexture.pixelInset.y;
		}
		set
		{
			Rect pixelInset = pTexture.pixelInset;
			pixelInset.y = value;
			pTexture.pixelInset = pixelInset;
		}
	}

	public float LocW
	{
		get
		{
			return pTexture.pixelInset.width;
		}
		set
		{
			Rect pixelInset = pTexture.pixelInset;
			pixelInset.width = value;
			pTexture.pixelInset = pixelInset;
		}
	}

	public float LocH
	{
		get
		{
			return pTexture.pixelInset.height;
		}
		set
		{
			Rect pixelInset = pTexture.pixelInset;
			pixelInset.height = value;
			pTexture.pixelInset = pixelInset;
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

	public void Reset()
	{
		pActive = false;
		base.gameObject.SetActive(false);
	}

	public bool CheckHit(Vector3 Coords)
	{
		if (pTexture.HitTest(Coords))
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
		pTexture = (GUITexture)base.gameObject.GetComponent(typeof(GUITexture));
		pActive = false;
		base.gameObject.SetActive(false);
	}
}
