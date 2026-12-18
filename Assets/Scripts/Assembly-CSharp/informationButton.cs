using System;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.UI;

public class informationButton : MonoBehaviour
{
	public Text runNameText;

	public Text scoreText;

	public Text dateText;

	public Text durationText;

	public Text fiftySplitText;

	public Text hundredSplitText;

	public Text maxVeloText;

	public Text avgVelotext;

	public Text missedPointText;

	public GameObject toActivate;

	public GameObject[] toDeactivate;

	public Text toggleText;

	public galleryManager galman;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void onInfoClickedStandardRun()
	{
		if (toActivate.activeInHierarchy)
		{
			toActivate.SetActive(false);
			toggleText.text = "i";
			return;
		}
		toActivate.SetActive(true);
		toggleText.text = "X";
		recording_class recording_class2 = new recording_class();
		recording_class2.score = FsmVariables.GlobalVariables.GetFsmInt("Score").Value;
		recorder.singleton.fillInRC(recording_class2);
		maxVeloText.text = recording_class2.maxVelocity.ToString("F3");
		avgVelotext.text = recording_class2.avgVelocity.ToString("F3");
		missedPointText.text = recording_class2.missedPoints.ToString();
		TimeSpan timeSpan = TimeSpan.FromSeconds(recording_class2.fiftySplit);
		fiftySplitText.text = string.Format("{0:D2}:{1:D2}.{2:D3}", timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds);
		if (recording_class2.fiftySplit <= 0f)
		{
			fiftySplitText.text = "None";
		}
		TimeSpan timeSpan2 = TimeSpan.FromSeconds(recording_class2.hundredSplit);
		hundredSplitText.text = string.Format("{0:D2}:{1:D2}.{2:D3}", timeSpan2.Minutes, timeSpan2.Seconds, timeSpan2.Milliseconds);
		if (recording_class2.hundredSplit <= 0f)
		{
			hundredSplitText.text = "None";
		}
		TimeSpan timeSpan3 = TimeSpan.FromMilliseconds(recorder.singleton.run_data[recorder.singleton.deadFrame].timeStamp);
		durationText.text = string.Format("{0:D2}:{1:D2}.{2:D3}", timeSpan3.Minutes, timeSpan3.Seconds, timeSpan3.Milliseconds);
	}

	public void onInfoClickedReplayRun()
	{
		for (int i = 0; i < toDeactivate.Length; i++)
		{
			toDeactivate[i].SetActive(false);
		}
		toActivate.SetActive(true);
		recording_class replayedRC = galman.getReplayedRC();
		runNameText.text = replayedRC.run_name;
		scoreText.text = replayedRC.score.ToString();
		dateText.text = replayedRC.date;
		maxVeloText.text = replayedRC.maxVelocity.ToString("F3");
		avgVelotext.text = replayedRC.avgVelocity.ToString("F3");
		missedPointText.text = replayedRC.missedPoints.ToString();
		TimeSpan timeSpan = TimeSpan.FromSeconds(replayedRC.fiftySplit);
		fiftySplitText.text = string.Format("{0:D2}:{1:D2}.{2:D3}", timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds);
		if (replayedRC.fiftySplit == -1f)
		{
			fiftySplitText.text = "None";
		}
		TimeSpan timeSpan2 = TimeSpan.FromSeconds(replayedRC.hundredSplit);
		hundredSplitText.text = string.Format("{0:D2}:{1:D2}.{2:D3}", timeSpan2.Minutes, timeSpan2.Seconds, timeSpan2.Milliseconds);
		if (replayedRC.hundredSplit == -1f)
		{
			hundredSplitText.text = "None";
		}
		TimeSpan timeSpan3 = TimeSpan.FromMilliseconds(recorder.singleton.run_data[recorder.singleton.deadFrame].timeStamp);
		durationText.text = string.Format("{0:D2}:{1:D2}.{2:D3}", timeSpan3.Minutes, timeSpan3.Seconds, timeSpan3.Milliseconds);
	}

	public void infoReset()
	{
		toActivate.SetActive(false);
		toggleText.text = "i";
	}
}
