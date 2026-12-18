using UnityEngine;
using UnityEngine.UI;

public class ButtonsClickPreventor : MonoBehaviour
{
	private void Update()
	{
		if ((bool)base.gameObject.GetComponent<Button>())
		{
			base.gameObject.GetComponent<Button>().enabled = true;
		}
		if ((bool)base.gameObject.GetComponent<BoxCollider>())
		{
			base.gameObject.GetComponent<BoxCollider>().enabled = true;
		}
	}
}
