using System;
using UnityEngine;

[Serializable]
public class InfinitePlane : MonoBehaviour
{
	private static InfinitePlane instance;

	public GameObject target;

	public Vector2 size;

	public float bitmapSize;

	public float scaleModifier;

	public float heightArea;

	public TieFlightManager tfm;

	public GameObject horizonGlow;

	private Transform tfmTransform;

	private Transform targetTransform;

	private Transform thisTransform;

	private Renderer thisRenderer;

	private float ox;

	private float oy;

	public InfinitePlane()
	{
		bitmapSize = 1024f;
		scaleModifier = 100f;
		heightArea = 3000f;
	}

	public static InfinitePlane getInstance()
	{
		if (!instance)
		{
			instance = (InfinitePlane)UnityEngine.Object.FindObjectOfType(typeof(InfinitePlane));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active InfinitePlane script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void Start()
	{
		tfm = TieFlightManager.getInstance();
		tfmTransform = tfm.transform;
		targetTransform = target.transform;
		thisTransform = transform;
		thisRenderer = GetComponent<Renderer>();
		Material material = thisRenderer.material;
		Vector3 lossyScale = thisTransform.lossyScale;
		float x = lossyScale.x / scaleModifier;
		Vector3 lossyScale2 = thisTransform.lossyScale;
		material.SetTextureScale("_MainTex", new Vector2(x, lossyScale2.z / scaleModifier));
		Material material2 = thisRenderer.material;
		Vector3 lossyScale3 = thisTransform.lossyScale;
		float x2 = lossyScale3.x / scaleModifier;
		Vector3 lossyScale4 = thisTransform.lossyScale;
		material2.SetTextureScale("_BumpMap", new Vector2(x2, lossyScale4.z / scaleModifier));
	}

	public void updatePosition()
	{
		Vector3 position = targetTransform.position;
		float z = position.z;
		Vector3 position2 = thisTransform.position;
		position2.z = z;
		Vector3 vector2 = thisTransform.position = position2;
		Vector3 position3 = targetTransform.position;
		float x = position3.x;
		Vector3 position4 = thisTransform.position;
		position4.x = x;
		Vector3 vector4 = thisTransform.position = position4;
		Vector3 position5 = targetTransform.position;
		float y = position5.y - heightArea;
		Vector3 position6 = thisTransform.position;
		position6.y = y;
		Vector3 vector6 = thisTransform.position = position6;
		Vector3 position7 = targetTransform.position;
		float y2 = position7.y;
		Vector3 position8 = tfmTransform.position;
		position8.y = y2;
		Vector3 vector8 = tfmTransform.position = position8;
	}

	public void updateUVs()
	{
		Vector3 position = targetTransform.position;
		ox = position.x % bitmapSize / bitmapSize;
		Vector3 position2 = targetTransform.position;
		oy = position2.z % bitmapSize / bitmapSize;
		thisRenderer.material.SetTextureOffset("_MainTex", new Vector2(ox * -1f, oy * -1f));
		thisRenderer.material.SetTextureOffset("_BumpMap", new Vector2(ox * -1f, oy * -1f));
	}

	public void FixedUpdate()
	{
		doUpdate();
	}

	public void doUpdate()
	{
		updatePosition();
		updateUVs();
	}

	public void Main()
	{
	}
}
