using UnityEngine;

public class buildingRegister : MonoBehaviour
{
	private void Start()
	{
		buildingDespawner.addBuilding(base.gameObject);
	}
}
