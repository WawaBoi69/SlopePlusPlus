using UnityEngine;
using UnityEngine.UI;

public class PhysicsSettings : MonoBehaviour
{
	public InputHandler inputHandler;

	public InputField SensInput;

	public InputField TimestepInput;

	public Text QuickResetInput;

	public Text ClipPatch;

	public MonoBehaviour ClipPatchScript;

	public MonoBehaviour DontGoThroughThings;

	public Text Angular;

	private bool loaded;

	private string sessionPfps = "";

	private string sessionSens = "";

	public void SetTimestep(Text input)
	{
		float result;
		if (floatParse.parse(TimestepInput.text, out result))
		{
			Time.fixedDeltaTime = 1f / result;
			sessionPfps = TimestepInput.text;
		}
		else
		{
			TimestepInput.text = sessionPfps;
		}
	}

	public void SetSens(Text input)
	{
		float result;
		if (floatParse.parse(SensInput.text, out result))
		{
			inputHandler.sens = result;
			sessionSens = SensInput.text;
		}
		else
		{
			SensInput.text = sessionSens;
		}
	}

	public void ToggleScript(MonoBehaviour input)
	{
		input.enabled = !input.enabled;
	}

	private void Start()
	{
		LoadSettings();
	}

	public void SaveSettings()
	{
		if (loaded)
		{
			float result = 0f;
			float result2;
			if (floatParse.parse(SensInput.text, out result2))
			{
				PlayerPrefs.SetFloat("PREFS-SENSITIVITY", result2);
			}
			float result3;
			if (floatParse.parse(TimestepInput.text, out result3))
			{
				PlayerPrefs.SetFloat("PREFS-PHYSICSFPS", result3);
			}
			PlayerPrefs.SetString("PREFS-ANGULAR", Angular.text);
			if (QuickResetInput.text == "Off")
			{
				PlayerPrefs.SetFloat("PREFS-QUICKRESET", -1f);
			}
			else if (floatParse.parse(QuickResetInput.text, out result))
			{
				PlayerPrefs.SetFloat("PREFS-QUICKRESET", result);
			}
		}
	}

	private void LoadSettings()
	{
		float sens = PlayerPrefs.GetFloat("PREFS-SENSITIVITY", 1f);
		SensInput.text = sens.ToString();
		inputHandler.sens = sens;
		sessionSens = SensInput.text;
		float num = PlayerPrefs.GetFloat("PREFS-PHYSICSFPS", 100f);
		TimestepInput.text = num.ToString();
		Time.fixedDeltaTime = 1f / num;
		sessionPfps = TimestepInput.text;
		Angular.text = PlayerPrefs.GetString("PREFS-ANGULAR");
		float num2 = PlayerPrefs.GetFloat("PREFS-QUICKRESET", -1f);
		if (num2 < 0f)
		{
			QuickResetInput.text = "Off";
		}
		else
		{
			QuickResetInput.text = num2.ToString();
		}
		loaded = true;
	}
}
