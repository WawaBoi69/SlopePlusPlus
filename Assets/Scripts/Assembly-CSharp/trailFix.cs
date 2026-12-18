using UnityEngine;

public class trailFix : MonoBehaviour
{
	public static trailFix singleton;

	public GameObject trail;

	private const float DELAY = 2f;

	private void Start()
	{
		singleton = this;
	}

	public void turnOn()
	{
		trail.SetActive(true);
		Invoke("turnOff", 2f);
	}

	private void turnOff()
	{
		trail.SetActive(false);
	}
}
