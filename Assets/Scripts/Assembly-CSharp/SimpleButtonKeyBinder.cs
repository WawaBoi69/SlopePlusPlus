using UnityEngine;
using UnityEngine.UI;

public class SimpleButtonKeyBinder : MonoBehaviour
{
	public KeyCode key;

	private void Update()
	{
		if (Input.GetKeyDown(key))
		{
			GetComponent<Button>().onClick.Invoke();
		}
	}
}
