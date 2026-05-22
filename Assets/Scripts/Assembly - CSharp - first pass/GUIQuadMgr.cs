using System.Collections;
using UnityEngine;

public class GUIQuadMgr : MonoBehaviour
{
	public enum SPRITE_PLANE
	{
		XY,
		XZ,
		YZ
	}

	public enum WINDING_ORDER
	{
		CCW,
		CW
	}

	public Material material;

	public int allocBlockSize;

	public SPRITE_PLANE plane;

	public WINDING_ORDER winding;

	public bool autoUpdateBounds;

	protected bool vertsChanged;

	protected bool uvsChanged;

	protected bool colorsChanged;

	protected bool trisChanged;

	protected bool meshChanged;

	protected bool updateBounds;

	protected GUISprite[] sprites;

	protected ArrayList availableBlocks = new ArrayList();

	protected ArrayList activeBlocks = new ArrayList();

	protected float boundUpdateInterval;

	protected MeshFilter meshFilter;

	protected MeshRenderer meshRenderer;

	protected Mesh mesh;

	protected Vector3[] vertices;

	protected int[] triIndices;

	protected Vector2[] UVs;

	protected Color[] colors;

	[HideInInspector]
	public Vector2 screenOffset;

	[HideInInspector]
	public Vector2 screenResolution;

	public bool useTouches;

	public Vector2 PixelSpaceToUVSpace(Vector2 xy)
	{
		Texture texture = material.GetTexture("_MainTex");
		return new Vector2(xy.x / (float)texture.width, xy.y / (float)texture.height);
	}

	public Vector2 PixelSpaceToUVSpace(int x, int y)
	{
		Vector2 xy = new Vector2(x, y);
		return PixelSpaceToUVSpace(xy);
	}

	public Vector2 PixelCoordToUVCoord(Vector2 xy)
	{
		Vector2 result = PixelSpaceToUVSpace(xy);
		result.y = 1f - result.y;
		return result;
	}

	public Vector2 PixelCoordToUVCoord(int x, int y)
	{
		Vector2 xy = new Vector2(x, y);
		return PixelCoordToUVCoord(xy);
	}

	protected virtual void Awake()
	{
		base.gameObject.AddComponent(typeof(MeshFilter));
		base.gameObject.AddComponent(typeof(MeshRenderer));
		meshFilter = (MeshFilter)GetComponent(typeof(MeshFilter));
		meshRenderer = (MeshRenderer)GetComponent(typeof(MeshRenderer));
		meshRenderer.renderer.material = material;
		mesh = meshFilter.mesh;
		EnlargeArrays(allocBlockSize);
		base.transform.position = Vector3.zero;
		base.transform.rotation = Quaternion.identity;
		GUICameras gUICameras = (GUICameras)GameObject.Find("GUI Cameras").GetComponent(typeof(GUICameras));
		if (!gUICameras.VerticalOrientation)
		{
			screenResolution = new Vector2(480f, 320f);
		}
		else
		{
			screenResolution = new Vector2(320f, 480f);
		}
		screenOffset = screenResolution / 2f;
	}

	protected void InitArrays()
	{
		sprites = new GUISprite[1];
		vertices = new Vector3[4];
		UVs = new Vector2[4];
		colors = new Color[4];
		triIndices = new int[6];
	}

	protected int EnlargeArrays(int count)
	{
		int num;
		if (sprites == null)
		{
			InitArrays();
			num = 0;
			count--;
		}
		else
		{
			num = sprites.Length;
		}
		GUISprite[] array = sprites;
		sprites = new GUISprite[sprites.Length + count];
		array.CopyTo(sprites, 0);
		Vector3[] array2 = vertices;
		vertices = new Vector3[vertices.Length + count * 4];
		array2.CopyTo(vertices, 0);
		Vector2[] uVs = UVs;
		UVs = new Vector2[UVs.Length + count * 4];
		uVs.CopyTo(UVs, 0);
		Color[] array3 = colors;
		colors = new Color[colors.Length + count * 4];
		array3.CopyTo(colors, 0);
		int[] array4 = triIndices;
		triIndices = new int[triIndices.Length + count * 6];
		array4.CopyTo(triIndices, 0);
		for (int i = num; i < sprites.Length; i++)
		{
			sprites[i] = new GUISprite();
			sprites[i].index = i;
			sprites[i].manager = this;
			sprites[i].mv1 = i * 4 + 0;
			sprites[i].mv2 = i * 4 + 1;
			sprites[i].mv3 = i * 4 + 2;
			sprites[i].mv4 = i * 4 + 3;
			sprites[i].uv1 = i * 4 + 0;
			sprites[i].uv2 = i * 4 + 1;
			sprites[i].uv3 = i * 4 + 2;
			sprites[i].uv4 = i * 4 + 3;
			sprites[i].cv1 = i * 4 + 0;
			sprites[i].cv2 = i * 4 + 1;
			sprites[i].cv3 = i * 4 + 2;
			sprites[i].cv4 = i * 4 + 3;
			sprites[i].color = Color.white;
			availableBlocks.Add(sprites[i]);
		}
		meshChanged = true;
		return num;
	}

