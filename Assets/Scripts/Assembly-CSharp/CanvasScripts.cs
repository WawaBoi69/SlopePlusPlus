using HutongGames.PlayMaker;
using UnityEngine;

public class CanvasScripts : MonoBehaviour
{
	private FsmFloat settingsSensitivity;

	private FsmBool settingsSound;

	private const string SOUND_SETTINGS_COOCIE_NAME = "com.y8.Slope.soundSettings";

	private const string SENSITIVITY_SETTINGS_COOCIE_NAME = "com.y8.Slope.sensitivitySettings";

	private void Awake()
	{
		settingsSensitivity = FsmVariables.GlobalVariables.GetFsmFloat("MouseSensitivity");
		settingsSound = FsmVariables.GlobalVariables.GetFsmBool("SoundOn");
	}

	private void Update()
	{
	}

	public void LoadSettings()
	{
		float num = PlayerPrefs.GetFloat("com.y8.Slope.sensitivitySettings");
		if (num != 0f)
		{
			int num2 = PlayerPrefs.GetInt("com.y8.Slope.soundSettings");
			settingsSensitivity.Value = num;
			if (num2 == 1)
			{
				settingsSound.Value = true;
			}
			else
			{
				settingsSound.Value = false;
			}
		}
		else
		{
			SaveSettings();
		}
	}

	public void SaveSettings()
	{
		PlayerPrefs.SetFloat("com.y8.Slope.sensitivitySettings", settingsSensitivity.Value);
		if (settingsSound.Value)
		{
			PlayerPrefs.SetInt("com.y8.Slope.soundSettings", 1);
		}
		else
		{
			PlayerPrefs.SetInt("com.y8.Slope.soundSettings", 0);
		}
	}
}
