using Boo.Lang.Runtime;
using System;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class AnimatedForce : MonoBehaviour
{
	private static AnimatedForce instance;

	public Material mat;

	public Texture2D clearTex;

	public Texture2D mat1;

	public Texture2D mat2;

	public Texture2D mat3;

	public Texture2D mat4;

	public float blended;

	public int currentTex;

	public UnityScript.Lang.Array mats;

	public bool isOn;

	public bool poweringOff;

	public double blendSpeed;

	private bool isRamping;

	public float forcePower;

	private bool rep1;

	private bool rep2;

	private int c1;

	private int c2;

	private int n1;

	private int n2;

	public int stage;

	public AnimatedForce()
	{
		blended = 0f;
		currentTex = 0;
		isOn = false;
		poweringOff = false;
		blendSpeed = 4.0;
		isRamping = false;
		forcePower = 0f;
		rep1 = false;
		rep2 = false;
		c1 = 0;
		c2 = 0;
		n1 = 0;
		n2 = 0;
		stage = 0;
	}

	public static AnimatedForce getInstance()
	{
		if (!instance)
		{
			instance = (AnimatedForce)UnityEngine.Object.FindObjectOfType(typeof(AnimatedForce));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active AnimatedForce script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void Start()
	{
		mats = new Texture2D[5]
		{
			clearTex,
			mat1,
			mat2,
			mat3,
			mat4
		};
		mat.SetTexture("_MainTex", clearTex);
		mat.SetTexture("_BackTex", clearTex);
	}

	public void showForce()
	{
		if (!isOn)
		{
			isOn = true;
			n1 = 0;
			n2 = 0;
			c1 = 0;
			c2 = 0;
		}
	}

	public void nextTexture()
	{
		isRamping = false;
		blended = 0f;
	}

	public void hideForce()
	{
		blended = 0f;
		isOn = false;
		mat.SetTexture("_MainTex", clearTex);
		mat.SetTexture("_BackTex", clearTex);
	}

	public void Update()
	{
		if (isOn)
		{
			checked
			{
				stage = (int)Mathf.Floor(unchecked(forcePower / 0.25f));
				if (forcePower == 0f)
				{
					n1 = 0;
					n2 = 0;
				}
				else
				{
					n1 = stage;
					n2 = Mathf.Min(stage + 1, 4);
				}
			}
			mat.SetFloat("_Blend", forcePower % 0.25f / 0.25f);
			if (n1 != c1)
			{
				mat.SetTexture("_MainTex", (Texture)RuntimeServices.Coerce(mats[n1], typeof(Texture)));
				c1 = n1;
			}
			if (n2 != c2)
			{
				mat.SetTexture("_BackTex", (Texture)RuntimeServices.Coerce(mats[n2], typeof(Texture)));
				c2 = n2;
			}
		}
	}

	public void Main()
	{
	}
}
