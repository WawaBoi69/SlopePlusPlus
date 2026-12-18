using UnityEngine;

public class MusicEnder : MonoBehaviour
{
	[SerializeField]
	public AudioSource InGameAudio;

	private void OnCollisionEnter(Collision other)
	{
		if (other.gameObject.name.Contains("obsticle") || other.gameObject.name.Contains("Danger") || other.gameObject.name == "tunnel" || other.gameObject.name == "deathTower")
		{
			Invoke("DeathCheck", 0.01f);
		}
	}

	private void DeathCheck()
	{
		if (!GetComponent<MeshRenderer>().enabled)
		{
			InGameAudio.Stop();
		}
	}
}
