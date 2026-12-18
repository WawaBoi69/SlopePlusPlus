using UnityEngine;

public class replayAudioMan : MonoBehaviour
{
	public audioList audios;

	public AudioSource audioPlayer;

	private AudioClip previousMusic;

	public static replayAudioMan singleton;

	private void Start()
	{
		singleton = this;
	}

	public void resetMusicPlayer()
	{
		audioPlayer.pitch = 1f;
		audioPlayer.clip = previousMusic;
		audioPlayer.Stop();
	}

	public void setMusicId(int id)
	{
		previousMusic = audioPlayer.clip;
		if (id >= 0)
		{
			audioPlayer.clip = audios.songs[id];
		}
	}

	public void pauseMusic()
	{
	}

	public void startMusicAtTime(float t)
	{
	}

	public void setAudioSpeed(float f)
	{
	}
}
