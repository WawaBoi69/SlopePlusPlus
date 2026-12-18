using UnityEngine;

public class fallOutScript : MonoBehaviour
{
	public AudioSource gameMusic;

	public void OnTriggerEnter(Collider other)
	{
		if (!(other.transform.tag != "Player"))
		{
			recorder.singleton.setDeathFrame(true);
			if (!playback.singleton.running)
			{
				gameMusic.Stop();
			}
			missedPoints.singleton.setDetection(false);
			deathHandler.singleton.death(false);
		}
	}
}
