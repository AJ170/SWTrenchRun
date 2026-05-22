using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class Cannon : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class showLight_0024305 : GenericGenerator<WaitForSeconds>
	{
		internal Cannon _0024self_930;

		public showLight_0024305(Cannon self_)
		{
			_0024self_930 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_930);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class lookAtTarget_0024420 : GenericGenerator<WaitForSeconds>
	{
		internal Cannon _0024self_926;

		public lookAtTarget_0024420(Cannon self_)
		{
			_0024self_926 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_926);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class destroyLater_0024421 : GenericGenerator<WaitForSeconds>
	{
		internal Cannon _0024self_928;

		public destroyLater_0024421(Cannon self_)
		{
			_0024self_928 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_928);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class flyLight_0024422 : GenericGenerator<WaitForSeconds>
	{
		internal Cannon _0024self_934;

		public flyLight_0024422(Cannon self_)
		{
			_0024self_934 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_934);
		}
	}

	public static bool canShowDestroyedVersion = true;

	public bool shootable;

	public int hitsToDestroy;

	public float originalX;

	public GameObject top;

	public bool isHidden;

	public bool canFire;

	public bool hasBeenCounted;

	public Light laserLight;

	public int hitCount;

	public GameObject destroyedCannonPrefab;

	public GameObject destroyedCannonMutedPrefab;

	public GameObject destroyedCannon;

	private GameObject explosion;

	private GameObject xwing;

	private Transform xwingTransform;

	private Transform falconTransform;

	private Transform thisTransform;

	public Transform topTransform;

	private ExplosionManager expm;

	private Transform laserLightTransform;

	private float originalLightZ;

	private Transform transformToLookAt;

	private bool isSurfaceCannon;

	public static bool cannonCanFire = false;

	private Vector3 rot3;

	public float rotAngle;

	private float rz;

	private float distance;

	private bool isFlyingLight;

	private bool doInteruptFlight;

	private float flightDistance;

	private Vector3 pos;

	private DetonatorSound ds;

	public Cannon()
	{
		shootable = true;
		hitsToDestroy = 4;
		isHidden = false;
		canFire = false;
		hasBeenCounted = false;
		hitCount = 0;
		isSurfaceCannon = false;
		isFlyingLight = false;
		doInteruptFlight = false;
	}

	public void Start()
	{
		expm = ExplosionManager.getInstance();
		xwing = XWingFlightControls.getInstance().transform.gameObject;
		xwingTransform = xwing.transform;
		transformToLookAt = xwingTransform;
		thisTransform = transform;
		topTransform = top.transform;
		if (SettingsDelegate.gameLevel != GameLevels.DOG_FIGHT && SettingsDelegate.gameLevel != GameLevels.DOG_FIGHT_ARCADE)
		{
			laserLightTransform = laserLight.transform;
			laserLight.enabled = false;
			laserLight.range = 50f;
			laserLight.intensity = 1.75f;
			Vector3 localPosition = laserLightTransform.localPosition;
			originalLightZ = localPosition.y;
		}
		float num = UnityEngine.Random.Range(0, 2);
		if (num == 1f)
		{
			canFire = true;
		}
		StartCoroutine_Auto(lookAtTarget());
		if (HanSoloGameManager.getInstance().isStarted)
		{
			setAsSurfaceCannon();
		}
		else
		{
			thisTransform.localScale *= 0.85f;
		}
	}

	public void setAsSurfaceCannon()
	{
		isSurfaceCannon = true;
		falconTransform = XWingFlightControls.getInstance().falconPrefab.transform;
		transformToLookAt = falconTransform;
		gameObject.transform.parent.tag = "SurfaceCannon";
		StartCoroutine_Auto(lookAtTarget());
		StartCoroutine_Auto(destroyLater());
		StartCoroutine_Auto(showLight());
	}

	private IEnumerator lookAtTarget()
	{
		return new lookAtTarget_0024420(this).GetEnumerator();
	}

	private IEnumerator destroyLater()
	{
		return new destroyLater_0024421(this).GetEnumerator();
	}

	public void fireCannons(ParticleEmitter emitter, Transform emitterTransform)
	{
		Vector3 position = transform.parent.transform.position;
		float z = position.z;
		Vector3 position2 = transformToLookAt.position;
		distance = z - position2.z;
		if (!(distance < 40f))
		{
			emitterTransform.position = thisTransform.position;
			emitterTransform.Translate(0f, 10f, 0f);
			emitterTransform.LookAt(transformToLookAt.position);
			emitter.Emit(2);
			StartCoroutine_Auto(showLight());
		}
	}

	public IEnumerator showLight()
	{
		return new showLight_0024305(this).GetEnumerator();
	}

	private IEnumerator flyLight()
	{
		return new flyLight_0024422(this).GetEnumerator();
	}

	public void resetCannon()
	{
		if (!isSurfaceCannon)
		{
			resetHitCount();
			hasBeenCounted = false;
			showCannon();
		}
	}

	public void resetHitCount()
	{
		hitCount = 0;
	}

	public void showCannon()
	{
		if ((bool)transform)
		{
			isHidden = false;
			float x = originalX;
			Vector3 localPosition = transform.localPosition;
			localPosition.x = x;
			Vector3 vector2 = transform.localPosition = localPosition;
		}
	}

	public void hideCannon()
	{
		isHidden = true;
		float x = originalX - 250f;
		Vector3 localPosition = transform.localPosition;
		localPosition.x = x;
		Vector3 vector2 = transform.localPosition = localPosition;
	}

	public void increaseHitCount()
	{
		if (isHidden)
		{
			return;
		}
		checked
		{
			if (ShipModes.shipMode == ShipModes.SHIP_FALCON || GameLevels.currentLevel == GameLevels.HAN_SOLO || GameLevels.currentLevel == GameLevels.HAN_SOLO_ARCADE)
			{
				hitCount = hitsToDestroy;
			}
			else
			{
				hitCount++;
			}
			if (hitCount < hitsToDestroy)
			{
				return;
			}
			isHidden = true;
			if (!transform)
			{
				return;
			}
			pos = transform.position;
		}
		pos.y += 5f;
		if (isSurfaceCannon && canShowDestroyedVersion)
		{
			destroyedCannon = (GameObject)UnityEngine.Object.Instantiate(destroyedCannonPrefab, transform.parent.position, transform.parent.rotation);
			if (SoundEngine.isMuted)
			{
				ds = (destroyedCannon.GetComponentInChildren(typeof(DetonatorSound)) as DetonatorSound);
				if ((bool)(UnityEngine.Object)ds)
				{
					UnityEngine.Object.Destroy((UnityEngine.Object)ds);
				}
			}
		}
		else if (canShowDestroyedVersion)
		{
			explosion = expm.getDetonator(0.7f);
			if (SoundEngine.isMuted)
			{
				ds = (explosion.GetComponentInChildren(typeof(DetonatorSound)) as DetonatorSound);
				if ((bool)(UnityEngine.Object)ds)
				{
					UnityEngine.Object.Destroy((UnityEngine.Object)ds);
				}
			}
			explosion.transform.position = pos;
		}
		ScoreManager.getInstance().updateCannonsDestroyed();
		if (!hasBeenCounted)
		{
			hasBeenCounted = true;
			ScoreManager.getInstance().addCannonToTotal();
		}
		if (isSurfaceCannon)
		{
			UnityEngine.Object.Destroy(gameObject.transform.parent);
		}
		else
		{
			hideCannon();
		}
	}

	public void destroyCannonByXwingCollision()
	{
		hideCannon();
	}

	public void OnParticleCollision(GameObject obj)
	{
		if (obj.name != "Cannons" && obj.name != "SurfaceCannonsEmitter")
		{
			ScoreManager.getInstance().updateShotsHit();
			increaseHitCount();
		}
	}

	public void OnTriggerEnter(Collider collider)
	{
		if (collider.gameObject.name.ToLower().IndexOf("y-wing") <= -1)
		{
			if (collider.gameObject.name == "Xwing")
			{
				destroyCannonByXwingCollision();
			}
			else if (collider.gameObject.name != "SurfaceCannonsEmitter")
			{
				increaseHitCount();
			}
		}
	}

	public void Main()
	{
	}
}
