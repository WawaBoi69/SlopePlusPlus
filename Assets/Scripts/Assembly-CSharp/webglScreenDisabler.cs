using UnityEngine;

public class webglScreenDisabler : MonoBehaviour
{
	private bool marked;

	private void Update()
	{
		if (Input.GetMouseButtonDown(0) && !marked)
		{
			marked = true;
			Invoke("turnOff", 1f);
		}
	}

	private void turnOff()
	{
		base.gameObject.SetActive(false);
		marked = false;
	}
}
