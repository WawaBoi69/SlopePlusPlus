using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.UI;

public class missedPointsDisplay : MonoBehaviour
{
	public Text t;

	private int s;

	private static int previousDisplay;

	private bool waiting;

	private void Start()
	{
	}

	private void Update()
	{
		if (!playback.singleton.running && !waiting)
		{
			s = missedPoints.singleton.trueScore - FsmVariables.GlobalVariables.GetFsmInt("Score").Value;
			if (s != previousDisplay)
			{
				waiting = true;
				Invoke("doubleCheck", 0.1f);
			}
			else
			{
				t.text = "Missed Points: " + s;
			}
		}
	}

	private void doubleCheck()
	{
		waiting = false;
		s = missedPoints.singleton.trueScore - FsmVariables.GlobalVariables.GetFsmInt("Score").Value;
		if (s != previousDisplay)
		{
			t.text = "Missed Points: " + s;
			previousDisplay = s;
		}
	}

	public static int getMissed()
	{
		return previousDisplay;
	}
}
