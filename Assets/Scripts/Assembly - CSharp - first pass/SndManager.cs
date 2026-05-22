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
		if (!ptrSFX.audio.isPlaying && pSFX[Index] != null)
		{
			ptrSFX.audio.clip = pSFX[Index];
			ptrSFX.audio.Play();
		}
	}

	public void PlayMusic(int Index)
	{
		if (pMusic[Index] != null)
		{
			ptrBackground.audio.Stop();
			ptrBackground.audio.clip = pMusic[Index];
			ptrBackground.audio.Play();
		}
	}

	public void FadeMusic(Fade Dir)
	{
		pFadeDir = Dir;
	}

	public void SetMusicVolume(float Vol)
	{
		ptrBackground.audio.volume = Vol;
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
			ptrBackground.audio.volume = ptrBackground.audio.volume + pFadeSpeed;
			if (ptrBackground.audio.volume > 1f)
			{
				pFadeDir = Fade.None;
				ptrBackground.audio.volume = 1f;
			}
			break;
		case Fade.Out:
			ptrBackground.audio.volume = ptrBackground.audio.volume - pFadeSpeed;
			if (ptrBackground.audio.volume < 0f)
			{
				pFadeDir = Fade.None;
				ptrBackground.audio.volume = 0f;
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
