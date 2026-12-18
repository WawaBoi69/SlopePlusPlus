using UnityEngine;
using UnityEngine.UI;

public class nameEnter : MonoBehaviour
{
	public GameObject okayButton;

	public Text nameField;

	private void Update()
	{
		okayButton.SetActive(nameField.text != "");
	}

	public void onTextEnd()
	{
	}
}
