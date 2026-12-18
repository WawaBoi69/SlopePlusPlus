using System.Collections;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.UI;

public class Seed_BetterPractise : Seed
{
	public Generation gen;

	public GUIText ScoreDisplay;

	public InputField SpeedMultiplier;

	[SerializeField]
	public GameObject SpawnBuildingsPos;

	public MonoBehaviour BuildingsFSM;

	private int estimatedScore;

	public override string Indicator
	{
		get
		{
			return "Practise+";
		}
	}

	public override string[] Triggers
	{
		get
		{
			return new string[2] { "Practise+", "Practice+" };
		}
	}

	public override void Setup()
	{
		base.Setup();
		gen.LapsComplete_reset = 4;
		gen.repeats_reset = 4;
		gen.SpeedUpCount_reset = 4;
		gen.LongWeight_reset = 0f;
		gen.PractiseSeed = true;
		int num = ((SpeedMultiplier.text == string.Empty) ? 1 : int.Parse(SpeedMultiplier.text));
		estimatedScore = 13 * (num - 3) + 4;
		estimatedScore = Mathf.Clamp(estimatedScore, 0, estimatedScore);
		if (estimatedScore > 417)
		{
			BuildingsFSM.enabled = false;
		}
		StartCoroutine(IncrementScore());
	}

	private IEnumerator IncrementScore()
	{
		yield return new WaitForSeconds(0.01f);
		SpawnBuildingsPos.transform.position = new Vector3(0f, 6.5f * (float)estimatedScore, 0f);
		yield return new WaitForSeconds(0.417f);
		yield return new WaitUntil(() => ScoreDisplay.gameObject.activeInHierarchy);
		FsmVariables.GlobalVariables.FindFsmInt("Score").Value = estimatedScore;
		ScoreDisplay.text = estimatedScore.ToString();
		missedPoints.singleton.trueScore = estimatedScore;
	}

	public override void Cleanup()
	{
		base.Cleanup();
		gen.LapsComplete_reset = 0;
		gen.repeats_reset = 1;
		gen.SpeedUpCount_reset = 0;
		gen.LongWeight_reset = 1f;
		gen.PractiseSeed = false;
		BuildingsFSM.enabled = true;
	}
}
