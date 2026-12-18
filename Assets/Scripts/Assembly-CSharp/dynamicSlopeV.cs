using UnityEngine;

public class dynamicSlopeV : MonoBehaviour
{
	public GameObject vStuff;

	private void Start()
	{
	}

	private void Update()
	{
		vStuff.SetActive(staticSlopeV.isOn);
	}
}
