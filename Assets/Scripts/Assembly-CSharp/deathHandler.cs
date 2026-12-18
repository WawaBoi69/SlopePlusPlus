using System;
using UnityEngine;

public class deathHandler : MonoBehaviour
{
	public AudioSource audio;

	public InGameUI gameUI;

	[HideInInspector]
	public bool isDead;

	public static deathHandler singleton;

	private void Start()
	{
		singleton = this;
	}

	private void Update()
	{
	}

	public void death(bool collide)
	{
		isDead = true;
		audio.Stop();
		gameUI.StopStopwatch();
		gameUI.RunDeathPoint = Time.time;
		if (!playback.singleton.running)
		{
			Invoke("Adjust", 0.1f);
		}
	}

	private void Adjust()
	{
		if (recorder.singleton.run_data.Count > recorder.singleton.deadFrame && recorder.singleton.deadFrame != -1)
		{
			TimeSpan timeSpan = TimeSpan.FromMilliseconds(recorder.singleton.run_data[recorder.singleton.deadFrame].timeStamp);
			gameUI.TimerText.text = string.Format("{0:D2}:{1:D2}.{2:D3}", timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds);
		}
	}
}
