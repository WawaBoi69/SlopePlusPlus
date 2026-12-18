using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class InGameUI : MonoBehaviour
{
	public Rigidbody sphere;

	public GameObject Controls;

	public GameObject Score;

	public GameObject HiddenScore;

	public GameObject Timer;

	public GameObject SpeedUp;

	public float topSpeed;

	public float lowestSpeed;

	public float split50;

	public bool set50;

	public float split100;

	public bool set100;

	public float RunBeginPoint;

	public float RunDeathPoint;

	public float RunEndPoint;

	public Text TimerText;

	private float startTime;

	private bool isRunning;

	public void StartGameUILoop()
	{
		RunBeginPoint = Time.time;
		topSpeed = 0f;
		lowestSpeed = 0f;
		StopAllCoroutines();
		StartCoroutine("UILoop");
	}

	public void DisableUI()
	{
		RunEndPoint = Time.time;
		StopAllCoroutines();
		Controls.SetActive(false);
		Score.SetActive(false);
		HiddenScore.SetActive(false);
		SpeedUp.SetActive(false);
		StopStopwatch();
	}

	private IEnumerator UILoop()
	{
		Controls.SetActive(false);
		Score.SetActive(false);
		HiddenScore.SetActive(false);
		set50 = false;
		set100 = false;
		StartStopwatch();
		yield return new WaitForSeconds(1f);
		Controls.SetActive(true);
		yield return new WaitForSeconds(5f);
		Controls.SetActive(false);
		Score.SetActive(true);
		HiddenScore.SetActive(true);
	}

	private void Update()
	{
		if (isRunning)
		{
			float seconds = Time.time - startTime;
			UpdateTimerText(seconds);
			if (sphere.velocity.z > topSpeed)
			{
				topSpeed = sphere.velocity.z;
			}
			if (sphere.velocity.z < lowestSpeed)
			{
				lowestSpeed = sphere.velocity.z;
			}
			if (float.Parse(Score.GetComponent<GUIText>().text) == 50f && !set50)
			{
				set50 = true;
				split50 = Time.time;
			}
			else if (float.Parse(Score.GetComponent<GUIText>().text) == 100f && !set100)
			{
				set100 = true;
				split100 = Time.time;
			}
		}
	}

	public void StartStopwatch()
	{
		if (!isRunning)
		{
			startTime = Time.time;
			isRunning = true;
		}
	}

	public void StopStopwatch()
	{
		if (isRunning)
		{
			isRunning = false;
		}
	}

	private void UpdateTimerText(float seconds)
	{
		if (!playback.singleton.running)
		{
			TimeSpan timeSpan = TimeSpan.FromSeconds(seconds);
			TimerText.text = string.Format("{0:D2}:{1:D2}.{2:D3}", timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds);
		}
	}
}
