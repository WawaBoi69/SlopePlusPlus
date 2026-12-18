using UnityEngine;

public class SpeedUpHandler : MonoBehaviour
{
	private Generation gen;

	public bool spedUpAlready;

	[SerializeField]
	public bool spawn = true;

	private void Start()
	{
		gen = Generation.instance;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (!(other.transform.tag != "Player") && !spedUpAlready)
		{
			spedUpAlready = true;
			if (spawn && !playback.singleton.running)
			{
				gen.SpeedUp();
				trailFix.singleton.turnOn();
				recorder.singleton.logSpeedupFrame();
				GuiController.instance.PlaySpeedUp();
			}
		}
	}
}
