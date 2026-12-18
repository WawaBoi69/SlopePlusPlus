using UnityEngine;

public class ReplayVelocityCalculator : MonoBehaviour
{
	private Vector3 previousPosition;

	private Vector3 currentPosition;

	public Vector3 currentVelocity;

	public Transform player;

	public static ReplayVelocityCalculator singleton;

	private void Start()
	{
		singleton = this;
	}

	private void Update()
	{
		currentPosition = player.position;
		currentVelocity = (currentPosition - previousPosition) / Time.deltaTime;
		previousPosition = currentPosition;
	}

	public Vector3 getVelocity()
	{
		return currentVelocity;
	}
}
