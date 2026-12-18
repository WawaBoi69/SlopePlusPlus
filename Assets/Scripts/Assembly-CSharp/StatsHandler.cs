using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class StatsHandler : MonoBehaviour
{
	public Transform StatsMenu;

	public Text SeededToggleText;

	public Text CustomToggleText;

	public Text CategoryLabel;

	[Space(10f)]
	public Text TimePlayed;

	public Text GamesPlayed;

	public Text BestScore;

	public Text TotalScore;

	public Text AllTimeAverage;

	public Text AverageOf50;

	public Text LongestRun;

	public Text AverageRun;

	public Text Fastest50;

	public Text Fastest100;

	public Text HighestSpeed;

	public Text AverageSpeed;

	private void Start()
	{
		UpdateStats();
	}

	public void ResetStats()
	{
		PlayerPrefs.DeleteKey("TimePlayed");
		PlayerPrefs.DeleteKey("Custom-TimePlayed");
		PlayerPrefs.DeleteKey("Seeded-TimePlayed");
		PlayerPrefs.DeleteKey("GamesPlayed");
		PlayerPrefs.DeleteKey("Custom-GamesPlayed");
		PlayerPrefs.DeleteKey("Seeded-GamesPlayed");
		PlayerPrefs.SetInt("data.pb", 0);
		PlayerPrefs.SetInt("Custom-data.pb", 0);
		PlayerPrefs.SetInt("Seeded-data.pb", 0);
		PlayerPrefs.DeleteKey("TotalScore");
		PlayerPrefs.DeleteKey("TotalScore");
		PlayerPrefs.DeleteKey("TotalScore");
		PlayerPrefs.DeleteKey("TotalScore");
		PlayerPrefs.DeleteKey("Custom-TotalScore");
		PlayerPrefs.DeleteKey("Seeded-TotalScore");
		PlayerPrefs.DeleteKey("AverageScore-SET");
		PlayerPrefs.DeleteKey("Custom-AverageScore-SET");
		PlayerPrefs.DeleteKey("Seeded-AverageScore-SET");
		PlayerPrefs.DeleteKey("AverageScore");
		PlayerPrefs.DeleteKey("Custom-AverageScore");
		PlayerPrefs.DeleteKey("Seeded-AverageScore");
		PlayerPrefs.DeleteKey("LongestRun");
		PlayerPrefs.DeleteKey("Custom-LongestRun");
		PlayerPrefs.DeleteKey("Seeded-LongestRun");
		PlayerPrefs.DeleteKey("AverageRun-SET");
		PlayerPrefs.DeleteKey("Custom-AverageRun-SET");
		PlayerPrefs.DeleteKey("Seeded-AverageRun-SET");
		PlayerPrefs.DeleteKey("AverageRun");
		PlayerPrefs.DeleteKey("Custom-AverageRun");
		PlayerPrefs.DeleteKey("Seeded-AverageRun");
		PlayerPrefs.DeleteKey("PlayerSplitsProgress");
		PlayerPrefs.DeleteKey("Custom-PlayerSplitsProgress");
		PlayerPrefs.DeleteKey("Seeded-PlayerSplitsProgress");
		PlayerPrefs.DeleteKey(Fastest50.gameObject.name);
		PlayerPrefs.DeleteKey("Custom-" + Fastest50.gameObject.name);
		PlayerPrefs.DeleteKey("Seeded-" + Fastest50.gameObject.name);
		PlayerPrefs.DeleteKey(Fastest100.gameObject.name);
		PlayerPrefs.DeleteKey("Custom-" + Fastest100.gameObject.name);
		PlayerPrefs.DeleteKey("Seeded-" + Fastest100.gameObject.name);
		PlayerPrefs.DeleteKey("HighestSpeed");
		PlayerPrefs.DeleteKey("Custom-HighestSpeed");
		PlayerPrefs.DeleteKey("Seeded-HighestSpeed");
		PlayerPrefs.DeleteKey("TotalDistance");
		PlayerPrefs.DeleteKey("Custom-TotalDistance");
		PlayerPrefs.DeleteKey("Seeded-TotalDistance");
	}

	public void UpdateStats()
	{
		string text = string.Empty;
		if (CategoryLabel.text == "Seeded")
		{
			text = "Seeded-";
		}
		if (CategoryLabel.text == "Custom")
		{
			text = "Custom-";
		}
		TimePlayed.text = "Time Played: " + Mathf.Round(PlayerPrefs.GetFloat(text + TimePlayed.gameObject.name, 0f) / 60f * 100f) / 100f + " minutes";
		GamesPlayed.text = "Games Played: " + PlayerPrefs.GetFloat(text + GamesPlayed.gameObject.name);
		BestScore.text = "Best Score: " + PlayerPrefs.GetInt(text + "data.pb", 0);
		TotalScore.text = "Total Score: " + PlayerPrefs.GetFloat(text + TotalScore.gameObject.name);
		AllTimeAverage.text = "All Time Average: " + (PlayerPrefs.GetFloat(text + TotalScore.gameObject.name, 0f) / PlayerPrefs.GetFloat(text + GamesPlayed.gameObject.name, 1f)).ToString("0.00");
		AverageOf50.text = "Average of 50: " + PlayerPrefs.GetFloat(text + AverageOf50.gameObject.name, 0f).ToString("0.00");
		LongestRun.text = "Longest Run: " + FormatTime(PlayerPrefs.GetFloat(text + LongestRun.gameObject.name, 0f));
		AverageRun.text = "Average Run: " + FormatTime(PlayerPrefs.GetFloat(text + AverageRun.gameObject.name, 0f));
		HighestSpeed.text = "Highest Speed: " + PlayerPrefs.GetFloat(text + HighestSpeed.gameObject.name, 0f).ToString("0.00");
		AverageSpeed.text = "Average Speed: " + (PlayerPrefs.GetFloat(text + "TotalDistance", 0f) / PlayerPrefs.GetFloat(text + TimePlayed.gameObject.name, 1f)).ToString("0.00");
		int num = PlayerPrefs.GetInt(text + "PlayerSplitsProgress", 0);
		Fastest50.text = "Fastest 50 Split: " + ((num <= 0) ? "None" : FormatTime(PlayerPrefs.GetFloat(text + Fastest50.gameObject.name, 1E+32f)));
		Fastest100.text = "Fastest 100 Split: " + ((num <= 1) ? "None" : FormatTime(PlayerPrefs.GetFloat(text + Fastest100.gameObject.name, 1E+32f)));
	}

	public int ReturnHighestInt(string name)
	{
		int num = 0;
		num = ((num <= PlayerPrefs.GetInt(name, 0)) ? PlayerPrefs.GetInt(name, 0) : num);
		if (SeededToggleText.text == "L")
		{
			num = ((num <= PlayerPrefs.GetInt("Seeded-" + name, 0)) ? PlayerPrefs.GetInt("Seeded-" + name, 0) : num);
		}
		if (CustomToggleText.text == "L")
		{
			num = ((num <= PlayerPrefs.GetInt("Custom-" + name, 0)) ? PlayerPrefs.GetInt("Custom-" + name, 0) : num);
		}
		return num;
	}

	public float ReturnHighest(string name)
	{
		float num = 0f;
		num = ((!(num > PlayerPrefs.GetFloat(name, 0f))) ? PlayerPrefs.GetFloat(name, 0f) : num);
		if (SeededToggleText.text == "L")
		{
			num = ((!(num > PlayerPrefs.GetFloat("Seeded-" + name, 0f))) ? PlayerPrefs.GetFloat("Seeded-" + name, 0f) : num);
		}
		if (CustomToggleText.text == "L")
		{
			num = ((!(num > PlayerPrefs.GetFloat("Custom-" + name, 0f))) ? PlayerPrefs.GetFloat("Custom-" + name, 0f) : num);
		}
		return num;
	}

	public float ReturnLowest(string name)
	{
		float num = 1E+24f;
		Debug.Log(PlayerPrefs.GetFloat(name, 1E+24f));
		num = ((!(num < PlayerPrefs.GetFloat(name, 1E+24f))) ? PlayerPrefs.GetFloat(name, 1E+24f) : num);
		if (SeededToggleText.text == "L")
		{
			num = ((!(num < PlayerPrefs.GetFloat("Seeded-" + name, 1E+24f))) ? PlayerPrefs.GetFloat("Seeded-" + name, 1E+24f) : num);
		}
		if (CustomToggleText.text == "L")
		{
			num = ((!(num < PlayerPrefs.GetFloat("Custom-" + name, 1E+24f))) ? PlayerPrefs.GetFloat("Custom-" + name, 1E+24f) : num);
		}
		return num;
	}

	public float CombineFloats(string name)
	{
		float num = 0f;
		num = PlayerPrefs.GetFloat(name, 0f);
		if (SeededToggleText.text == "L")
		{
			num += PlayerPrefs.GetFloat("Seeded-" + name, 0f);
		}
		if (CustomToggleText.text == "L")
		{
			num += PlayerPrefs.GetFloat("Custom-" + name, 0f);
		}
		return num;
	}

	public float AverageAverages(string name)
	{
		float num = 0f;
		float num2 = 0f;
		List<float> list = LoadSet(name);
		float average = GetAverage(list);
		num = (float)list.Count * average;
		num2 = list.Count;
		if (SeededToggleText.text == "L")
		{
			List<float> list2 = LoadSet("Seeded-" + name);
			float average2 = GetAverage(list2);
			num += (float)list2.Count * average2;
			num2 += (float)list2.Count;
		}
		if (CustomToggleText.text == "L")
		{
			List<float> list3 = LoadSet("Custom-" + name);
			float average3 = GetAverage(list3);
			num += (float)list3.Count * average3;
			num2 += (float)list3.Count;
		}
		if (num2 == 0f)
		{
			return 0f;
		}
		return num / num2;
	}

	public float IncrementStat(string name, float newValue = 1f)
	{
		float num = PlayerPrefs.GetFloat(name) + newValue;
		PlayerPrefs.SetFloat(name, num);
		PlayerPrefs.Save();
		return num;
	}

	public float CompareAndSetStat(string name, float newValue, bool SetHighest)
	{
		float num = ((!SetHighest) ? Mathf.Min(PlayerPrefs.GetFloat(name, 1E+24f), newValue) : Mathf.Max(PlayerPrefs.GetFloat(name), newValue));
		PlayerPrefs.SetFloat(name, num);
		PlayerPrefs.Save();
		return num;
	}

	public float SetNewAverage(string name, float newValue)
	{
		List<float> list = LoadSet(name);
		list.Add(newValue);
		if (list.Count > 50)
		{
			list.RemoveAt(0);
		}
		SaveSet(name, list);
		float average = GetAverage(list);
		PlayerPrefs.SetFloat(name, average);
		PlayerPrefs.Save();
		return average;
	}

	private void SaveSet(string averageStatName, List<float> scores)
	{
		string value = string.Join(",", scores.Select((float num) => num.ToString()).ToArray());
		PlayerPrefs.SetString(averageStatName + "-SET", value);
		PlayerPrefs.Save();
	}

	private List<float> LoadSet(string averageStatName)
	{
		List<float> list = new List<float>();
		string key = averageStatName + "-SET";
		if (PlayerPrefs.HasKey(key))
		{
			string[] array = PlayerPrefs.GetString(key).Split(',');
			for (int i = 0; i < array.Length; i++)
			{
				float result;
				if (float.TryParse(array[i], out result))
				{
					list.Add(result);
				}
			}
		}
		return list;
	}

	private float GetAverage(List<float> set)
	{
		if (set.Count == 0)
		{
			return 0f;
		}
		float num = 0f;
		foreach (float item in set)
		{
			num += item;
		}
		return num / (float)set.Count;
	}

	public string FormatTime(float timeInSeconds)
	{
		if (float.IsNaN(timeInSeconds))
		{
			return "None";
		}
		TimeSpan timeSpan = TimeSpan.FromSeconds(timeInSeconds);
		return string.Format("{0:D2}:{1:D2}.{2:D3}", timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds);
	}
}
