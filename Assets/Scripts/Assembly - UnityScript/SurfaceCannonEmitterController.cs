using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[Serializable]
public class SurfaceCannonEmitterController : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class loadSurfaceCannonSound_0024302 : GenericGenerator<object>
	{
		internal SurfaceCannonEmitterController _0024self_940;

		public loadSurfaceCannonSound_0024302(SurfaceCannonEmitterController self_)
		{
			_0024self_940 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_940);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class handleFireCannons_0024303 : GenericGenerator<WaitForSeconds>
	{
		internal Collider _0024other946;

		internal Cannon _0024cannon947;

		internal SurfaceCannonEmitterController _0024self_948;

		public handleFireCannons_0024303(Collider other, Cannon cannon, SurfaceCannonEmitterController self_)
		{
			_0024other946 = other;
			_0024cannon947 = cannon;
			_0024self_948 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024other946, _0024cannon947, _0024self_948);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class fireLaserAudio_0024304 : GenericGenerator<WaitForSeconds>
	{
		internal SurfaceCannonEmitterController _0024self_950;

		public fireLaserAudio_0024304(SurfaceCannonEmitterController self_)
		{
			_0024self_950 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_950);
		}
	}

	private static SurfaceCannonEmitterController instance;

	public ParticleEmitter emitter;

	public GameObject xwing;

	private Transform thisTransform;

	public Transform xwingTransform;

	private XwingManager xm;

	private TrenchRunArcadeSettings tras;

	private ScoreManager scoreManager;

	private int firingCount;

	private SourceAudio cannonSound;

	private float secondShotWaitTime;

	private float currentLevel;

	public RaycastHit rch;

	public bool hit;

	public int layerMask;

	private bool canFire;

	private int r;

	private int firedCount;

	private Vector3 pos;

	public SurfaceCannonEmitterController()
	{
		secondShotWaitTime = 0.5f;
		hit = false;
		layerMask = 1 << 8;
		canFire = true;
		r = 0;
		firedCount = 0;
	}

	public static SurfaceCannonEmitterController getInstance()
	{
		if (!instance)
		{
			instance = (SurfaceCannonEmitterController)UnityEngine.Object.FindObjectOfType(typeof(SurfaceCannonEmitterController));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active SurfaceCannonEmitterController script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public void Start()
	{
		thisTransform = transform;
		xwing = XWingFlightControls.getInstance().gameObject;
		xwingTransform = xwing.transform;
		xm = XwingManager.getInstance();
		tras = TrenchRunArcadeSettings.getInstance();
		scoreManager = ScoreManager.getInstance();
		setFiringRange();
		StartCoroutine_Auto(loadSurfaceCannonSound());
	}

	public IEnumerator loadSurfaceCannonSound()
	{
		return new loadSurfaceCannonSound_0024302(this).GetEnumerator();
	}

	public void setFiringRange()
	{
		if (SettingsDelegate.gameLevel <= GameLevels.EXHAUST_PORT)
		{
			int difficulty = SettingsDelegate.difficulty;
			if (difficulty == DifficultySettings.EASY)
			{
				firingCount = 2;
				secondShotWaitTime = 0.5f;
			}
			else if (difficulty == DifficultySettings.MEDIUM)
			{
				firingCount = 2;
				secondShotWaitTime = 0.5f;
			}
			else if (difficulty == DifficultySettings.HARD)
			{
				firingCount = 2;
				secondShotWaitTime = 0.5f;
			}
			else if (difficulty == DifficultySettings.JEDI)
			{
				firingCount = 2;
				secondShotWaitTime = 0.5f;
			}
			return;
		}
		if (SettingsDelegate.gameLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			currentLevel = DogFightArcadeSettings.getInstance().getCurrentDogFightArcadeSubLevel();
		}
		else
		{
			if (SettingsDelegate.gameLevel != GameLevels.TRENCH_RUN_ARCADE && SettingsDelegate.gameLevel != GameLevels.HAN_SOLO_ARCADE)
			{
				firingCount = 2;
				secondShotWaitTime = 0.5f;
				return;
			}
			currentLevel = TrenchRunArcadeSettings.getInstance().getCurrentTrenchRunArcadeSubLevel();
		}
		if (currentLevel < 5f)
		{
			firingCount = 2;
			secondShotWaitTime = 0.5f;
		}
		else if (!(currentLevel < 5f) && currentLevel < 10f)
		{
			firingCount = 2;
			secondShotWaitTime = 0.5f;
		}
		else if (!(currentLevel < 10f) && currentLevel < 15f)
		{
			firingCount = 2;
			secondShotWaitTime = 0.5f;
		}
		else if (!(currentLevel < 15f))
		{
			firingCount = 2;
			secondShotWaitTime = 0.5f;
		}
	}

	public void OnTriggerEnter(Collider other)
	{
		if (canFire)
		{
			handleOnTriggerEvent(other);
		}
	}

	private void handleOnTriggerEvent(Collider other)
	{
		if (!(other.gameObject.name == "CannonsContainer"))
		{
			return;
		}
		Cannon cannon = other.gameObject.GetComponent("Cannon") as Cannon;
		if (!cannon.isHidden)
		{
			if (!cannon.hasBeenCounted)
			{
				cannon.hasBeenCounted = true;
				scoreManager.addCannonToTotal();
			}
			StartCoroutine_Auto(handleFireCannons(other, cannon));
		}
	}

	private IEnumerator handleFireCannons(Collider other, Cannon cannon)
	{
		return new handleFireCannons_0024303(other, cannon, this).GetEnumerator();
	}

	private IEnumerator fireLaserAudio()
	{
		return new fireLaserAudio_0024304(this).GetEnumerator();
	}

	private void fireCannons(Collider other, Cannon cannon, bool secondShot)
	{
		cannon.StartCoroutine_Auto(cannon.showLight());
		thisTransform.LookAt(xwingTransform);
		pos = other.gameObject.transform.position;
		pos.y += 10f;
		hit = Physics.Linecast(pos, xwingTransform.position, out rch);
		if (hit && (rch.collider.gameObject.name == "Xwing" || rch.collider.gameObject.name == "Falcon"))
		{
			emitter.gameObject.transform.position = cannon.topTransform.position;
			emitter.gameObject.transform.LookAt(xwingTransform);
			emitter.Emit(2);
			if (!SoundEngine.isMuted)
			{
				StartCoroutine_Auto(fireLaserAudio());
			}
			if (firedCount % firingCount == 0)
			{
				xm.registerShieldHit();
			}
			checked
			{
				firedCount++;
			}
		}
	}

	public void Main()
	{
	}
}
