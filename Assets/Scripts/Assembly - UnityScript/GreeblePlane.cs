using System;
using UnityEngine;

[Serializable]
public class GreeblePlane : MonoBehaviour
{
	private Bounds cb;

	private float sizeX;

	private float sizeY;

	public void Start()
	{
		MeshFilter meshFilter = (MeshFilter)GetComponent(typeof(MeshFilter));
		cb = meshFilter.mesh.bounds;
		Vector3 size = cb.size;
		sizeX = size.x;
		Vector3 size2 = cb.size;
		sizeY = size2.y;
		Vector3 size3 = cb.size;
		string lhs = size3.x + " - ";
		Vector3 size4 = cb.size;
		string lhs2 = lhs + size4.y + " - ";
		Vector3 size5 = cb.size;
		UnityEngine.Debug.Log(lhs2 + size5.z);
	}

	public void createTiles()
	{
		int num = 0;
		Vector3 position = default(Vector3);
		int num2 = 0;
		for (num = 0; num < 20; num = checked(num + 1))
		{
			position.x = (float)(num % 10) * sizeX;
			if (num > 0 && num % 10 == 0)
			{
				num2 = checked(num2 + 1);
			}
			position.y = (float)num2 * sizeY;
			position.z = 0f;
			GameObject gameObject = (GameObject)UnityEngine.Object.Instantiate(this.gameObject, position, this.gameObject.transform.rotation);
			gameObject.transform.parent = this.gameObject.transform;
		}
	}

	public void Main()
	{
	}
}
