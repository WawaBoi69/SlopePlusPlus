using UnityEngine;

public class CollideDeathHandler : MonoBehaviour
{
	[SerializeField]
	public GameObject bits;

	[SerializeField]
	public Transform Sphere;

	private void OnCollisionEnter(Collision other)
	{
		if (other.gameObject.name.Contains("obsticle") || other.gameObject.name.Contains("Danger") || other.gameObject.name == "tunnel" || other.gameObject.name == "deathTower")
		{
			Debug.Log("Death. Spawning Particles.");
			Object.Instantiate(bits).transform.position = Sphere.position;
			DoExplosion(Sphere.position, 20f, 1f, 2f, ForceMode.Force);
		}
	}

	private void DoExplosion(Vector3 center, float radius, float force, float upwardsModifier, ForceMode forceMode)
	{
		Collider[] array = Physics.OverlapSphere(center, radius);
		for (int i = 0; i < array.Length; i++)
		{
			Rigidbody component = array[i].gameObject.GetComponent<Rigidbody>();
			if (component != null)
			{
				component.AddExplosionForce(force, center, radius, upwardsModifier, forceMode);
			}
		}
	}
}
