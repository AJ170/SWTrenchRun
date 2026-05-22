using Boo.Lang.Runtime;
using System;
using UnityEngine;

[Serializable]
public class FloodWarning : MonoBehaviour
{
	public Texture2D overlay;

	public bool showing;

	private BrassMonkeyDetection brassMonkeyDetection;

	public float alpha;

	private int sw;

	private int sh;

	public FloodWarning()
	{
		showing = false;
		alpha = 0f;
		sw = 810;
		sh = 540;
	}

	public void Start()
	{
	}

	public void OnGUI()
	{
		if (alpha != 0f)
		{
			GUI.depth = 101;
			GUI.DrawTexture(new Rect(0f, 0f, sw, sh), overlay);
			GUI.Label(new Rect(370f, 205f, 480f, 470f), "Flood Warning!");
			GUI.Label(new Rect(265f, 235f, 340f, 470f), "There's just too much traffic on your network right now for this game to work correctly with the iPhone controller. Shut down any applications that are using the network or try again later.");
			if (GUI.Button(new Rect(360f, 350f, 100f, 25f), "Play Online"))
			{
				UnityEngine.Debug.Log("Playing Online");
				brassMonkeyDetection.PlayOnline();
				hide();
			}
			GUI.depth = 0;
		}
	}

	public void hide()
	{
		alpha = 0f;
		showing = false;
	}

	public void show(object brassMonkeyDetection)
	{
		UnityEngine.Debug.Log("Showing");
		this.brassMonkeyDetection = (BrassMonkeyDetection)RuntimeServices.Coerce(brassMonkeyDetection, typeof(BrassMonkeyDetection));
		alpha = 1f;
		showing = true;
		UnityEngine.Debug.Log("alpha = " + alpha);
	}

	public void Main()
	{
	}
}