	protected void RebuildTris(int StartIdx, int EndIdx)
	{
		if (StartIdx < 0)
		{
			StartIdx = 0;
		}
		if (EndIdx > activeBlocks.Count - 1)
		{
			EndIdx = activeBlocks.Count - 1;
		}
		int num = 0;
		int num2 = 0;
		for (num = StartIdx; num <= EndIdx; num++)
		{
			GUISprite gUISprite = (GUISprite)activeBlocks[num];
			num2 = num * 6;
			gUISprite.tv1 = num2 + 0;
			gUISprite.tv2 = num2 + 1;
			gUISprite.tv3 = num2 + 2;
			gUISprite.tv4 = num2 + 3;
			gUISprite.tv5 = num2 + 4;
			gUISprite.tv6 = num2 + 5;
			if (winding == WINDING_ORDER.CCW)
			{
				triIndices[num2 + 0] = gUISprite.mv1;
				triIndices[num2 + 1] = gUISprite.mv2;
				triIndices[num2 + 2] = gUISprite.mv4;
				triIndices[num2 + 3] = gUISprite.mv4;
				triIndices[num2 + 4] = gUISprite.mv2;
				triIndices[num2 + 5] = gUISprite.mv3;
			}
			else
			{
				triIndices[num2 + 0] = gUISprite.mv1;
				triIndices[num2 + 1] = gUISprite.mv4;
				triIndices[num2 + 2] = gUISprite.mv2;
				triIndices[num2 + 3] = gUISprite.mv4;
				triIndices[num2 + 4] = gUISprite.mv3;
				triIndices[num2 + 5] = gUISprite.mv2;
			}
		}
	}

	protected void AddToActiveList(GUISprite sprite)
	{
		int num = activeBlocks.Count * 6;
		sprite.tv1 = num + 0;
		sprite.tv2 = num + 1;
		sprite.tv3 = num + 2;
		sprite.tv4 = num + 3;
		sprite.tv5 = num + 4;
		sprite.tv6 = num + 5;
		if (winding == WINDING_ORDER.CCW)
		{
			triIndices[num + 0] = sprite.mv1;
			triIndices[num + 1] = sprite.mv2;
			triIndices[num + 2] = sprite.mv4;
			triIndices[num + 3] = sprite.mv4;
			triIndices[num + 4] = sprite.mv2;
			triIndices[num + 5] = sprite.mv3;
		}
		else
		{
			triIndices[num + 0] = sprite.mv1;
			triIndices[num + 1] = sprite.mv4;
			triIndices[num + 2] = sprite.mv2;
			triIndices[num + 3] = sprite.mv4;
			triIndices[num + 4] = sprite.mv3;
			triIndices[num + 5] = sprite.mv2;
		}
		activeBlocks.Add(sprite);
		SortActiveList(sprite);
		trisChanged = true;
	}

	protected void RemoveFromActiveList(GUISprite sprite)
	{
		int startIdx = activeBlocks.IndexOf(sprite);
		activeBlocks.Remove(sprite);
		RebuildTris(startIdx, activeBlocks.Count - 1);
		int num = 0;
		for (num = activeBlocks.Count * 6; num < triIndices.Length; num++)
		{
			triIndices[num] = 0;
		}
		trisChanged = true;
	}

	public void SortActiveList(GUISprite sprite)
	{
		int num = activeBlocks.IndexOf(sprite);
		int num2 = 0;
		int num3 = 0;
		int count = activeBlocks.Count;
		for (num2 = 1; num2 < count; num2++)
		{
			GUISprite gUISprite = (GUISprite)activeBlocks[num2];
			num3 = num2;
			while (num3 > 0 && !(((GUISprite)activeBlocks[num3 - 1]).depth >= gUISprite.depth))
			{
				activeBlocks[num3] = activeBlocks[num3 - 1];
				num3--;
			}
			activeBlocks[num3] = gUISprite;
		}
		int num4 = activeBlocks.IndexOf(sprite);
		if (num4 != num)
		{
			int num5 = 0;
			int num6 = 0;
			if (num4 > num)
			{
				num5 = num;
				num6 = num4;
			}
			else
			{
				num5 = num4;
				num6 = num;
			}
			RebuildTris(num5, num6);
			trisChanged = true;
		}
	}

