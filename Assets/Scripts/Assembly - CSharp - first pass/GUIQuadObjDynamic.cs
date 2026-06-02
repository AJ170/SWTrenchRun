using System.Collections;
using UnityEngine;

public class GUIQuadObjDynamic : MonoBehaviour
{
	public enum ColliderType
	{
		Square,
		Circle,
		None
	}

	public enum Mode
	{
		OneShot,
		Loop
	}

	private class AnimationObj
	{
		public string Cmd = "";

		public float Duration;

		public Hashtable Properties = new Hashtable();
	}

	public GUIQuadMgr pGUIQuadMgr;

	public Color mColor = Color.white;

	public int mWidth;

	public int mHeight;

	public Vector2 mLocation;

	public float mRotation;

	public Vector2 mScale = Vector2.zero;

	public Vector2 mUV;

	public float mDepth = 1f;

	public ColliderType mCollider = ColliderType.None;

	public Vector2 mColliderSize;

	public bool mVisible = true;

	public bool mFlipped;

	private GUISprite mpGUISprite;

	private ArrayList mAnimate = new ArrayList();

	private bool mAnimating;

	private Mode mAnimateMode;

	private float mFlipRotation;

	private Transform thisTransform;

	private Transform gameObjectTransform;

	public GUIQuadMgr QuadManager
	{
		get { return pGUIQuadMgr; }
	}

	public GUISprite QuadSprite
	{
		get { return mpGUISprite; }
	}

	public Color Tint
	{
		get
		{
			return mColor;
		}
		set
		{
			mColor = value;
			mpGUISprite.color = value;
		}
	}

	public int Width
	{
		get
		{
			return mWidth;
		}
		set
		{
			mWidth = value;
			mpGUISprite.Resize(mWidth, mHeight);
		}
	}

	public int Height
	{
		get
		{
			return mHeight;
		}
		set
		{
			mHeight = value;
			mpGUISprite.Resize(mWidth, mHeight);
		}
	}

	public Vector2 Location
	{
		get
		{
			return mLocation;
		}
		set
		{
			if (mVisible)
			{
				mLocation = value;
				NormalizeToScreen();
				mpGUISprite.Transform();
			}
		}
	}

	public float Rotation
	{
		get
		{
			return mRotation;
		}
		set
		{
			if (mVisible)
			{
				mRotation = value;
				Vector3 vector2 = thisTransform.eulerAngles = new Vector3(0f, mFlipRotation, mRotation);
				mpGUISprite.Transform();
			}
		}
	}

	public Vector2 Scale
	{
		get
		{
			return mScale;
		}
		set
		{
			if (mVisible)
			{
				mScale = value;
				Vector3 vector2 = thisTransform.localScale = new Vector3(mScale.x, mScale.y, 1f);
				mpGUISprite.Transform();
			}
		}
	}

	public Vector2 UV
	{
		get
		{
			return mUV;
		}
		set
		{
			if (mVisible)
			{
				mUV = value;
				mpGUISprite.lowerLeftUV = value;
			}
		}
	}

	public float Depth
	{
		get
		{
			return mDepth;
		}
		set
		{
			mDepth = value;
			mpGUISprite.depth = value;
			Vector3 position = thisTransform.position;
			position.z = value;
			thisTransform.position = position;
		}
	}

	public bool Visible
	{
		get
		{
			return mVisible;
		}
		set
		{
			mVisible = value;
			if (mVisible)
			{
				mpGUISprite.hidden = false;
				UpdateCollider();
				return;
			}
			mpGUISprite.hidden = true;
			switch (mCollider)
			{
			case ColliderType.Square:
			{
				BoxCollider boxCollider = (BoxCollider)base.gameObject.GetComponent(typeof(BoxCollider));
				Vector3 vector2 = boxCollider.size = new Vector3(0f, 0f, 0f);
				break;
			}
			case ColliderType.Circle:
			{
				SphereCollider sphereCollider = (SphereCollider)base.gameObject.GetComponent(typeof(SphereCollider));
				sphereCollider.radius = 0f;
				break;
			}
			}
		}
	}

