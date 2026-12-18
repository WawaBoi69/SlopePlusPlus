using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class dreamloLeaderBoard : MonoBehaviour
{
	public struct Score
	{
		public string playerName;

		public int score;

		public int seconds;

		public string shortText;

		public string dateString;
	}

	private string dreamloWebserviceURL = "https://www.dreamlo.com/lb/";

	public string privateCode = string.Empty;

	public string publicCode = string.Empty;

	private string highScores = string.Empty;

	private void Start()
	{
		highScores = string.Empty;
	}

	public static dreamloLeaderBoard GetSceneDreamloLeaderboard()
	{
		GameObject gameObject = GameObject.Find("dreamloPrefab");
		if (gameObject == null)
		{
			return null;
		}
		return gameObject.GetComponent<dreamloLeaderBoard>();
	}

	public void AddScore(string playerName, int totalScore, Action onFinish)
	{
		StartCoroutine(AddScoreWithPipe(playerName, totalScore, onFinish));
	}

	public void AddScore(string playerName, int totalScore, int totalSeconds, Action onFinish)
	{
		StartCoroutine(AddScoreWithPipe(playerName, totalScore, totalSeconds, onFinish));
	}

	public void AddScore(string playerName, int totalScore, int totalSeconds, string shortText, Action onFinish)
	{
		StartCoroutine(AddScoreWithPipe(playerName, totalScore, totalSeconds, shortText, onFinish));
	}

	private IEnumerator AddScoreWithPipe(string playerName, int totalScore, Action onFinish)
	{
		playerName = Clean(playerName);
		WWW www = new WWW(dreamloWebserviceURL + privateCode + "/add-pipe/" + WWW.EscapeURL(playerName) + "/" + totalScore);
		yield return www;
		highScores = www.text;
		Debug.Log(highScores);
		onFinish();
	}

	private IEnumerator AddScoreWithPipe(string playerName, int totalScore, int totalSeconds, Action onFinish)
	{
		playerName = Clean(playerName);
		WWW www = new WWW(dreamloWebserviceURL + privateCode + "/add-pipe/" + WWW.EscapeURL(playerName) + "/" + totalScore + "/" + totalSeconds);
		yield return www;
		highScores = www.text;
		onFinish();
	}

	private IEnumerator AddScoreWithPipe(string playerName, int totalScore, int totalSeconds, string shortText, Action onFinish)
	{
		playerName = Clean(playerName);
		shortText = Clean(shortText);
		WWW www = new WWW(dreamloWebserviceURL + privateCode + "/add-pipe/" + WWW.EscapeURL(playerName) + "/" + totalScore + "/" + totalSeconds + "/" + shortText);
		yield return www;
		highScores = www.text;
		onFinish();
	}

	private IEnumerator GetScores()
	{
		highScores = string.Empty;
		WWW www = new WWW(dreamloWebserviceURL + publicCode + "/pipe");
		yield return www;
		highScores = www.text;
	}

	private IEnumerator GetScores(Action<string> onFinish)
	{
		highScores = string.Empty;
		WWW www = new WWW(dreamloWebserviceURL + publicCode + "/pipe");
		yield return www;
		highScores = www.text;
		onFinish(www.text);
	}

	private IEnumerator GetSingleScore(string playerName)
	{
		highScores = string.Empty;
		WWW www = new WWW(dreamloWebserviceURL + publicCode + "/pipe-get/" + WWW.EscapeURL(playerName));
		yield return www;
		highScores = www.text;
	}

	private IEnumerator GetSingleScore(string playerName, Action<string> onFinish)
	{
		highScores = string.Empty;
		WWW www = new WWW(dreamloWebserviceURL + publicCode + "/pipe-get/" + WWW.EscapeURL(playerName));
		yield return www;
		highScores = www.text;
		if (onFinish != null)
		{
			onFinish(www.text);
		}
	}

	public void LoadScores()
	{
		StartCoroutine(GetScores());
	}

	public void LoadScores(Action<string> onFinish)
	{
		StartCoroutine(GetScores(onFinish));
	}

	public void LoadScore(string playerName, Action<string> onFinish)
	{
		StartCoroutine(GetSingleScore(playerName, onFinish));
	}

	public string[] ToStringArray()
	{
		if (highScores == null)
		{
			return null;
		}
		if (highScores == string.Empty)
		{
			return null;
		}
		return highScores.Split(new char[1] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
	}

	public List<Score> ToListLowToHigh()
	{
		Score[] array = ToScoreArray();
		if (array == null)
		{
			return new List<Score>();
		}
		List<Score> list = new List<Score>(array);
		list.Sort((Score x, Score y) => x.score.CompareTo(y.score));
		return list;
	}

	public List<Score> ToListHighToLow()
	{
		Score[] array = ToScoreArray();
		if (array == null)
		{
			return new List<Score>();
		}
		List<Score> list = new List<Score>(array);
		list.Sort((Score x, Score y) => y.score.CompareTo(x.score));
		return list;
	}

	public Score[] ToScoreArray()
	{
		string[] array = ToStringArray();
		if (array == null)
		{
			return null;
		}
		int num = array.Length;
		if (num <= 0)
		{
			return null;
		}
		Score[] array2 = new Score[num];
		for (int i = 0; i < num; i++)
		{
			string[] array3 = array[i].Split(new char[1] { '|' }, StringSplitOptions.None);
			Score score = new Score
			{
				playerName = array3[0],
				score = 0,
				seconds = 0,
				shortText = string.Empty,
				dateString = string.Empty
			};
			if (array3.Length > 1)
			{
				score.score = CheckInt(array3[1]);
			}
			if (array3.Length > 2)
			{
				score.seconds = CheckInt(array3[2]);
			}
			if (array3.Length > 3)
			{
				score.shortText = array3[3];
			}
			if (array3.Length > 4)
			{
				score.dateString = array3[4];
			}
			array2[i] = score;
		}
		return array2;
	}

	private string Clean(string s)
	{
		s = s.Replace("/", string.Empty);
		s = s.Replace("|", string.Empty);
		return s;
	}

	private int CheckInt(string s)
	{
		int result = 0;
		int.TryParse(s, out result);
		return result;
	}

	[CompilerGenerated]
	private static int _003CToListLowToHigh_003Em__0(Score x, Score y)
	{
		return x.score.CompareTo(y.score);
	}

	[CompilerGenerated]
	private static int _003CToListHighToLow_003Em__1(Score x, Score y)
	{
		return y.score.CompareTo(x.score);
	}
}
