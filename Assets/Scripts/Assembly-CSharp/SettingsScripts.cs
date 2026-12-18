using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.UI;

public class SettingsScripts : MonoBehaviour
{
	[Header("References Effected by Settings")]
	public InputHandler inputHandler;

	public AudioSource AudioController;

	[Header("Inputs")]
	public Slider VolumeSlider;

	public InputField SensInput;

	public InputField TimestepInput;

	private FsmInt fsmHighScoreInt;

	private bool isInitialized;

	private void Awake()
	{
		LoadSettings();
		VolumeSlider.value = PlayerPrefs.GetFloat("data.volume", 1f);
		AudioController.volume = PlayerPrefs.GetFloat("data.volume", 1f);
		SensInput.text = PlayerPrefs.GetFloat("data.sensitivity", 1f).ToString();
		inputHandler.sens = PlayerPrefs.GetFloat("data.sensitivity", 1f);
		TimestepInput.text = PlayerPrefs.GetFloat("data.timestep", 50f).ToString();
		Time.fixedDeltaTime = 1f / PlayerPrefs.GetFloat("data.timestep", 50f);
		isInitialized = true;
	}

	public void ValueChangeCheck()
	{
		if (isInitialized)
		{
			PlayerPrefs.SetFloat("data.volume", VolumeSlider.value);
			AudioController.volume = VolumeSlider.value;
			float result;
			if (float.TryParse(SensInput.text, out result))
			{
				inputHandler.sens = result;
				PlayerPrefs.SetFloat("data.sensitivity", result);
			}
			float result2;
			if (float.TryParse(TimestepInput.text, out result2))
			{
				Time.fixedDeltaTime = 1f / result2;
				PlayerPrefs.SetFloat("data.timestep", result2);
			}
			PlayerPrefs.Save();
		}
	}

	public void LoadSettings()
	{
		FsmVariables.GlobalVariables.GetFsmInt("HighScoreVar").Value = 0;
	}

	public void SaveSettings()
	{
	}

	public static void SaveHighScore(int newScore)
	{
	}
}
