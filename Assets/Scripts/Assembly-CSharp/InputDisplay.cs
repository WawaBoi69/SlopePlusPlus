using UnityEngine;
using UnityEngine.UI;

public class InputDisplay : MonoBehaviour
{
	[SerializeField]
	public GameObject W;

	[SerializeField]
	public GameObject A;

	[SerializeField]
	public GameObject S;

	[SerializeField]
	public GameObject D;

	public GuiController controller;

	public void SetTransparency(GameObject obj, bool isPressed)
	{
		Image component = obj.GetComponent<Image>();
		Text component2 = obj.transform.GetChild(0).GetComponent<Text>();
		if (isPressed)
		{
			component.color = new Color(component.color.r, 1f, component.color.b, 1f);
			component2.color = new Color(component2.color.r, 1f, component2.color.b, 1f);
		}
		else
		{
			component.color = new Color(component.color.r, 0.4f, component.color.b, 150f / 255f);
			component2.color = new Color(component2.color.r, 0.4f, component2.color.b, 150f / 255f);
		}
	}

	private void SetKeys(bool wasd)
	{
		W.transform.GetChild(0).GetComponent<Text>().text = ((!wasd) ? ">" : "W");
		W.transform.GetChild(0).GetComponent<Text>().transform.rotation = Quaternion.Euler(0f, 0f, (!wasd) ? 90 : 0);
		A.transform.GetChild(0).GetComponent<Text>().text = ((!wasd) ? "<" : "A");
		S.transform.GetChild(0).GetComponent<Text>().text = ((!wasd) ? ">" : "S");
		S.transform.GetChild(0).GetComponent<Text>().transform.rotation = Quaternion.Euler(0f, 0f, (!wasd) ? (-90) : 0);
		D.transform.GetChild(0).GetComponent<Text>().text = ((!wasd) ? ">" : "D");
	}

	private void Update()
	{
		if (!controller.runIsFromGallery)
		{
			bool key = Input.GetKey(KeyCode.W);
			bool key2 = Input.GetKey(KeyCode.S);
			bool key3 = Input.GetKey(KeyCode.UpArrow);
			bool key4 = Input.GetKey(KeyCode.DownArrow);
			float axisRaw = Input.GetAxisRaw("Horizontal");
			SetTransparency(W, key | key3);
			SetTransparency(A, axisRaw == -1f);
			SetTransparency(S, key2 | key4);
			SetTransparency(D, axisRaw == 1f);
		}
	}
}
