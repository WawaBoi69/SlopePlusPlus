using UnityEngine;

public class vertSlowdownDetector : MonoBehaviour
{
	private bool waiting;

	private bool ran;

	private const int VERTSONG = 3;

	private void OnCollisionEnter(Collision other)
	{
		if (!ran && PlayerPrefs.GetInt("PREFS-SONG") == 3 && !waiting && other.transform.tag == "Player")
		{
			waiting = true;
			Invoke("doubleCheck", 0.1f);
		}
	}

	private void doubleCheck()
	{
		if (playerIdentification.player.GetComponent<MeshRenderer>().enabled)
		{
			MonoBehaviour.print("VERT SLOWDOWN");
			Object.FindObjectOfType<AudioSource>().Stop();
			ran = true;
		}
		waiting = false;
	}
}
