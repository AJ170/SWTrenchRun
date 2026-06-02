using Boo.Lang;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityScript.Lang;

[Serializable]
public class SoundEngine : MonoBehaviour
{
	[Serializable]
	[CompilerGenerated]
	internal sealed class playImOnTheLeader_0024272 : GenericGenerator<object>
	{
		internal SoundEngine _0024self_1209;

		public playImOnTheLeader_0024272(SoundEngine self_)
		{
			_0024self_1209 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1209);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class playWeDidIt_0024274 : GenericGenerator<object>
	{
		internal SoundEngine _0024self_1229;

		public playWeDidIt_0024274(SoundEngine self_)
		{
			_0024self_1229 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1229);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class playGunsStopped_0024291 : GenericGenerator<object>
	{
		internal SoundEngine _0024self_1244;

		public playGunsStopped_0024291(SoundEngine self_)
		{
			_0024self_1244 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1244);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class playTheForceIsStrongWithThisOne_0024307 : GenericGenerator<object>
	{
		internal SoundEngine _0024self_1214;

		public playTheForceIsStrongWithThisOne_0024307(SoundEngine self_)
		{
			_0024self_1214 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1214);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class playIHaveYouNow_0024311 : GenericGenerator<object>
	{
		internal SoundEngine _0024self_1219;

		public playIHaveYouNow_0024311(SoundEngine self_)
		{
			_0024self_1219 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1219);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class playLetsBlowThisThing_0024312 : GenericGenerator<object>
	{
		internal SoundEngine _0024self_1234;

		public playLetsBlowThisThing_0024312(SoundEngine self_)
		{
			_0024self_1234 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1234);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class playDontGetCocky_0024337 : GenericGenerator<object>
	{
		internal SoundEngine _0024self_1224;

		public playDontGetCocky_0024337(SoundEngine self_)
		{
			_0024self_1224 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1224);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class loadObiWanVO_0024371 : GenericGenerator<object>
	{
		internal SoundEngine _0024self_1163;

		public loadObiWanVO_0024371(SoundEngine self_)
		{
			_0024self_1163 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1163);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class playYouInKid_0024372 : GenericGenerator<object>
	{
		internal SoundEngine _0024self_1239;

		public playYouInKid_0024372(SoundEngine self_)
		{
			_0024self_1239 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1239);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class playCameFromBehind_0024407 : GenericGenerator<object>
	{
		internal SoundEngine _0024self_1249;

		public playCameFromBehind_0024407(SoundEngine self_)
		{
			_0024self_1249 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024self_1249);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class loadExhaustPortMusic_0024410 : GenericGenerator<object>
	{
		internal string _0024path1178;

		internal SoundEngine _0024self_1179;

		public loadExhaustPortMusic_0024410(string path, SoundEngine self_)
		{
			_0024path1178 = path;
			_0024self_1179 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024path1178, _0024self_1179);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class fadeIn_0024411 : GenericGenerator<WaitForSeconds>
	{
		internal SourceAudio _0024music1192;

		internal SoundEngine _0024self_1193;

		public fadeIn_0024411(SourceAudio music, SoundEngine self_)
		{
			_0024music1192 = music;
			_0024self_1193 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024music1192, _0024self_1193);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class playOneSong_0024412 : GenericGenerator<object>
	{
		internal string _0024path1169;

		internal SoundEngine _0024self_1170;

		public playOneSong_0024412(string path, SoundEngine self_)
		{
			_0024path1169 = path;
			_0024self_1170 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024path1169, _0024self_1170);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class monitorMusicVolume_0024413 : GenericGenerator<WaitForSeconds>
	{
		internal SourceAudio _0024music1172;

		public monitorMusicVolume_0024413(SourceAudio music)
		{
			_0024music1172 = music;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024music1172);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class fadeOut_0024414 : GenericGenerator<WaitForSeconds>
	{
		internal SourceAudio _0024music1197;

		public fadeOut_0024414(SourceAudio music)
		{
			_0024music1197 = music;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024music1197);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class handleFadeOut_0024415 : GenericGenerator<WaitForSeconds>
	{
		internal SourceAudio _0024music1182;

		internal SoundEngine _0024self_1183;

		public handleFadeOut_0024415(SourceAudio music, SoundEngine self_)
		{
			_0024music1182 = music;
			_0024self_1183 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024music1182, _0024self_1183);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class handleEnd_0024416 : GenericGenerator<WaitForSeconds>
	{
		internal SourceAudio _0024music1186;

		internal SoundEngine _0024self_1187;

		public handleEnd_0024416(SourceAudio music, SoundEngine self_)
		{
			_0024music1186 = music;
			_0024self_1187 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024music1186, _0024self_1187);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class fadeOutEngines_0024417 : GenericGenerator<WaitForSeconds>
	{
		internal SoundEngine _0024self_1189;

		public fadeOutEngines_0024417(SoundEngine self_)
		{
			_0024self_1189 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1189);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class monitorMusic_0024418 : GenericGenerator<WaitForSeconds>
	{
		internal SoundEngine _0024self_1195;

		public monitorMusic_0024418(SoundEngine self_)
		{
			_0024self_1195 = self_;
		}

		public override IEnumerator<WaitForSeconds> GetEnumerator()
		{
			return new _0024(_0024self_1195);
		}
	}

	[Serializable]
	[CompilerGenerated]
	internal sealed class playVO_0024419 : GenericGenerator<object>
	{
		internal string _0024soundName1203;

		internal SoundEngine _0024self_1204;

		public playVO_0024419(string soundName, SoundEngine self_)
		{
			_0024soundName1203 = soundName;
			_0024self_1204 = self_;
		}

		public override IEnumerator<object> GetEnumerator()
		{
			return new _0024(_0024soundName1203, _0024self_1204);
		}
	}

	private static SoundEngine instance;

	public static bool isMuted = false;

	public static bool isMusicMuted = false;

	public static UnityScript.Lang.Array PLAYLIST_CURRENT;

	public float maxMusicVolume;

	public AudioSource xwingEngines;

	public AudioSource xwingFire_0;

	public AudioSource tieFire_0;

	public AudioSource tieExplosion_1;

	public AudioSource xwingExplosion_0;

	public AudioSource heartBeat;

	public AudioSource protonTorpedoes;

	public AudioSource xwingShieldFlak;

	public AudioSource tieEngines;

	public AudioSource falconFire;

	public AudioSource ywingFire;

	public AudioSource falconSingleShot;

	private PlayList currentPlayList;

	private PlayList dogFightPlayList;

	private PlayList cannonsPlayList;

	private PlayList obstaclesPlayList;

	private PlayList darthVaderPlayList;

	private PlayList exhaustPortPlayList;

	private PlayList trenchRunArcadePlayList;

	private SourceAudio currentMusic;

	private SourceAudio exhaustPortMusic;

	private SourceAudio xwingFireLoop;

	private SourceAudio xwingFireEnd;

	private int currentTrack;

	private AudioSource fadeToMusic;

	private bool isPlayListChanged;

	private XWingFlightControls xfc;

	private string musicPath;

	private string voPath;

	private string sfxPath;

	private SourceAudio obiWanVO;

	public static float audioSpeed = 1f;

	private SourceAudio voSound;

	private SourceAudio darthSound;

	private SourceAudio hanSoloSound;

	private SourceAudio ywingPilotSound;

	public SoundEngine()
	{
		maxMusicVolume = 0.5f;
		currentPlayList = new PlayList();
		dogFightPlayList = new PlayList();
		cannonsPlayList = new PlayList();
		obstaclesPlayList = new PlayList();
		darthVaderPlayList = new PlayList();
		exhaustPortPlayList = new PlayList();
		trenchRunArcadePlayList = new PlayList();
		currentTrack = 0;
		isPlayListChanged = false;
		musicPath = "Music/";
		voPath = "VOs/";
		sfxPath = "sfx/";
	}

	public static SoundEngine getInstance()
	{
		if (!instance)
		{
			instance = (SoundEngine)UnityEngine.Object.FindObjectOfType(typeof(SoundEngine));
			if (!instance)
			{
				UnityEngine.Debug.LogError("There needs to be one active SoundEngine script on a GameObject in your scene.");
			}
		}
		return instance;
	}

	public static void setMute(bool muted)
	{
		isMuted = muted;
	}

	public static void setMusicMute(bool muted)
	{
		isMusicMuted = muted;
	}

	public void Start()
	{
	}

	public void init()
	{
		xfc = XWingFlightControls.getInstance();
		if (ShipModes.shipMode == ShipModes.SHIP_TIE_FIGHTER || ShipModes.shipMode == ShipModes.SHIP_DARTH_TIE)
		{
			xwingEngines = tieEngines;
		}
	}

	private void createPlayLists()
	{
		dogFightPlayList.addTrack(new SourceAudio(musicPath + "XWingsAttackIntro", audioIsIntro: true, loopWhenPlayed: false, doFadeIn: true, doFadeOut: false));
		dogFightPlayList.addTrack(new SourceAudio(musicPath + "XWingsAttack", audioIsIntro: false, loopWhenPlayed: false, doFadeIn: true, doFadeOut: true));
		dogFightPlayList.addTrack(new SourceAudio(musicPath + "DarthVader_0", audioIsIntro: false, loopWhenPlayed: false, doFadeIn: true, doFadeOut: true));
		cannonsPlayList.addTrack(new SourceAudio(musicPath + "Hero_0", audioIsIntro: false, loopWhenPlayed: false, doFadeIn: true, doFadeOut: true));
		cannonsPlayList.addTrack(new SourceAudio(musicPath + "XWingsAttack", audioIsIntro: false, loopWhenPlayed: false, doFadeIn: true, doFadeOut: true));
		obstaclesPlayList.addTrack(new SourceAudio(musicPath + "Hero_0", audioIsIntro: false, loopWhenPlayed: false, doFadeIn: true, doFadeOut: true));
		obstaclesPlayList.addTrack(new SourceAudio(musicPath + "XWingsAttack", audioIsIntro: false, loopWhenPlayed: false, doFadeIn: true, doFadeOut: true));
		darthVaderPlayList.addTrack(new SourceAudio(musicPath + "DarthVader_0", audioIsIntro: false, loopWhenPlayed: false, doFadeIn: true, doFadeOut: true));
		darthVaderPlayList.addTrack(new SourceAudio(musicPath + "XWingsAttack", audioIsIntro: false, loopWhenPlayed: false, doFadeIn: true, doFadeOut: true));
		exhaustPortPlayList.loopAfterComplete = false;
		exhaustPortPlayList.addTrack(new SourceAudio(musicPath + "BenKenobiBGMusic", audioIsIntro: true, loopWhenPlayed: false, doFadeIn: false, doFadeOut: false));
		exhaustPortPlayList.addTrack(new SourceAudio(musicPath + "ExhaustPort_complete", audioIsIntro: false, loopWhenPlayed: false, doFadeIn: false, doFadeOut: false));
		trenchRunArcadePlayList.addTrack(new SourceAudio(musicPath + "XWingsAttackIntro", audioIsIntro: true, loopWhenPlayed: false, doFadeIn: false, doFadeOut: false));
		trenchRunArcadePlayList.addTrack(new SourceAudio(musicPath + "XWingsAttack", audioIsIntro: false, loopWhenPlayed: false, doFadeIn: true, doFadeOut: true));
		trenchRunArcadePlayList.addTrack(new SourceAudio(musicPath + "DarthVader_0", audioIsIntro: false, loopWhenPlayed: false, doFadeIn: true, doFadeOut: true));
		trenchRunArcadePlayList.addTrack(new SourceAudio(musicPath + "Hero_0", audioIsIntro: false, loopWhenPlayed: false, doFadeIn: true, doFadeOut: true));
	}

	public void setPlayList()
	{
		int currentLevel = GameLevels.currentLevel;
		if (currentLevel == GameLevels.DOG_FIGHT)
		{
			currentPlayList = dogFightPlayList;
		}
		else if (currentLevel == GameLevels.CANNONS)
		{
			currentPlayList = cannonsPlayList;
		}
		else if (currentLevel == GameLevels.OBSTACLES)
		{
			currentPlayList = obstaclesPlayList;
		}
		else if (currentLevel == GameLevels.DARTH_VADER_CHASE)
		{
			currentPlayList = darthVaderPlayList;
		}
		else if (currentLevel == GameLevels.EXHAUST_PORT)
		{
			currentPlayList = exhaustPortPlayList;
		}
		else if (currentLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			currentPlayList = dogFightPlayList;
		}
		else if (currentLevel == GameLevels.TRENCH_RUN_ARCADE)
		{
			currentPlayList = trenchRunArcadePlayList;
		}
	}

	public void stateChange(int previous, int current)
	{
	}

	public void pauseSound(bool value)
	{
		if (isMusicMuted && isMuted)
		{
			return;
		}
		if (value)
		{
			if (!isMusicMuted)
			{
				if (exhaustPortMusic != null && exhaustPortMusic.gameObject.GetComponent<AudioSource>().isPlaying)
				{
					exhaustPortMusic.gameObject.GetComponent<AudioSource>().Pause();
					exhaustPortMusic.isPaused = true;
				}
				else if (currentMusic.gameObject.GetComponent<AudioSource>().isPlaying)
				{
					currentMusic.gameObject.GetComponent<AudioSource>().Pause();
					currentMusic.isPaused = true;
				}
			}
			if (obiWanVO != null && obiWanVO.gameObject.GetComponent<AudioSource>().isPlaying)
			{
				obiWanVO.gameObject.GetComponent<AudioSource>().Pause();
				obiWanVO.isPaused = true;
			}
			if (!isMuted)
			{
				stopXwingEngines();
			}
			if (GameLevels.currentLevel != GameLevels.EXHAUST_PORT)
			{
				AudioListener.volume = 0f;
			}
			return;
		}
		if (GameLevels.currentLevel != GameLevels.EXHAUST_PORT)
		{
			AudioListener.volume = 1f;
		}
		if (!isMusicMuted)
		{
			if (exhaustPortMusic != null && exhaustPortMusic.isPaused)
			{
				exhaustPortMusic.gameObject.GetComponent<AudioSource>().Play();
				exhaustPortMusic.isPaused = false;
			}
			else
			{
				currentMusic.gameObject.GetComponent<AudioSource>().Play();
				currentMusic.isPaused = false;
			}
		}
		if (obiWanVO != null && obiWanVO.isPaused)
		{
			obiWanVO.gameObject.GetComponent<AudioSource>().Play();
			obiWanVO.isPaused = false;
		}
		if (!isMuted)
		{
			playXwingEngines();
		}
	}

	private bool canPlayMusic()
	{
		if (GameEngine.GAME_STATE == GameEngine.GAME_STATE_GAME_OVER)
		{
			return false;
		}
		return true;
	}

	public IEnumerator loadObiWanVO()
	{
		return new loadObiWanVO_0024371(this).GetEnumerator();
	}

	public void startMusic()
	{
		if (isMusicMuted)
		{
			return;
		}
		string empty = string.Empty;
		string empty2 = string.Empty;
		if (GameLevels.currentLevel == GameLevels.ESCAPE)
		{
			empty = "TheEscape_loop";
		}
		else if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE)
		{
			empty = "XWingsAttack_complete_stereo";
		}
		else
		{
			empty = "DarthVader_master_stereo";
			if (GameLevels.currentLevel > GameLevels.DOG_FIGHT && GameLevels.currentLevel <= GameLevels.EXHAUST_PORT)
			{
				empty2 = "ExhaustPort_bandStrikesONLY";
				StartCoroutine(loadExhaustPortMusic(empty2));
				StartCoroutine(loadObiWanVO());
			}
		}
		UnityEngine.Debug.Log("\t\t\tSOUND ENGINE - PLAY ONE SONG: " + empty);
		StartCoroutine(playOneSong(empty));
	}

	public IEnumerator playOneSong(string path)
	{
		return new playOneSong_0024412(path, this).GetEnumerator();
	}

	private IEnumerator monitorMusicVolume(SourceAudio music)
	{
		return new monitorMusicVolume_0024413(music).GetEnumerator();
	}

	public IEnumerator loadExhaustPortMusic(string path)
	{
		return new loadExhaustPortMusic_0024410(path, this).GetEnumerator();
	}

	public void playExhaustPortMusic()
	{
		if (!isMuted)
		{
			UnityEngine.Debug.Log("---------------------- PLAY EXHAUST PORT MUSIC");
			if (!isMusicMuted && currentMusic != null)
			{
				StartCoroutine(fadeOut(currentMusic));
			}
			if (exhaustPortMusic != null && !isMusicMuted)
			{
				exhaustPortMusic.gameObject.GetComponent<AudioSource>().Play();
				exhaustPortMusic.isPaused = false;
			}
			if (obiWanVO != null)
			{
				obiWanVO.gameObject.GetComponent<AudioSource>().Play();
				obiWanVO.isPaused = false;
			}
		}
	}

	public void startMusic_original()
	{
		if (!isMuted)
		{
			currentTrack = -1;
			playNextSong();
		}
	}

	private int getNextTrackIndex()
	{
		currentTrack = checked((currentTrack != currentPlayList.songList.length - 1) ? (currentTrack + 1) : 0);
		return currentTrack;
	}

	public void playNextSong()
	{
		getNextTrackIndex();
		currentMusic = currentPlayList.getTrack(currentTrack);
		getMusic(currentMusic);
	}

	public void getMusic(SourceAudio music)
	{
	}

	public void playMusic(SourceAudio music)
	{
		UnityEngine.Debug.Log("\t\t\tPLAY MUSIC: " + music.path + ", currentTrack: " + currentTrack);
		if (music.doFadeIn)
		{
			StartCoroutine(fadeIn(music));
		}
		else
		{
			currentMusic.gameObject.GetComponent<AudioSource>().volume = maxMusicVolume;
			currentMusic.gameObject.GetComponent<AudioSource>().Play();
		}
		if (music.doFadeOut)
		{
			StartCoroutine(handleFadeOut(music));
		}
		else
		{
			StartCoroutine(handleEnd(music));
		}
	}

	private IEnumerator handleFadeOut(SourceAudio music)
	{
		return new handleFadeOut_0024415(music, this).GetEnumerator();
	}

	private IEnumerator handleEnd(SourceAudio music)
	{
		return new handleEnd_0024416(music, this).GetEnumerator();
	}

	public void checkForNextSong()
	{
		if (currentTrack == checked(currentPlayList.songList.length - 1))
		{
			if (currentPlayList.loopAfterComplete)
			{
				playNextSong();
			}
		}
		else
		{
			playNextSong();
		}
	}

	public void setAudioSpeed(float speed)
	{
		if (!isMuted)
		{
			audioSpeed = speed;
			heartBeat.pitch = audioSpeed;
			xwingFire_0.pitch = audioSpeed;
			xwingEngines.pitch = audioSpeed;
			ywingFire.pitch = audioSpeed;
			falconFire.pitch = audioSpeed;
			falconSingleShot.pitch = audioSpeed;
			tieExplosion_1.pitch = audioSpeed;
			tieFire_0.pitch = audioSpeed;
			if (GameLevels.currentLevel == GameLevels.DOG_FIGHT || GameLevels.currentLevel == GameLevels.DOG_FIGHT_ARCADE || GameLevels.currentLevel == GameLevels.ESCAPE)
			{
				TieFlightManager.getInstance().updateTieSoundPitch();
			}
		}
	}

	public void fadeMusicOut()
	{
		UnityEngine.Debug.Log("-------------FADE MUSIC OUT");
		if (!isMuted)
		{
			StartCoroutine(fadeOutEngines());
			bool flag = false;
			if (currentMusic != null && currentMusic.gameObject.GetComponent<AudioSource>().isPlaying)
			{
				StartCoroutine(fadeOut(currentMusic));
			}
			else if (exhaustPortMusic != null && exhaustPortMusic.gameObject.GetComponent<AudioSource>().isPlaying)
			{
				StartCoroutine(fadeOut(exhaustPortMusic));
			}
		}
	}

	public IEnumerator fadeOutEngines()
	{
		return new fadeOutEngines_0024417(this).GetEnumerator();
	}

	public IEnumerator fadeIn(SourceAudio music)
	{
		return new fadeIn_0024411(music, this).GetEnumerator();
	}

	private IEnumerator monitorMusic()
	{
		return new monitorMusic_0024418(this).GetEnumerator();
	}

	public IEnumerator fadeOut(SourceAudio music)
	{
		return new fadeOut_0024414(music).GetEnumerator();
	}

	public void stopXwingEngines()
	{
		if (!isMuted && xwingEngines.isPlaying)
		{
			xwingEngines.Stop();
		}
	}

	public void playXwingEngines()
	{
		if (!isMuted)
		{
			xwingEngines.loop = true;
			xwingEngines.Play();
		}
	}

	public void playProtonTorpedoes()
	{
		if (!isMuted)
		{
			protonTorpedoes.PlayOneShot(protonTorpedoes.clip);
		}
	}

	public void playHeartBeat()
	{
		if (!isMuted)
		{
			heartBeat.Play();
		}
	}

	public void stopHeartBeat()
	{
		if (!isMuted)
		{
			heartBeat.Stop();
		}
	}

	public void playXwingExplosion()
	{
		if (!isMuted)
		{
			xwingExplosion_0.loop = false;
			xwingExplosion_0.Play();
			xwingExplosion_0.loop = false;
		}
	}

	public void playEnemyFightersHeadedYourWay()
	{
		if (!isMuted && (GameLevels.currentLevel != GameLevels.DOG_FIGHT_ARCADE || (ShipModes.shipMode != ShipModes.SHIP_DARTH_TIE && ShipModes.shipMode != ShipModes.SHIP_TIE_FIGHTER)))
		{
			StartCoroutine(playVO("anh_squad_leaders_weve_picked_up_a_new_group"));
		}
	}

	public void playR2D2Yeow()
	{
		if (!(LaserManager.MODE != LaserManager.MODE_XWING_LASERS) && !isMuted)
		{
			StartCoroutine(playVO(voPath + "R2D2 Yeow"));
		}
	}

	private IEnumerator playVO(string soundName)
	{
		return new playVO_0024419(soundName, this).GetEnumerator();
	}

	public IEnumerator playImOnTheLeader()
	{
		return new playImOnTheLeader_0024272(this).GetEnumerator();
	}

	public IEnumerator playTheForceIsStrongWithThisOne()
	{
		return new playTheForceIsStrongWithThisOne_0024307(this).GetEnumerator();
	}

	public IEnumerator playIHaveYouNow()
	{
		return new playIHaveYouNow_0024311(this).GetEnumerator();
	}

	public IEnumerator playDontGetCocky()
	{
		return new playDontGetCocky_0024337(this).GetEnumerator();
	}

	public IEnumerator playWeDidIt()
	{
		return new playWeDidIt_0024274(this).GetEnumerator();
	}

	public IEnumerator playLetsBlowThisThing()
	{
		return new playLetsBlowThisThing_0024312(this).GetEnumerator();
	}

	public IEnumerator playYouInKid()
	{
		return new playYouInKid_0024372(this).GetEnumerator();
	}

	public IEnumerator playGunsStopped()
	{
		return new playGunsStopped_0024291(this).GetEnumerator();
	}

	public IEnumerator playCameFromBehind()
	{
		return new playCameFromBehind_0024407(this).GetEnumerator();
	}

	public void playXwingLaserFire(int currentLaser)
	{
		if (isMuted)
		{
			return;
		}
		if (!xwingEngines.isPlaying)
		{
			playXwingEngines();
		}
		if (ShipModes.shipMode == ShipModes.SHIP_TIE_FIGHTER || ShipModes.shipMode == ShipModes.SHIP_DARTH_TIE)
		{
			tieFire_0.Stop();
			tieFire_0.Play();
		}
		else if ((ShipModes.shipMode == ShipModes.SHIP_FALCON && xfc.turretMode) || (ShipModes.shipMode == ShipModes.SHIP_XWING_FALCON && xfc.turretMode))
		{
			falconSingleShot.Stop();
			falconSingleShot.Play();
		}
		else if (ShipModes.shipMode == ShipModes.SHIP_XWING || (ShipModes.shipMode == ShipModes.SHIP_FALCON && !xfc.turretMode) || (ShipModes.shipMode == ShipModes.SHIP_XWING_FALCON && !xfc.turretMode))
		{
			if (ShipModes.shipMode == ShipModes.SHIP_FALCON)
			{
				xwingFire_0.Stop();
				xwingFire_0.pitch = 0.85f;
				xwingFire_0.Play();
			}
			else
			{
				xwingFire_0.Stop();
				xwingFire_0.Play();
			}
		}
		else if (ShipModes.shipMode == ShipModes.SHIP_YWING)
		{
			ywingFire.Stop();
			ywingFire.Play();
		}
	}

	public void playXwingLaserFireEnding()
	{
		if (!isMuted)
		{
			xwingFire_0.PlayOneShot(xwingFire_0.clip);
		}
	}

	public void playTieExplosion()
	{
		if (!isMuted)
		{
			tieExplosion_1.Play();
		}
	}

	public void playTieLaserFire()
	{
		if (!isMuted)
		{
			tieFire_0.Play();
		}
	}

	public void playXwingShieldFlak()
	{
		if (!isMuted)
		{
			xwingShieldFlak.loop = false;
			xwingShieldFlak.Play();
		}
	}

	public void Main()
	{
	}
}
