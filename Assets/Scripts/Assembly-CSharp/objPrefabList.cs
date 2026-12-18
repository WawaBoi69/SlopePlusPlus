using UnityEngine;

public class objPrefabList : MonoBehaviour
{
	public GameObject[] prefabs;

	public static objPrefabList singleton;

	private void Start()
	{
		singleton = this;
	}
}
