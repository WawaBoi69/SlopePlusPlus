using System;
using System.Collections;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

public class updateManager : MonoBehaviour
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CgetVersionAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public updateManager _003C_003E4__this;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			updateManager updateManager2 = _003C_003E4__this;
			try
			{
				HttpClient httpClient = default(HttpClient);
				if (num != 0)
				{
					httpClient = new HttpClient();
				}
				try
				{
					TaskAwaiter<string> awaiter;
					if (num != 0)
					{
						awaiter = httpClient.GetStringAsync("https://HoodedKupo.github.io/files/versionNo.spd").GetAwaiter();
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
					string result = awaiter.GetResult();
					updateManager2.checkingText.SetActive(false);
					updateManager2.avalButton.SetActive(!result.Equals(VERSION_INFORMATION.VersionNum));
				}
				catch
				{
					updateManager2.checkingText.GetComponent<Text>().text = "Offline Mode";
					updateManager2.checkingText.GetComponent<loadingTextScript>().enabled = false;
					updateManager2.poll = true;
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

	public GameObject checkingText;

	public GameObject avalButton;

	public float pollingDelay;

	private float t;

	private bool poll;

	[AsyncStateMachine(typeof(_003CgetVersionAsync_003Ed__5))]
	private void getVersionAsync()
	{
		_003CgetVersionAsync_003Ed__5 stateMachine = default(_003CgetVersionAsync_003Ed__5);
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncVoidMethodBuilder.Start(ref stateMachine);
	}

	private IEnumerator getVersion()
	{
		UnityWebRequest www = UnityWebRequest.Get("HoodedKupo.github.io/files/versionNo.spd");
		yield return www.SendWebRequest();
		if (www.isNetworkError || www.isHttpError)
		{
			checkingText.GetComponent<Text>().text = "Offline Mode";
			checkingText.GetComponent<loadingTextScript>().enabled = false;
		}
		else
		{
			checkingText.SetActive(false);
			avalButton.SetActive(!www.downloadHandler.text.Equals(VERSION_INFORMATION.VersionNum));
		}
	}

	private void Start()
	{
		getVersionAsync();
	}

	private void Update()
	{
		if (poll)
		{
			t += Time.deltaTime;
			if (t >= pollingDelay)
			{
				poll = false;
				t = 0f;
				loadingTextScript component = checkingText.GetComponent<loadingTextScript>();
				checkingText.GetComponent<Text>().text = component.strings[component.i];
				checkingText.GetComponent<loadingTextScript>().enabled = true;
				getVersionAsync();
			}
		}
	}
}
