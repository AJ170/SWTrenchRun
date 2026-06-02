using UnityEngine;

public class HitDistance : MonoBehaviour
{
	public Transform hitTarget;

	public Transform hitTarget2;

	private Vector3 endPoint;

	public HitData hitData1;

	public HitData[] hitDatas = new HitData[4];

	private Material lineMaterial;

	private float mua;

	private float mub;

	private Vector3 pa;

	private Vector3 pb;

	private double EPS = 0.1;

	private Vector3 p13;

	private Vector3 p43;

	private Vector3 p21;

	private float d1343;

	private float d4321;

	private float d1321;

	private float d4343;

	private float d2121;

	private float numer;

	private float denom;

	public Color lineColor = Color.white;

	public Color lineColor1 = Color.white;

	public Color lineColor2 = Color.white;

	private void Start()
	{
		hitData1 = new HitData(hitTarget);
		lineMaterial = new Material("Shader \"Lines/Colored Blended\" { SubShader { Pass { Blend SrcAlpha OneMinusSrcAlpha ZWrite Off Cull Front Fog { Mode Off } } } }");
		lineMaterial.hideFlags = HideFlags.HideAndDontSave;
		lineMaterial.shader.hideFlags = HideFlags.HideAndDontSave;
	}

	private void Update()
	{
		endPoint = base.transform.forward * 1000f + base.transform.position;
		hitData1.hitTarget2 = hitData1.hitTarget.forward * 1000f + hitData1.hitTarget.position;
		bool flag = LineLineIntersect(base.transform.position, endPoint, hitTarget.position, hitData1.hitTarget2, hitData1, clamp: true);
	}

	public void registerTies(GameObject[] ties)
	{
	}

	private float pointToLine(Vector3 P, Vector3 LP0, Vector3 LP1)
	{
		Vector3 vector = LP1 - LP0;
		Vector3 lhs = P - LP0;
		float num = Vector3.Dot(lhs, vector);
		float num2 = Vector3.Dot(vector, vector);
		float d = num / num2;
		Vector3 b = LP0 + d * vector;
		UnityEngine.Debug.Log(Vector3.Distance(LP0, b));
		return Vector3.Distance(P, b);
	}

	private bool LineLineIntersect(Vector3 p1, Vector3 p2, Vector3 p3, Vector3 p4, HitData hitData, bool clamp)
	{
		p13 = p1 - p3;
		p43 = p4 - p3;
		if ((double)Mathf.Abs(p43.x) < EPS && (double)Mathf.Abs(p43.y) < EPS && (double)Mathf.Abs(p43.z) < EPS)
		{
			return false;
		}
		p21 = p2 - p1;
		if ((double)Mathf.Abs(p21.x) < EPS && (double)Mathf.Abs(p21.y) < EPS && (double)Mathf.Abs(p21.z) < EPS)
		{
			return false;
		}
		d1343 = Vector3.Dot(p13, p43);
		d4321 = Vector3.Dot(p43, p21);
		d1321 = Vector3.Dot(p13, p21);
		d4343 = p43.x * p43.x + p43.y * p43.y + p43.z * p43.z;
		d2121 = p21.x * p21.x + p21.y * p21.y + p21.z * p21.z;
		denom = d2121 * d4343 - d4321 * d4321;
		if ((double)Mathf.Abs(denom) < EPS)
		{
			return false;
		}
		numer = d1343 * d4321 - d1321 * d4343;
		hitData.mua = numer / denom;
		hitData.mub = (d1343 + d4321 * hitData.mua) / d4343;
		hitData.pa = p1 + hitData.mua * p21;
		hitData.pb = p3 + hitData.mub * p43;
		return true;
	}

	private void OnRenderObject()
	{
		lineMaterial.SetPass(0);
		GL.Begin(1);
		GL.Color(lineColor);
		GL.Vertex(hitData1.pa);
		GL.Vertex(hitData1.pb);
		GL.End();
		GL.Begin(1);
		GL.Color(lineColor1);
		GL.Vertex(hitData1.hitTarget.position);
		GL.Vertex(hitData1.hitTarget2);
		GL.End();
		GL.Begin(1);
		GL.Color(lineColor2);
		Vector3 position = base.transform.position;
		Vector3 b = new Vector3(0f, 0.1f, 0f);
		GL.Vertex(position - b);
		GL.Vertex(endPoint);
		GL.End();
	}
}