	public GUISprite AddSprite(GameObject client, int width, int height, float depth, Vector2 LLUV)
	{
		Vector2 vector = PixelCoordToUVCoord((int)LLUV.x, (int)LLUV.y);
		Vector2 vector2 = PixelSpaceToUVSpace(width, height);
		if (availableBlocks.Count < 1)
		{
			EnlargeArrays(allocBlockSize);
		}
		int index = ((GUISprite)availableBlocks[0]).index;
		availableBlocks.RemoveAt(0);
		GUISprite gUISprite = sprites[index];
		gUISprite.client = client;
		gUISprite.depth = depth;
		gUISprite.lowerLeftUV = LLUV;
		gUISprite.uvDimensions = vector2;
		switch (plane)
		{
		case SPRITE_PLANE.XY:
			gUISprite.SetSizeXY(width, height);
			break;
		case SPRITE_PLANE.XZ:
			gUISprite.SetSizeXZ(width, height);
			break;
		case SPRITE_PLANE.YZ:
			gUISprite.SetSizeYZ(width, height);
			break;
		default:
			gUISprite.SetSizeXY(width, height);
			break;
		}
		AddToActiveList(gUISprite);
		UVs[gUISprite.uv1] = vector + Vector2.up * vector2.y;
		UVs[gUISprite.uv2] = vector;
		UVs[gUISprite.uv3] = vector + Vector2.right * vector2.x;
		UVs[gUISprite.uv4] = vector + vector2;
		vertsChanged = true;
		uvsChanged = true;
		return gUISprite;
	}

	public void RemoveSprite(GUISprite sprite)
	{
		sprite.SetSizeXY(0f, 0f);
		sprite.v1 = Vector3.zero;
		sprite.v2 = Vector3.zero;
		sprite.v3 = Vector3.zero;
		sprite.v4 = Vector3.zero;
		vertices[sprite.mv1] = sprite.v1;
		vertices[sprite.mv2] = sprite.v2;
		vertices[sprite.mv3] = sprite.v3;
		vertices[sprite.mv4] = sprite.v4;
		sprite.client = null;
		availableBlocks.Add(sprite);
		RemoveFromActiveList(sprite);
		vertsChanged = true;
	}

	public void HideSprite(GUISprite sprite)
	{
		vertices[sprite.mv1] = Vector3.zero;
		vertices[sprite.mv2] = Vector3.zero;
		vertices[sprite.mv3] = Vector3.zero;
		vertices[sprite.mv4] = Vector3.zero;
		sprite.hidden = true;
		vertsChanged = true;
	}

	public void ShowSprite(GUISprite sprite)
	{
		if (!(sprite.client == null))
		{
			sprite.hidden = false;
			sprite.Transform();
			vertsChanged = true;
		}
	}

	public GUISprite GetSprite(int i)
	{
		if (i < sprites.Length)
		{
			return sprites[i];
		}
		return null;
	}

	public void Transform(GUISprite sprite)
	{
		sprite.Transform();
		vertsChanged = true;
	}

	public void TransformBillboarded(GUISprite sprite)
	{
		Vector3 position = sprite.clientTransform.position;
		Transform transform = Camera.main.transform;
		vertices[sprite.mv1] = position + transform.TransformDirection(sprite.v1);
		vertices[sprite.mv2] = position + transform.TransformDirection(sprite.v2);
		vertices[sprite.mv3] = position + transform.TransformDirection(sprite.v3);
		vertices[sprite.mv4] = position + transform.TransformDirection(sprite.v4);
		vertsChanged = true;
	}

	public void UpdatePositions(GUISprite sprite)
	{
		vertices[sprite.mv1] = sprite.clientTransform.TransformPoint(sprite.v1);
		vertices[sprite.mv2] = sprite.clientTransform.TransformPoint(sprite.v2);
		vertices[sprite.mv3] = sprite.clientTransform.TransformPoint(sprite.v3);
		vertices[sprite.mv4] = sprite.clientTransform.TransformPoint(sprite.v4);
		vertsChanged = true;
	}

