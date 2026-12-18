using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using System.Collections.Generic;
using System.IO;

public class UISettings : MonoBehaviour
{
	public AudioSource AudioController;

	public Text SongDisplay;

	public Slider VolumeSlider;

	public GameObject Controls;

	public GameObject Input;

	public GUIText Score;

	public Text HiddenScore;

	public Text Splits;

	public GameObject VelocityDisplayLabel;

	public GameObject TimerDisplayLabel;

	public GameObject SplitsDisplayLabel;

	private string[] songs = new string[6] { "Main Theme (Extended)", "Main Theme", "Nitrogen", "This Song Stops When You Vert Slowdown", "The Last Prophecy", "Slope 2.0 Theme" };

	public AudioClip[] clips = new AudioClip[6];

	private int currentSong;

		private List<string> songNames;

	private List<AudioClip> songClips;

	private List<string> songPaths;

	private int builtInCount;

	private string songFolder;

	public Text Tutorial;

	public Text ShowScore;

	public Text SpeedrunTimer;

	public Text VelocityDisplay;

	public Text InputDisplay;
	public Text AltSongCheck;

	private bool loaded;

	public void ToggleTutorial(Text input)
	{
		Controls.GetComponent<GUIText>().text = ((!(input.text == "L")) ? string.Empty : "steer with arrow keys or a/d");
	}

	public void ToggleScore(Text input)
	{
		Score.enabled = input.text == "L";
	}

	public void ToggleInput(Text input)
	{
		Input.SetActive(input.text == "L");
	}

	private void Start()
	{
		songNames = new List<string>(songs);
		songClips = new List<AudioClip>(clips);
		songPaths = new List<string>();
		builtInCount = songs.Length;
		for (int i = 0; i < builtInCount; i++)
		{
			songPaths.Add(null);
		}

		songFolder = Path.Combine(Application.persistentDataPath, "Songs");
		Directory.CreateDirectory(songFolder);
		string[] files = Directory.GetFiles(songFolder);
		System.Array.Sort(files);
		foreach (string f in files)
		{
			RegisterSong(f);
		}

		LoadSettings();
	}

	public void ChangeMusic(int direction)
	{
		int count = songNames.Count;
		SelectSong((currentSong + (direction == -1 ? -1 : 1) + count) % count);
	}

		private AudioType GetAudioType(string path)
	{
		switch (Path.GetExtension(path).ToLower())
		{
		case ".mp3":
			return AudioType.MPEG;
		case ".ogg":
			return AudioType.OGGVORBIS;
		case ".wav":
			return AudioType.WAV;
		}
		return AudioType.UNKNOWN;
	}

	// Adds a file to the list (or finds it if it's already there) and returns its index
	private int RegisterSong(string path)
	{
		if (GetAudioType(path) == AudioType.UNKNOWN)
		{
			return -1;
		}
		string name = Path.GetFileNameWithoutExtension(path);
		for (int i = builtInCount; i < songNames.Count; i++)
		{
			if (songNames[i] == name)
			{
				songPaths[i] = path;
				return i;
			}
		}
		songNames.Add(name);
		songClips.Add(null);
		songPaths.Add(path);
		return songNames.Count - 1;
	}

	private void SelectSong(int i)
	{
				Debug.Log("SelectSong " + i + " '" + songNames[i] + "' loaded=" + (songClips[i] != null) + " path=" + songPaths[i]);
		currentSong = i;
		SongDisplay.text = songNames[i];
		if (recorder.singleton != null)
		{
			// replays only know the built-in songs, so custom ones are saved as the first song
			recorder.singleton.musicIndex = (i < builtInCount) ? i : 0;
		}
		if (songClips[i] != null)
		{
			AudioController.clip = songClips[i];
			return;
		}
		StartCoroutine(LoadSong(i));
	}

	private IEnumerator LoadSong(int i)
	{
		string path = songPaths[i];
		SongDisplay.text = songNames[i] + " (loading...)";
		WWW www = new WWW(new System.Uri(path).AbsoluteUri);
		yield return www;

		AudioClip clip = null;
		if (string.IsNullOrEmpty(www.error))
		{
			clip = www.GetAudioClip(false, false, GetAudioType(path));
			while (clip != null && clip.loadState == AudioDataLoadState.Loading)
			{
				yield return null;
			}
		}
		www.Dispose();

		if (clip == null || clip.loadState == AudioDataLoadState.Failed)
		{
			if (currentSong == i)
			{
				SongDisplay.text = songNames[i] + " (can't play)";
			}
			yield break;
		}

				Debug.Log("Loaded clip '" + songNames[i] + "' length=" + clip.length + "s, AudioController=" + AudioController.name);
		clip.name = songNames[i];
		songClips[i] = clip;
		if (currentSong == i)
		{
			AudioController.clip = clip;
			SongDisplay.text = songNames[i];
		}
	}

