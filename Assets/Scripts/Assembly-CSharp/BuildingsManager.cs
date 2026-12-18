using System.Collections;
using UnityEngine;

public class BuildingsManager : MonoBehaviour
{
	public Generation gen;

	public GameObject buildings;

	public GameObject SpawnPos;

	private bool FirstSpawned;

	public void SpawnFirstBuildings()
	{
		StopAllCoroutines();
		StartCoroutine("FirstBuildings");
	}

	private IEnumerator FirstBuildings()
	{
		FirstSpawned = false;
		yield return new WaitForSeconds(1f);
		gen.Spawn(gen.prefabs.buildings).transform.position = Vector3.zero;
		base.transform.position = new Vector3(0f, -2190f, 2190f);
		FirstSpawned = true;
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player") && FirstSpawned)
		{
			base.transform.position = new Vector3(SpawnPos.transform.position.x, base.transform.position.y, base.transform.position.z);
			gen.Spawn(gen.prefabs.buildings).transform.position = base.transform.position;
			base.transform.Translate(0f, -2190f, 2190f);
		}
	}
}