	public void UpdateUV(GUISprite sprite)
	{
		ref Vector2 reference = ref UVs[sprite.uv1];
		Vector2 lowerLeftUV = sprite.lowerLeftUV;
		Vector2 up = Vector2.up;
		Vector2 uvDimensions = sprite.uvDimensions;
		reference = lowerLeftUV + up * uvDimensions.y;
		UVs[sprite.uv2] = sprite.lowerLeftUV;
		ref Vector2 reference2 = ref UVs[sprite.uv3];
		Vector2 lowerLeftUV2 = sprite.lowerLeftUV;
		Vector2 right = Vector2.right;
		Vector2 uvDimensions2 = sprite.uvDimensions;
		reference2 = lowerLeftUV2 + right * uvDimensions2.x;
		UVs[sprite.uv4] = sprite.lowerLeftUV + sprite.uvDimensions;
		uvsChanged = true;
	}

	public void UpdateColors(GUISprite sprite)
	{
		colors[sprite.cv1] = sprite.color;
		colors[sprite.cv2] = sprite.color;
		colors[sprite.cv3] = sprite.color;
		colors[sprite.cv4] = sprite.color;
		colorsChanged = true;
	}

	public void UpdateBounds()
	{
		updateBounds = true;
	}

	public void ScheduleBoundsUpdate(float seconds)
	{
		boundUpdateInterval = seconds;
		InvokeRepeating("UpdateBounds", seconds, seconds);
	}

	public void CancelBoundsUpdate()
	{
		CancelInvoke("UpdateBounds");
	}

	private void Start()
	{
	}

	public virtual void LateUpdate()
	{
		if (meshChanged)
		{
			vertsChanged = false;
			uvsChanged = false;
			colorsChanged = false;
			trisChanged = false;
			meshChanged = false;
			updateBounds = false;
			mesh.Clear();
			mesh.vertices = vertices;
			mesh.uv = UVs;
			mesh.colors = colors;
			mesh.triangles = triIndices;
			return;
		}
		if (vertsChanged)
		{
			vertsChanged = false;
			if (autoUpdateBounds)
			{
				updateBounds = true;
			}
			mesh.vertices = vertices;
		}
		if (uvsChanged)
		{
			uvsChanged = false;
			mesh.uv = UVs;
		}
		if (colorsChanged)
		{
			colorsChanged = false;
			mesh.colors = colors;
		}
		if (trisChanged)
		{
			trisChanged = false;
			mesh.triangles = triIndices;
		}
		if (updateBounds)
		{
			updateBounds = false;
			mesh.RecalculateBounds();
		}
	}

	private void Update()
	{
		if (!useTouches)
		{
			return;
		}
		int num = 0;
		Camera camera = (Camera)GameObject.Find("GUI Camera L1").GetComponent(typeof(Camera));
		if (iPhoneInput.touchCount <= 0)
		{
			return;
		}
		num = 1 << base.gameObject.layer;
		iPhoneTouch[] touches = iPhoneInput.touches;
		int num2 = touches.Length;
		for (int i = 0; i < num2; i++)
		{
			iPhoneTouch iPhoneTouch = touches[i];
			Ray ray = camera.ScreenPointToRay(iPhoneTouch.position);
			RaycastHit hitInfo;
			switch (iPhoneTouch.phase)
			{
			case iPhoneTouchPhase.Began:
				if (Physics.Raycast(ray, out hitInfo, 100f, num))
				{
					GUIQuadObj gUIQuadObj = (GUIQuadObj)hitInfo.collider.gameObject.GetComponent(typeof(GUIQuadObj));
					if (gUIQuadObj != null && gUIQuadObj.QuadManager == this)
					{
						hitInfo.collider.gameObject.SendMessage("onGUIDown", iPhoneTouch, SendMessageOptions.DontRequireReceiver);
					}
					return;
				}
				break;
			case iPhoneTouchPhase.Moved:
				if (Physics.Raycast(ray, out hitInfo, 100f, num))
				{
					GUIQuadObj gUIQuadObj = (GUIQuadObj)hitInfo.collider.gameObject.GetComponent(typeof(GUIQuadObj));
					if (gUIQuadObj != null && gUIQuadObj.QuadManager == this)
					{
						hitInfo.collider.gameObject.SendMessage("onGUIMoved", iPhoneTouch, SendMessageOptions.DontRequireReceiver);
					}
					return;
				}
				break;
			case iPhoneTouchPhase.Ended:
				if (Physics.Raycast(ray, out hitInfo, 100f, num))
				{
					GUIQuadObj gUIQuadObj = (GUIQuadObj)hitInfo.collider.gameObject.GetComponent(typeof(GUIQuadObj));
					if (gUIQuadObj != null && gUIQuadObj.QuadManager == this)
					{
						hitInfo.collider.gameObject.SendMessage("onGUIUp", iPhoneTouch, SendMessageOptions.DontRequireReceiver);
					}
					return;
				}
				break;
			}
		}
	}
}
