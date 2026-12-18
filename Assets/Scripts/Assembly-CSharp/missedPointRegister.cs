using UnityEngine;

public class missedPointRegister : MonoBehaviour
{
	private void Start()
	{
		missedPoints.singleton.pointTriggers.Add(base.transform);
	}

	private void Update()
	{
	}
}
