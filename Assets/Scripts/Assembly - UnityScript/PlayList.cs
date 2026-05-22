using System;
using UnityScript.Lang;

[Serializable]
public class PlayList
{
	public bool hasIntro;

	public UnityScript.Lang.Array songList;

	public bool loopAfterComplete;

	public PlayList()
	{
		songList = new UnityScript.Lang.Array();
		loopAfterComplete = true;
	}

	public void addTrack(SourceAudio song)
	{
		songList.Push(song);
	}

	public SourceAudio getTrack(int index)
	{
		return songList[index] as SourceAudio;
	}

	public void Main()
	{
	}
}
