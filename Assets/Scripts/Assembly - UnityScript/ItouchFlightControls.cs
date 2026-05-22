using Boo.Lang.Runtime;
using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class ItouchFlightControls : MonoBehaviour
{
	public GameObject mainCamera;

	public GameObject starsPlane;

	public float cameraDistance;

	public float cameraHeight;

	public float screenTouchWidth;

	public float screenTouchHeight;

	private float screenWidth;

	private float screenHeight;

	private float halfScreenX;

	private float halfScreenY;

	public ItouchFlightControls()
	{
		cameraDistance = 0.9f * -1f;
		cameraHeight = 0.2f;
		screenTouchWidth = 30f;
		screenTouchHeight = 36f;
		screenWidth = Screen.width;
		screenHeight = Screen.height;
		halfScreenX = (float)Screen.width * 0.5f;
		halfScreenY = (float)Screen.height * 0.5f;
	}

	public void Start()
	{
		screenWidth = Screen.width;
		screenHeight = Screen.height;
		halfScreenX = screenWidth * 0.5f;
		halfScreenY = screenHeight * 0.5f;
	}

	public void FixedUpdate()
	{
		if (Extensions.get_length((System.Array)iPhoneInput.touches) == 2)
		{
			userInput();
		}
		transform.Translate(0f, 0f, 2f);
		Quaternion rotation = transform.rotation;
		Vector3 position = transform.position;
		float x = position.x;
		Vector3 position2 = mainCamera.transform.position;
		position2.x = x;
		Vector3 vector2 = mainCamera.transform.position = position2;
		Vector3 position3 = transform.position;
		float y = position3.y;
		Vector3 position4 = mainCamera.transform.position;
		position4.y = y;
		Vector3 vector4 = mainCamera.transform.position = position4;
		Vector3 position5 = transform.position;
		float z = position5.z;
		Vector3 position6 = mainCamera.transform.position;
		position6.z = z;
		Vector3 vector6 = mainCamera.transform.position = position6;
		mainCamera.transform.Translate(0f, cameraHeight, cameraDistance);
	}

	public void userInput()
	{
		int num = 0;
		UnityScript.Lang.Array array = new UnityScript.Lang.Array();
		UnityScript.Lang.Array array2 = new UnityScript.Lang.Array();
		double num2 = 0.0;
		double num3 = 0.0;
		int i = 0;
		iPhoneTouch[] touches = iPhoneInput.touches;
		for (int length = touches.Length; i < length; i = checked(i + 1))
		{
			num = checked(num + 1);
			num2 += (double)touches[i].position.x;
			num3 += (double)touches[i].position.y;
			array.push(touches[i].position.x);
			array2.push(touches[i].position.y);
		}
		num2 *= 0.5;
		num3 *= 0.5;
		num2 /= (double)screenWidth;
		num3 /= (double)screenHeight;
		num2 = (double)screenTouchWidth * num2 - (double)(screenTouchWidth * 0.5f);
		num3 = (double)screenTouchHeight * num3 - (double)(screenTouchHeight * 0.5f);
		float angle2D = getAngle2D(RuntimeServices.UnboxSingle(array[0]), RuntimeServices.UnboxSingle(array2[0]), RuntimeServices.UnboxSingle(array[1]), RuntimeServices.UnboxSingle(array2[1]));
		double num4 = num2;
		Vector3 position = transform.position;
		position.x = (float)num4;
		Vector3 vector2 = transform.position = position;
		double num5 = num3;
		Vector3 position2 = transform.position;
		position2.y = (float)num5;
		Vector3 vector4 = transform.position = position2;
		transform.rotation = Quaternion.Euler(0f, 0f, angle2D);
	}

	public float getAngle2D(float pointAX, float pointAY, float pointBX, float pointBY)
	{
		float y = pointAY - pointBY;
		float x = pointAX - pointBX;
		float num = Mathf.Atan2(y, x);
		float d = num * 180f / (float)Math.PI;
		return convertDeg(d);
	}

	public float convertDeg(float d)
	{
		return (!(d < 0f)) ? d : (180f + (180f - Mathf.Abs(d)));
	}

	public void OnGUI_save()
	{
		Rect position = new Rect(0f, screenHeight - 100f, 100f, 100f);
		GUI.Box(new Rect(screenWidth - 20f, 10f, 10f, screenHeight - 10f), "< >");
		GUI.Box(position, "< >");
	}

	public void Main()
	{
	}
}
