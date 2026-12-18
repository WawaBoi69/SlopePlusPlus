using System;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

public class GraphicsSettings : MonoBehaviour
{
	public Text FullScreenTxt;

	public Text Resolution;

	public Text AspectRatio;

	public Text Quality;

	public Text ShowTriggers;

	public Text SaveAuto;

	private string[] qualityLevels = new string[6] { "Very Low", "Low", "Medium", "High", "Very High", "Ultra" };

	private bool loaded;

	public void ToggleFullScreen(Text input)
	{
		Screen.fullScreen = input.text == "L";
	}

	public void ToggleAutoSave(Text input)
	{
		PlayerPrefs.SetInt("SaveAuto", (!(input.text == "L")) ? 1 : (-1));
	}

	public void ToggleResolution()
	{
		if (Application.platform != RuntimePlatform.WebGLPlayer)
		{
			int num = int.Parse(Regex.Replace(Resolution.text, "[a-zA-Z]", string.Empty));
			string[] array = AspectRatio.text.Split(':');
			Screen.SetResolution(num * int.Parse(array[0]) / int.Parse(array[1]), num, FullScreenTxt.text == "L");
		}
	}

	public void ToggleQuality(Text input)
	{
		QualitySettings.SetQualityLevel(Array.IndexOf(qualityLevels, input.text));
	}

	private void Start()
	{
		LoadSettings();
	}

	public void SaveSettings()
	{
		if (loaded)
		{
			PlayerPrefs.SetString("PREFS-FULLSCREEN", FullScreenTxt.text);
			PlayerPrefs.SetString("PREFS-RESOLUTION", Resolution.text);
			PlayerPrefs.SetString("PREFS-QUALITY", Quality.text);
			PlayerPrefs.SetString("PREFS-ASPECTRATIO", AspectRatio.text);
		}
	}

	private void LoadSettings()
	{
		FullScreenTxt.text = PlayerPrefs.GetString("PREFS-FULLSCREEN");
		Screen.fullScreen = FullScreenTxt.text == "L";
		Resolution.text = PlayerPrefs.GetString("PREFS-RESOLUTION", "1080p");
		AspectRatio.text = PlayerPrefs.GetString("PREFS-ASPECTRATIO", "16:9");
		ToggleResolution();
		Quality.text = PlayerPrefs.GetString("PREFS-QUALITY", "High");
		QualitySettings.SetQualityLevel(Array.IndexOf(qualityLevels, Quality.text));
		if (PlayerPrefs.GetInt("SaveAuto", 1) == -1)
		{
			SaveAuto.text = "L";
		}
		else
		{
			SaveAuto.text = " ";
		}
		loaded = true;
	}
}