	// Hook the "Add Song" button to this
	public void AddSong()
	{
		string path = directorySelector.get_audio_file();
		if (string.IsNullOrEmpty(path) || !File.Exists(path) || GetAudioType(path) == AudioType.UNKNOWN)
		{
			return;
		}

		string dest = Path.Combine(songFolder, Path.GetFileName(path));
		if (Path.GetFullPath(path) != Path.GetFullPath(dest))
		{
			File.Copy(path, dest, true);
		}

		int i = RegisterSong(dest);
		if (i >= 0)
		{
			songClips[i] = null; // reload, in case the file was replaced
			SelectSong(i);
			SaveSettings();
		}
	}

	// Hook a "Remove Song" button to this. It only works on custom songs
	public void RemoveSong()
	{
		if (currentSong < builtInCount)
		{
			return;
		}
		int i = currentSong;
		AudioClip old = songClips[i];
		try
		{
			File.Delete(songPaths[i]);
		}
		catch
		{
		}
		songNames.RemoveAt(i);
		songClips.RemoveAt(i);
		songPaths.RemoveAt(i);
		SelectSong(0);
		if (old != null)
		{
			Destroy(old);
		}
		SaveSettings();
	}

	// Optional: a button that opens the folder so people can drop songs in
	public void OpenSongFolder()
	{
		Application.OpenURL(new System.Uri(songFolder).AbsoluteUri);
	}

	public void ToggleAltSong()
	{
		AltSongCheck.text = (AltSongCheck.text == "L") ? string.Empty : "L";
		SaveSettings();
	}

	public void VolumeSlideChange()
	{
		AudioController.volume = VolumeSlider.value;
	}

	public void SaveSettings()
	{
		if (loaded)
		{
			PlayerPrefs.SetString("PREFS-TUTORIAL", Tutorial.text);
			PlayerPrefs.SetString("PREFS-SCORE", ShowScore.text);
			PlayerPrefs.SetString("PREFS-SPEEDRUNTIMER", SpeedrunTimer.text);
			PlayerPrefs.SetString("PREFS-SPLITS", Splits.text);
			PlayerPrefs.SetString("PREFS-VELOCITYDISPLAY", VelocityDisplay.text);
			PlayerPrefs.SetString("PREFS-INPUTDISPLAY", InputDisplay.text);
						PlayerPrefs.SetInt("PREFS-SONG", (currentSong < builtInCount) ? currentSong : 0);
						PlayerPrefs.SetString("PREFS-SONGFILE", (currentSong >= builtInCount) ? songNames[currentSong] : "");
			PlayerPrefs.SetFloat("PREFS-VOLUME", VolumeSlider.value);
			PlayerPrefs.SetString("PREFS-ALTMENUSONG", AltSongCheck.text);
		}
	}

	private void LoadSettings()
	{
		Tutorial.text = PlayerPrefs.GetString("PREFS-TUTORIAL", "L");
		Controls.GetComponent<GUIText>().text = ((!(Tutorial.text == "L")) ? string.Empty : "steer with arrow keys or a/d");
		ShowScore.text = PlayerPrefs.GetString("PREFS-SCORE", "L");
		Score.enabled = ShowScore.text == "L";
		SpeedrunTimer.text = PlayerPrefs.GetString("PREFS-SPEEDRUNTIMER");
		TimerDisplayLabel.SetActive(SpeedrunTimer.text == "L");
		Splits.text = PlayerPrefs.GetString("PREFS-SPLITS");
		SplitsDisplayLabel.SetActive(Splits.text == "L");
		VelocityDisplay.text = PlayerPrefs.GetString("PREFS-VELOCITYDISPLAY");
		VelocityDisplayLabel.SetActive(VelocityDisplay.text == "L");
		InputDisplay.text = PlayerPrefs.GetString("PREFS-INPUTDISPLAY");
		Input.SetActive(InputDisplay.text == "L");
		string savedFile = PlayerPrefs.GetString("PREFS-SONGFILE", "");
		int savedIndex = PlayerPrefs.GetInt("PREFS-SONG", 0);
		int found = songNames.IndexOf(savedFile);
		if (savedFile == "" || found < builtInCount)
		{
			found = (savedIndex < builtInCount) ? savedIndex : 0;
		}
		SelectSong(found);
		VolumeSlider.value = PlayerPrefs.GetFloat("PREFS-VOLUME", 1f);
		AudioController.volume = VolumeSlider.value;
		AltSongCheck.text = PlayerPrefs.GetString("PREFS-ALTMENUSONG", string.Empty);
		loaded = true;
	}
}
