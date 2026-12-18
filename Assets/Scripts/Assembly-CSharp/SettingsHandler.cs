using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsHandler : MonoBehaviour
{
	private Color EnabledHighlight = new Color(255f, 255f, 255f);

	private Color DisabledHighlight = new Color(0f, 0f, 0f);

	[Header("Tabs")]
	public Button Graphics;

	public Button UI;

	public Button Physics;

	public Button NS;

	private Dictionary<string, string[]> ToggleArrays = new Dictionary<string, string[]>
	{
		{
			"Resolution",
			new string[7] { "240p", "360p", "480p", "720p", "1080p", "1440p", "2160p" }
		},
		{
			"AspectRatio",
			new string[2] { "4:3", "16:9" }
		},
		{
			"QualityLevel",
			new string[6] { "Very Low", "Low", "Medium", "High", "Very High", "Ultra" }
		},
		{
			"QuickResetTime",
			new string[5] { "Off", "0", "0.5", "1", "2" }
		},
		{
			"Category",
			new string[3] { "Normal", "Seeded", "Custom" }
		}
	};

	public void SwitchToTab(Transform tab)
	{
		ColorBlock colors = Graphics.colors;
		colors.normalColor = DisabledHighlight;
		if (!(tab.GetComponent<Button>().colors != colors))
		{
			for (int i = 0; i < tab.parent.childCount; i++)
			{
				Button component = tab.parent.GetChild(i).GetComponent<Button>();
				component.colors = colors;
				component.transform.GetChild(1).gameObject.SetActive(false);
			}
			colors.normalColor = EnabledHighlight;
			tab.GetComponent<Button>().colors = colors;
			tab.GetChild(1).gameObject.SetActive(true);
		}
	}

	public void ToggleCheck(Text check)
	{
		check.text = ((!(check.text == "L")) ? "L" : string.Empty);
	}

	public void ToggleOptions(Text opt)
	{
		string[] array = ToggleArrays[opt.transform.parent.parent.name];
		int num = Array.IndexOf(array, opt.text);
		num = (num + 1) % array.Length;
		opt.text = array[num];
	}

	public void ToggleVisibility(GameObject obj)
	{
		obj.SetActive(!obj.active);
	}
}
