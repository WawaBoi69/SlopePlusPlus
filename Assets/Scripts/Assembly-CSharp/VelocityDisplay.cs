using UnityEngine;
using UnityEngine.UI;

public class VelocityDisplay : MonoBehaviour
{
	public Rigidbody rb;

	public Text display;

	private void Start()
	{
		if (rb == null)
		{
			rb = GetComponent<Rigidbody>();
		}
	}

	private void Update()
	{
		if (!playback.singleton.running)
		{
			float z = rb.velocity.z;
			display.text = "Velocity: " + z.ToString("F2");
		}
	}
}
