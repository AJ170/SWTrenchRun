using System;
using UnityEngine;

[Serializable]
public class ExhaustPort : MonoBehaviour
{
	public static bool didHitExhaustPort = false;

	public bool shootable;

	public int hitsToDestroy;

	public BoxCollider boxCollider;

	public float originalX;

	private GameObject explosion;

	public ExhaustPort()
	{
		shootable = true;
		hitsToDestroy = 2;
	}

	public void Start()
	{
		resetColliderBounds();
	}

	private void resetColliderBounds()
	{
		boxCollider.size = SettingsManager.getInstance().exhaustPortLevelSettings.exhaustPortBoxColliderSize;
		boxCollider.center = SettingsManager.getInstance().exhaustPortLevelSettings.exhaustPortBoxColliderPosition;
	}

	public void resetPort()
	{
		resetColliderBounds();
		didHitExhaustPort = false;
		show();
	}

	public void show()
	{
		float x = originalX;
		Vector3 localPosition = transform.localPosition;
		localPosition.x = x;
		Vector3 vector2 = transform.localPosition = localPosition;
	}

	public void hide()
	{
		float x = originalX - 50f;
		Vector3 localPosition = transform.localPosition;
		localPosition.x = x;
		Vector3 vector2 = transform.localPosition = localPosition;
	}

	public void Main()
	{
	}
}
