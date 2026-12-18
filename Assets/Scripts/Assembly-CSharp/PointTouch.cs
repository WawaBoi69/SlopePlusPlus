using UnityEngine;

public class PointTouch : MonoBehaviour
{
	private Generation gen;

	private bool touched;

	private void Start()
	{
		gen = Generation.instance;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!touched)
		{
			touched = true;
		}
	}
}
