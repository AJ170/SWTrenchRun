using System;
using UnityEngine;

[Serializable]
public class TrenchTop : MonoBehaviour
{
	public GameObject pieceLeftNear;

	public Mesh meshLeftNearLOD0;

	public Mesh meshLeftNearLOD1;

	public GameObject pieceLeftFar;

	public Mesh meshLeftFarLOD0;

	public Mesh meshLeftFarLOD1;

	public GameObject pieceRightNear;

	public Mesh meshRightNearLOD0;

	public Mesh meshRightNearLOD1;

	public GameObject pieceRightFar;

	public Mesh meshRightFarLOD0;

	public Mesh meshRightFarLOD1;

	public float thresholdDistance;

	public float verticalThreshold;

	public bool LOD;

	private MeshFilter lnMF;

	private MeshFilter lfMF;

	private MeshFilter rnMF;

	private MeshFilter rfMF;

	private Transform thisTransform;

	private Transform cameraTransform;

	public TrenchTop()
	{
		LOD = false;
	}

	public void Start()
	{
		thisTransform = transform;
		cameraTransform = Camera.main.transform;
		lnMF = (MeshFilter)pieceLeftNear.GetComponent(typeof(MeshFilter));
		lfMF = (MeshFilter)pieceLeftFar.GetComponent(typeof(MeshFilter));
		rnMF = (MeshFilter)pieceRightNear.GetComponent(typeof(MeshFilter));
		rfMF = (MeshFilter)pieceRightFar.GetComponent(typeof(MeshFilter));
	}

	public void Update()
	{
		if (Vector3.Distance(thisTransform.position, cameraTransform.position) > thresholdDistance)
		{
			LOD = true;
		}
		else
		{
			LOD = false;
		}
		if (LOD)
		{
			lnMF.mesh = meshLeftNearLOD1;
			lfMF.mesh = meshLeftFarLOD1;
			rnMF.mesh = meshRightNearLOD1;
			rfMF.mesh = meshRightFarLOD1;
		}
		else
		{
			lnMF.mesh = meshLeftNearLOD0;
			lfMF.mesh = meshLeftFarLOD0;
			rnMF.mesh = meshRightNearLOD0;
			rfMF.mesh = meshRightFarLOD0;
		}
	}

	public void Main()
	{
	}
}
