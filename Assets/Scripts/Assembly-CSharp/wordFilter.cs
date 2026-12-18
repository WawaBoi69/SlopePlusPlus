using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class wordFilter : MonoBehaviour
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CgetListAsync_003Ed__17 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		private HttpClient _003ChClient_003E5__2;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			try
			{
				if ((uint)num > 1u)
				{
					_003ChClient_003E5__2 = new HttpClient();
				}
				try
				{
					TaskAwaiter<string> awaiter;
					if (num != 0)
					{
						if (num == 1)
						{
							awaiter = _003C_003Eu__1;
							_003C_003Eu__1 = default(TaskAwaiter<string>);
							num = (_003C_003E1__state = -1);
							goto IL_0103;
						}
						awaiter = _003ChClient_003E5__2.GetStringAsync("https://HoodedKupo.github.io/files/words.spd").GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter<string>);
						num = (_003C_003E1__state = -1);
					}
					wordList = awaiter.GetResult();
					words = wordList.Split('/');
					awaiter = _003ChClient_003E5__2.GetStringAsync("https://HoodedKupo.github.io/files/exceptions.spd").GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 1);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_0103;
					IL_0103:
					string[] array = awaiter.GetResult().Split('&');
					exceptions = new string[array.Length][];
					for (int i = 0; i < array.Length; i++)
					{
						if (array[i].Length > 0)
						{
							exceptions[i] = array[i].Split(',');
						}
						else
						{
							exceptions[i] = new string[0];
						}
					}
				}
				catch
				{
					wordList = string.Empty;
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static string wordTxt = Application.streamingAssetsPath + "/words.spd";

	private static string wordList = string.Empty;

	private static string[] words;

	private static string[][] exceptions;

	public static wordFilter singleton;

	public Text warningMessage;

	public string standardMessage;

	public string offlineMessage;

	public localFilterClass localFilter;

	[Header("Debug")]
	public bool saveToFile;

	private int SIZE;

	private string MAPPING_PATH;

	private Dictionary<char, char> mapping = new Dictionary<char, char>();

	private static List<string> getOtherWords(string test)
	{
		return null;
	}

	private static bool isInstanceSafe(string word, string banned, int bannedIndex, int testStartIndex)
	{
		for (int i = 0; i < exceptions[bannedIndex].Length; i++)
		{
			int num = exceptions[bannedIndex][i].IndexOf('*');
			int num2 = exceptions[bannedIndex][i].Length + banned.Length - num - 1;
			int num3 = num;
			string[] array = exceptions[bannedIndex][i].Split('*');
			string value = ((array.Length != 1) ? (array[0] + banned + array[1]) : ((num != 0) ? (banned + array[0]) : (banned + array[0])));
			if (testStartIndex - num3 >= 0 && testStartIndex + num2 - 1 < word.Length && word.Substring(testStartIndex - num3, num3 + num2).Equals(value))
			{
				return true;
			}
		}
		return false;
	}

	private static bool testWord(string name, string banned, int bannedIndex)
	{
		int num = -2;
		while (num < name.Length && num != -1)
		{
			if (num == -2)
			{
				num = -1;
			}
			num = name.IndexOf(banned, num + 1);
			if (num == -1)
			{
				break;
			}
			if (!isInstanceSafe(name, banned, bannedIndex, num))
			{
				return false;
			}
		}
		return true;
	}

	public static bool isWordSafe(string test)
	{
		test = test.ToLower();
		if (string.IsNullOrEmpty(wordList))
		{
			singleton.initializeWordList();
		}
		if (!string.IsNullOrEmpty(wordList))
		{
			for (int i = 0; i < words.Length; i++)
			{
				if (!testWord(test, words[i], i))
				{
					singleton.warningMessage.text = singleton.standardMessage;
					return false;
				}
			}
			return true;
		}
		wordList = string.Empty;
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		string text = Application.streamingAssetsPath + "/locWords.spd";
		if (File.Exists(text))
		{
			try
			{
				FileStream fileStream = new FileStream(text, FileMode.Open);
				localFilterClass localFilterClass2 = binaryFormatter.Deserialize(fileStream) as localFilterClass;
				words = new string[localFilterClass2.words.Length];
				exceptions = new string[localFilterClass2.words.Length][];
				for (int j = 0; j < words.Length; j++)
				{
					words[j] = localFilterClass2.words[j].word;
					exceptions[j] = localFilterClass2.words[j].exceptions;
				}
				fileStream.Close();
			}
			catch
			{
				UnityEngine.Debug.LogWarning("file violation on: " + text);
			}
		}
		for (int k = 0; k < words.Length; k++)
		{
			if (!testWord(test, words[k], k))
			{
				singleton.warningMessage.text = singleton.standardMessage;
				return false;
			}
		}
		return true;
	}

	[AsyncStateMachine(typeof(_003CgetListAsync_003Ed__17))]
	private void getListAsync()
	{
		_003CgetListAsync_003Ed__17 stateMachine = default(_003CgetListAsync_003Ed__17);
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncVoidMethodBuilder.Start(ref stateMachine);
	}

	private IEnumerator getList()
	{
		UnityWebRequest www = UnityWebRequest.Get("HoodedKupo.github.io/files/words.spd");
		yield return www.SendWebRequest();
		if (www.isNetworkError || www.isHttpError)
		{
			wordList = string.Empty;
			yield break;
		}
		wordList = www.downloadHandler.text;
		words = wordList.Split('/');
		UnityWebRequest www2 = UnityWebRequest.Get("https://HoodedKupo.github.io/files/exceptions.spd");
		yield return www2.SendWebRequest();
		if (www2.isNetworkError || www.isHttpError)
		{
			wordList = string.Empty;
			yield break;
		}
		string[] array = www2.downloadHandler.text.Split('&');
		exceptions = new string[array.Length][];
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].Length > 0)
			{
				exceptions[i] = array[i].Split(',');
			}
			else
			{
				exceptions[i] = new string[0];
			}
		}
	}

	public void initializeWordList()
	{
		getListAsync();
	}

	private void Start()
	{
		singleton = this;
		initializeWordList();
	}

	private void Update()
	{
		if (saveToFile && words != null && words.Length != 0)
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			localFilterClass localFilterClass2 = new localFilterClass();
			localFilterClass2.words = new badWord[words.Length];
			for (int i = 0; i < localFilterClass2.words.Length; i++)
			{
				localFilterClass2.words[i] = new badWord();
				localFilterClass2.words[i].exceptions = exceptions[i];
				localFilterClass2.words[i].word = words[i];
			}
			string path = Application.streamingAssetsPath + "/locWords.spd";
			try
			{
				FileStream fileStream = new FileStream(path, FileMode.Create);
				binaryFormatter.Serialize(fileStream, localFilterClass2);
				fileStream.Close();
			}
			catch
			{
			}
		}
	}
}
