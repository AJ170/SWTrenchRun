using UnityEngine;

public class SndManager : MonoBehaviour
{
	public enum Fade
	{
		None,
		In,
		Out
	}

	public Camera pCamera;

	public AudioClip[] pMusic;

	public AudioClip[] pSFX;

	private GameObject ptrCamera;

	private GameObject ptrBackground;

	private GameObject ptrSFX;

	private bool pMusicOn;

	private float pTimer;

	private Fade pFadeDir;

	private float pFadeSpeed;

	public void PlaySFX(int Index)
	{
		if (!ptrSFX.GetComponent<AudioSource>().isPlaying && pSFX[Index] != null)
		{
			ptrSFX.GetComponent<AudioSource>().clip = pSFX[Index];
			ptrSFX.GetComponent<AudioSource>().Play();
		}
	}

	public void PlayMusic(int Index)
	{
		if (pMusic[Index] != null)
		{
			ptrBackground.GetComponent<AudioSource>().Stop();
			ptrBackground.GetComponent<AudioSource>().clip = pMusic[Index];
			ptrBackground.GetComponent<AudioSource>().Play();
		}
	}

	public void FadeMusic(Fade Dir)
	{
		pFadeDir = Dir;
	}

	public void SetMusicVolume(float Vol)
	{
		ptrBackground.GetComponent<AudioSource>().volume = Vol;
	}

	private void Awake()
	{
		ptrCamera = GameObject.Find("AudCamera");
		ptrBackground = GameObject.Find("AudBackground");
		ptrSFX = GameObject.Find("AudSFX");
		pMusicOn = false;
		pTimer = Time.time + 0.25f;
		pFadeDir = Fade.None;
		pFadeSpeed = 0.017f;
	}

	private void FixedUpdate()
	{
		switch (pFadeDir)
		{
		case Fade.In:
			ptrBackground.GetComponent<AudioSource>().volume = ptrBackground.GetComponent<AudioSource>().volume + pFadeSpeed;
			if (ptrBackground.GetComponent<AudioSource>().volume > 1f)
			{
				pFadeDir = Fade.None;
				ptrBackground.GetComponent<AudioSource>().volume = 1f;
			}
			break;
		case Fade.Out:
			ptrBackground.GetComponent<AudioSource>().volume = ptrBackground.GetComponent<AudioSource>().volume - pFadeSpeed;
			if (ptrBackground.GetComponent<AudioSource>().volume < 0f)
			{
				pFadeDir = Fade.None;
				ptrBackground.GetComponent<AudioSource>().volume = 0f;
			}
			break;
		}
	}

	private void Update()
	{
		if (!pMusicOn && Time.time > pTimer)
		{
			pMusicOn = true;
			if (pMusic[0] != null)
			{
				PlayMusic(0);
			}
		}
		ptrCamera.transform.position = pCamera.transform.position;
	}
}
