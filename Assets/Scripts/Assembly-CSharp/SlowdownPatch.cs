using UnityEngine;

public class SlowdownPatch : MonoBehaviour
{
	[SerializeField]
	public float InevitableFateDelay = 3f;

	private void Start()
	{
		Invoke("CommenceInevitableFate", InevitableFateDelay);
	}

	private void CommenceInevitableFate()
	{
		Object.Destroy(base.gameObject);
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.gameObject.name == "Sphere")
		{
			other.transform.position = new Vector3(other.transform.position.x, base.transform.parent.localPosition.y + 6.211f, base.transform.parent.localPosition.z - 5.504f);
			other.gameObject.GetComponent<Rigidbody>().velocity = Vector3.zero;
		}
	}
}
