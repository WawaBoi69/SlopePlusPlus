using System.Collections;
using PathologicalGames;
using UnityEngine;

public class DeleteAndCreateInSameFrame : MonoBehaviour
{
	public SpawnPool poolPrefab;

	private void Start()
	{
		StartCoroutine(DoIt());
	}

	private IEnumerator DoIt()
	{
		while (true)
		{
			SpawnPool pool3 = Object.Instantiate(poolPrefab);
			yield return new WaitForSeconds(2f);
			PoolManager.Pools.Destroy(pool3.poolName);
			Object.Instantiate(poolPrefab);
			yield return new WaitForSeconds(2f);
			PoolManager.Pools.DestroyAll();
		}
	}
}
