using UnityEngine;
using UnityEngine.UI;

public class NoSettingsHere : MonoBehaviour
{
	public GuiController UIController;

	[Space(15f)]
	public GUIText ScoreText;

	[Space(15f)]
	public GameObject NoSettingsPanel;

	public GameObject LeftButton;

	public GameObject MiddleButton;

	public GameObject RightButton;

	public Text LeftButtonText;

	public Text MiddleButtonText;

	public Text RightButtonText;

	private void Start()
	{
		LeftButton.SetActive(false);
		MiddleButton.SetActive(false);
		RightButton.SetActive(false);
		LeftButton.GetComponent<Button>().onClick.AddListener(() =>
		{
			OnButtonClick(LeftButtonText, "4");
		});
		MiddleButton.GetComponent<Button>().onClick.AddListener(() =>
		{
			OnButtonClick(MiddleButtonText, "1");
		});
		RightButton.GetComponent<Button>().onClick.AddListener(() =>
		{
			OnButtonClick(RightButtonText, "7");
		});
	}

	private void Update()
	{
		if (UIController.InGame)
		{
			LeftButton.SetActive(false);
			MiddleButton.SetActive(false);
			RightButton.SetActive(false);
			if (ScoreText.text == "4" || LeftButtonText.color == Color.green)
			{
				LeftButton.SetActive(true);
			}
			if ((LeftButtonText.color == Color.green && ScoreText.text == "1") || MiddleButtonText.color == Color.green)
			{
				MiddleButton.SetActive(true);
			}
			if ((MiddleButtonText.color == Color.green && ScoreText.text == "7") || RightButtonText.color == Color.green)
			{
				RightButton.SetActive(true);
			}
		}
		if (LeftButtonText.color == Color.green && MiddleButtonText.color == Color.green && RightButtonText.color == Color.green)
		{
			NoSettingsPanel.SetActive(true);
		}
	}

	private void OnButtonClick(Text buttonText, string newText)
	{
		buttonText.text = newText;
		buttonText.color = Color.green;
	}
}
