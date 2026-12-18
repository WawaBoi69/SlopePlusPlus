using System.Collections.Generic;
using UnityEngine;

public class buildingDespawner : MonoBehaviour
{
	private static List<GameObject> buildings = new List<GameObject>();

	public GameObject[] menus;

	public static void addBuilding(GameObject building)
	{
		buildings.Add(building);
	}

	private void Update()
	{
	}

	private void despawnBuildings()
	{
		for (int i = 0; i < buildings.Count; i++)
		{
			Object.Destroy(buildings[i]);
		}
		buildings.Clear();
	}
}
