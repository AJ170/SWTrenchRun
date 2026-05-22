using System;
using UnityEngine;

[Serializable]
public class TieRadarObject
{
	public GameObject tieGameObject;

	public Transform tieTransform;

	public TieFighter tieFighter;

	public bool visible;

	public float scale;

	public Vector2 position;

	public TieRadarObject()
	{
		visible = true;
		scale = 1f;
		position = Vector2.zero;
	}

	public void Main()
	{
	}
}
