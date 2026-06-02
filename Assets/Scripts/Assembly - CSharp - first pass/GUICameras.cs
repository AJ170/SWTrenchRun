using UnityEngine;

public class GUICameras : MonoBehaviour
{
	public bool VerticalOrientation = true;

	public Camera guiCamera;

	public void setOrtoSize(float value)
	{
		guiCamera.orthographicSize = value;
	}

	private void Awake()
	{
		foreach (Transform item in base.gameObject.transform)
		{
			guiCamera = item.GetComponent<Camera>();
		}
	}
}
