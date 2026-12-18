using HutongGames.PlayMaker;
using UnityEngine;

public class scorePoint : MonoBehaviour
{
	public GameObject missedPointTrigger;

	private void OnTriggerEnter(Collider other)
	{
		if (!deathHandler.singleton.isDead && other.transform.tag == "Player")
		{
			FsmVariables.GlobalVariables.GetFsmInt("Score").Value++;
			if (!(missedPointTrigger == null) && missedPoints.singleton.pointTriggers.Contains(missedPointTrigger.transform))
			{
				Object.Destroy(missedPointTrigger);
				missedPoints.singleton.pointTriggers.Remove(missedPointTrigger.transform);
				missedPoints.singleton.trueScore++;
			}
		}
	}

	private void doubleCheck()
	{
		bool flag = missedPointTrigger != null;
	}
}