	public bool Flip
	{
		get
		{
			return mFlipped;
		}
		set
		{
			mFlipped = value;
			if (mFlipped)
			{
				mFlipRotation = 180f;
			}
			else
			{
				mFlipRotation = 0f;
			}
			Vector3 vector2 = thisTransform.eulerAngles = new Vector3(0f, mFlipRotation, mRotation);
			mpGUISprite.Transform();
		}
	}

	public void AnimateTo(float Duration, params object[] args)
	{
		int num = 0;
		AnimationObj animationObj = new AnimationObj();
		animationObj.Cmd = "To";
		animationObj.Duration = Duration;
		for (num = 0; num < args.Length; num += 2)
		{
			if (num + 2 <= args.Length)
			{
				object key = args[num];
				object value = args[num + 1];
				animationObj.Properties.Add(key, value);
			}
		}
		mAnimate.Add(animationObj);
	}

	public void AnimateFrom(float Duration, params object[] args)
	{
		int num = 0;
		AnimationObj animationObj = new AnimationObj();
		animationObj.Cmd = "From";
		animationObj.Duration = Duration;
		for (num = 0; num < args.Length; num += 2)
		{
			if (num + 2 <= args.Length)
			{
				object key = args[num];
				object value = args[num + 1];
				animationObj.Properties.Add(key, value);
			}
		}
		mAnimate.Add(animationObj);
	}

	public void AnimateBy(float Duration, params object[] args)
	{
		int num = 0;
		AnimationObj animationObj = new AnimationObj();
		animationObj.Cmd = "By";
		animationObj.Duration = Duration;
		for (num = 0; num < args.Length; num += 2)
		{
			if (num + 2 <= args.Length)
			{
				object key = args[num];
				object value = args[num + 1];
				animationObj.Properties.Add(key, value);
			}
		}
		mAnimate.Add(animationObj);
	}

	public bool StartAnimation(Mode ModeType)
	{
		if (!mAnimating)
		{
			mAnimating = true;
			mAnimateMode = ModeType;
			return true;
		}
		return false;
	}

	public void StopAnimation()
	{
		mAnimating = false;
	}

	public void ClearAnimation()
	{
		mAnimate.Clear();
	}

	public void UpdateTransform()
	{
		mpGUISprite.Transform();
	}

	private void NormalizeToScreen()
	{
		Vector3 position = new Vector3(mLocation.x, mLocation.y, mDepth);
		position.x -= pGUIQuadMgr.screenOffset.x;
		position.y -= pGUIQuadMgr.screenOffset.y;
		gameObjectTransform.position = position;
	}

	private void UpdateCollider()
	{
		switch (mCollider)
		{
		case ColliderType.None:
			break;
		case ColliderType.Square:
		{
			BoxCollider boxCollider = (BoxCollider)base.gameObject.GetComponent(typeof(BoxCollider));
			Vector3 vector2 = boxCollider.size = new Vector3(mColliderSize.x, mColliderSize.y, 0f);
			break;
		}
		case ColliderType.Circle:
		{
			SphereCollider sphereCollider = (SphereCollider)base.gameObject.GetComponent(typeof(SphereCollider));
			if (mColliderSize.x > mColliderSize.y)
			{
				sphereCollider.radius = mColliderSize.x / 2f;
			}
			else
			{
				sphereCollider.radius = mColliderSize.y / 2f;
			}
			break;
		}
		}
	}

	public void init()
	{
		thisTransform = base.transform;
		gameObjectTransform = base.gameObject.transform;
	}

	public void CreateObject()
	{
		init();
		NormalizeToScreen();
		Vector3 vector2 = thisTransform.eulerAngles = new Vector3(0f, 0f, mRotation);
		Vector3 vector4 = thisTransform.localScale = new Vector3(mScale.x, mScale.y, 1f);
		mpGUISprite = pGUIQuadMgr.AddSprite(base.gameObject, mWidth, mHeight, mDepth, mUV);
		Tint = mColor;
		if (mColliderSize.x == 0f)
		{
			mColliderSize.x = mWidth;
		}
		if (mColliderSize.y == 0f)
		{
			mColliderSize.y = mHeight;
		}
		switch (mCollider)
		{
		case ColliderType.Square:
			base.gameObject.AddComponent(typeof(BoxCollider));
			break;
		case ColliderType.Circle:
			base.gameObject.AddComponent(typeof(SphereCollider));
			break;
		}
		Visible = mVisible;
		Flip = mFlipped;
	}
}
