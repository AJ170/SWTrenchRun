using Boo.Lang.Runtime;
using System;
using System.Collections;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class ExplosionManager : MonoBehaviour
{
	private static ExplosionManager instance;

	public GameObject explosionSmall;

	public GameObject explosionMedium;

	public GameObject explosionLarge;

	public GameObject detonator_insanity;

	public GameObject detonator_insanity_tie;

	private UnityScript.Lang.Array explosions;

	private UnityScript.Lang.Array bitmapExplosions;

	private GameObject gO;

	private float explosionLife;

	private GameObject dexp;

	public ExplosionManager()
	{
		explosions = new UnityScript.Lang.Array();
		bitmapExplosions = new UnityScript.Lang.Array();
		explosionLife = 10f;
	}

	public static ExplosionManager getInstance()
	{
		if (!instance)
		{
			instance = (ExplosionManager)UnityEngine.Object.FindObjectOfType(typeof(ExplosionManager));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active ExplosionManager script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void Start()
	{
		for (int i = 0; i < 8; i = checked(i + 1))
		{
			gO = (GameObject)UnityEngine.Object.Instantiate(explosionMedium, Vector3.zero, Quaternion.Euler(new Vector3(0f, 180f, 0f)));
			bitmapExplosions.Push(gO.GetComponent("BitmapExplosion_0"));
			explosions.Push(gO);
		}
	}

	public void deleteAllObjects()
	{
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(bitmapExplosions);
		while (enumerator.MoveNext())
		{
			BitmapExplosion_0 bitmapExplosion_ = (BitmapExplosion_0)RuntimeServices.Coerce(enumerator.Current, typeof(BitmapExplosion_0));
			UnityEngine.Object.Destroy(bitmapExplosion_);
			UnityRuntimeServices.Update(enumerator, bitmapExplosion_);
		}
	}

	public void Update()
	{
		IEnumerator enumerator = UnityRuntimeServices.GetEnumerator(bitmapExplosions);
		while (enumerator.MoveNext())
		{
			BitmapExplosion_0 bitmapExplosion_ = (BitmapExplosion_0)RuntimeServices.Coerce(enumerator.Current, typeof(BitmapExplosion_0));
			bitmapExplosion_.doUpdate();
			UnityRuntimeServices.Update(enumerator, bitmapExplosion_);
		}
	}

	public GameObject getDetonator(float detail)
	{
		dexp = (GameObject)UnityEngine.Object.Instantiate(detonator_insanity, Vector3.zero, Quaternion.identity);
		Detonator val = dexp.GetComponent("Detonator") as Detonator;
		val.detail = detail;
		if (SoundEngine.isMuted)
		{
			DetonatorSound val2 = dexp.GetComponent("DetonatorSound") as DetonatorSound;
			if ((bool)(UnityEngine.Object)val2)
			{
				UnityEngine.Object.Destroy((UnityEngine.Object)val2);
			}
		}
		return dexp;
	}

	public GameObject getTieDetonator(float detail)
	{
		dexp = (GameObject)UnityEngine.Object.Instantiate(detonator_insanity_tie, Vector3.zero, Quaternion.identity);
		Detonator val = dexp.GetComponent("Detonator") as Detonator;
		val.detail = detail;
		if (SoundEngine.isMuted)
		{
			DetonatorSound val2 = dexp.GetComponent("DetonatorSound") as DetonatorSound;
			if ((bool)(UnityEngine.Object)val2)
			{
				UnityEngine.Object.Destroy((UnityEngine.Object)val2);
			}
		}
		return dexp;
	}

	public GameObject getExplosion()
	{
		explosions.Push(explosions.Shift());
		return (GameObject)RuntimeServices.Coerce(explosions[0], typeof(GameObject));
	}

	public void Main()
	{
	}
}
