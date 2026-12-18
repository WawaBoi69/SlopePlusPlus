using UnityEngine;

public class EnterToPlay : MonoBehaviour
{
	[SerializeField]
	public GuiController controller;

	[SerializeField]
	public GameObject menu;

	[SerializeField]
	public GameObject gameOver;

	[SerializeField]
	public GameObject custom;

	private void Update()
	{
		if (Input.GetKey(KeyCode.Return))
		{
			if (menu.activeSelf)
			{
				controller.HandlePlay_Main();
			}
			else if (gameOver.activeSelf)
			{
				controller.HandlePlay_GameOver();
			}
			else if (custom.activeSelf)
			{
				controller.HandlePlay_Custom();
			}
		}
	}
}
