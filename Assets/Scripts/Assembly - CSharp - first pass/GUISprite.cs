using UnityEngine;

public class GUISprite
{
	protected float m_width;

	protected float m_height;

	protected float m_depth;

	protected Vector2 m_lowerLeftUV;

	protected Vector2 m_UVDimensions;

	protected GameObject m_client;

	protected GUIQuadMgr m_manager;

	protected bool m_hidden;

	protected Color m_color;

	public Transform clientTransform;

	public Vector3 offset;

	public int index;

	public Vector3 v1;

	public Vector3 v2;

	public Vector3 v3;

	public Vector3 v4;

	public int mv1;

	public int mv2;

	public int mv3;

	public int mv4;

	public int uv1;

	public int uv2;

	public int uv3;

	public int uv4;

	public int cv1;

	public int cv2;

	public int cv3;

	public int cv4;

	public int tv1;

	public int tv2;

	public int tv3;

	public int tv4;

	public int tv5;

	public int tv6;

	public GUIQuadMgr manager
	{
		get
		{
			return m_manager;
		}
		set
		{
			m_manager = value;
		}
	}

	public GameObject client
	{
		get
		{
			return m_client;
		}
		set
		{
			m_client = value;
			if (m_client != null)
			{
				clientTransform = m_client.transform;
			}
			else
			{
				clientTransform = null;
			}
		}
	}

	public float depth
	{
		get
		{
			return m_depth;
		}
		set
		{
			m_depth = value;
			m_manager.SortActiveList(this);
		}
	}

	public Vector2 lowerLeftUV
	{
		get
		{
			return m_lowerLeftUV;
		}
		set
		{
			m_lowerLeftUV = m_manager.PixelCoordToUVCoord(value);
			m_manager.UpdateUV(this);
		}
	}

	public Vector2 uvDimensions
	{
		get
		{
			return m_UVDimensions;
		}
		set
		{
			m_UVDimensions = value;
			m_manager.UpdateUV(this);
		}
	}

	public float width
	{
		get { return m_width; }
	}

	public float height
	{
		get { return m_height; }
	}

	public bool hidden
	{
		get
		{
			return m_hidden;
		}
		set
		{
			if (value != m_hidden)
			{
				m_hidden = value;
				if (value)
				{
					m_manager.HideSprite(this);
				}
				else
				{
					m_manager.ShowSprite(this);
				}
			}
		}
	}

	public Color color
	{
		get
		{
			return m_color;
		}
		set
		{
			m_color = value;
			m_manager.UpdateColors(this);
		}
	}

	public GUISprite()
	{
		m_width = 0f;
		m_height = 0f;
		m_depth = 0f;
		m_client = null;
		m_manager = null;
		m_hidden = false;
		m_color = Color.white;
		clientTransform = null;
		offset = new Vector3(0f, 0f, 0f);
		index = 0;
		v1 = new Vector3(0f, 0f, 0f);
		v2 = new Vector3(0f, 0f, 0f);
		v3 = new Vector3(0f, 0f, 0f);
		v4 = new Vector3(0f, 0f, 0f);
		mv1 = 0;
		mv2 = 0;
		mv3 = 0;
		mv4 = 0;
		uv1 = 0;
		uv2 = 0;
		uv3 = 0;
		uv4 = 0;
		cv1 = 0;
		cv2 = 0;
		cv3 = 0;
		cv4 = 0;
		tv1 = 0;
		tv2 = 0;
		tv3 = 0;
		tv4 = 0;
		tv5 = 0;
		tv6 = 0;
	}

	public void SetSizeXY(float width, float height)
	{
		m_width = width * 0.5f;
		m_height = height * 0.5f;
		Vector3 a = offset;
		Vector3 b = new Vector3(0f - m_width, m_height, 0f);
		v1 = a + b;
		Vector3 a2 = offset;
		Vector3 b2 = new Vector3(0f - m_width, 0f - m_height, 0f);
		v2 = a2 + b2;
		Vector3 a3 = offset;
		Vector3 b3 = new Vector3(m_width, 0f - m_height, 0f);
		v3 = a3 + b3;
		Vector3 a4 = offset;
		Vector3 b4 = new Vector3(m_width, m_height, 0f);
		v4 = a4 + b4;
		Transform();
	}

	public void SetSizeXZ(float width, float height)
	{
		m_width = width * 0.5f;
		m_height = height * 0.5f;
		Vector3 a = offset;
		Vector3 b = new Vector3(0f - m_width, 0f, m_height);
		v1 = a + b;
		Vector3 a2 = offset;
		Vector3 b2 = new Vector3(0f - m_width, 0f, 0f - m_height);
		v2 = a2 + b2;
		Vector3 a3 = offset;
		Vector3 b3 = new Vector3(m_width, 0f, 0f - m_height);
		v3 = a3 + b3;
		Vector3 a4 = offset;
		Vector3 b4 = new Vector3(m_width, 0f, m_height);
		v4 = a4 + b4;
		Transform();
	}

	public void SetSizeYZ(float width, float height)
	{
		m_width = width * 0.5f;
		m_height = height * 0.5f;
		Vector3 a = offset;
		Vector3 b = new Vector3(0f, 0f - m_width, m_height);
		v1 = a + b;
		Vector3 a2 = offset;
		Vector3 b2 = new Vector3(0f, 0f - m_width, 0f - m_height);
		v2 = a2 + b2;
		Vector3 a3 = offset;
		Vector3 b3 = new Vector3(0f, m_width, 0f - m_height);
		v3 = a3 + b3;
		Vector3 a4 = offset;
		Vector3 b4 = new Vector3(0f, m_width, m_height);
		v4 = a4 + b4;
		Transform();
	}

	public void Resize(float width, float height)
	{
		switch (manager.plane)
		{
		case GUIQuadMgr.SPRITE_PLANE.XY:
			SetSizeXY(width, height);
			break;
		case GUIQuadMgr.SPRITE_PLANE.XZ:
			SetSizeXZ(width, height);
			break;
		case GUIQuadMgr.SPRITE_PLANE.YZ:
			SetSizeYZ(width, height);
			break;
		}
		uvDimensions = m_manager.PixelSpaceToUVSpace((int)width, (int)height);
	}

	public void Transform()
	{
		if (!m_hidden)
		{
			m_manager.UpdatePositions(this);
		}
	}

	public void TransformBillboarded(Transform t)
	{
	}
}
