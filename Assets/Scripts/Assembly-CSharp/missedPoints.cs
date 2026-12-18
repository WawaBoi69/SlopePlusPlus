using System.Collections.Generic;
using UnityEngine;

public class missedPoints : MonoBehaviour
{
	public Transform missedPointPref;

	public Transform player;

	public float speedUpDelay;

	public static missedPoints singleton;

	public int trueScore;

	private Vector3 previousPosition;

	private bool running;

	private bool delaying;

	public LayerMask triggerMask;

	private SpeedUpHandler awaitingCheck;

	[HideInInspector]
	public List<Transform> pointTriggers;

	private void Start()
	{
		singleton = this;
		previousPosition = player.position;
		triggerMask = LayerMask.GetMask("TriggerLayer");
	}

	private void FixedUpdate()
	{
		if (!running)
		{
			return;
		}
		if (!playback.singleton.running)
		{
			for (int i = 0; i < pointTriggers.Count; i++)
			{
				if (pointTriggers[i] == null)
				{
					pointTriggers.RemoveAt(i);
					continue;
				}
				Vector3 vector = pointTriggers[i].InverseTransformDirection(player.position);
				Vector3 vector2 = pointTriggers[i].InverseTransformDirection(pointTriggers[i].position);
				if (vector.z >= vector2.z && vector.y >= vector2.y - pointTriggers[i].lossyScale.y / 2f - 1f)
				{
					trueScore++;
					Object.Destroy(pointTriggers[i].gameObject);
					pointTriggers.RemoveAt(i);
					i--;
				}
			}
		}
		Vector3 direction = player.position - previousPosition;
		RaycastHit[] array = Physics.RaycastAll(previousPosition, direction, direction.magnitude, triggerMask);
		for (int j = 0; j < array.Length; j++)
		{
			RaycastHit raycastHit = array[j];
			if (raycastHit.transform.tag == "speedUpTrigger" && !delaying)
			{
				if (playback.singleton.running)
				{
					return;
				}
				awaitingCheck = raycastHit.transform.gameObject.GetComponent<SpeedUpHandler>();
				if (awaitingCheck != null)
				{
					delaying = true;
					Invoke("delayedCheck", speedUpDelay);
				}
			}
		}
		previousPosition = player.position;
	}

	private void delayedCheck()
	{
		if (awaitingCheck != null && !awaitingCheck.spedUpAlready)
		{
			MonoBehaviour.print("missedSpeedup");
			if (!playback.singleton.running)
			{
				trailFix.singleton.turnOn();
				Generation.instance.SpeedUp();
			}
		}
		delaying = false;
	}

	public void setDetection(bool state)
	{
		running = state;
		if (state)
		{
			previousPosition = player.position;
			trueScore = 0;
		}
	}
}
