using UnityEngine;

public class setEnableIfWebGl : MonoBehaviour
{
	public GameObject obj;

	public bool webglState = true;

	private void Start()
	{
		obj.SetActive(!webglState);
	}
}
