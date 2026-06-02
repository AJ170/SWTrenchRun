using System;
using UnityEngine;

[Serializable]
public class BitmapExplosion_0 : MonoBehaviour
{
	public int uvAnimationTileX;

	public int uvAnimationTileY;

	private int index;

	private Vector2 size;

	private Vector2 offset;

	private Renderer thisRenderer;

	private Vector3 originalScale;

	public bool isPaused;

	public BitmapExplosion_0()
	{
		uvAnimationTileX = 24;
		uvAnimationTileY = 1;
		size = new Vector2(0.05f, 1f);
		offset = Vector2.zero;
		isPaused = true;
	}

	public void Start()
	{
		thisRenderer = GetComponent<Renderer>();
		thisRenderer.material.SetTextureScale("_MainTex", size);
		originalScale = gameObject.transform.localScale;
		hideExplosion();
	}

	public void animate()
	{
		isPaused = false;
		thisRenderer.enabled = true;
		index = 0;
	}

	private void hideExplosion()
	{
		isPaused = true;
		index = uvAnimationTileX;
		thisRenderer.enabled = false;
		gameObject.transform.localScale = originalScale;
	}

	public void doUpdate()
	{
		if (!isPaused)
		{
			checked
			{
				index++;
				if (index == uvAnimationTileX)
				{
					hideExplosion();
				}
			}
			offset.x = (float)index * size.x;
			offset.y = 1f;
			thisRenderer.material.SetTextureOffset("_MainTex", offset);
		}
	}

	public void Main()
	{
	}
}
