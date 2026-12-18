using UnityEngine;
using UnityEngine.UI;

public class NSH : MonoBehaviour
{
	public GuiController ui;

	public Text Ghost;

	private bool loaded;

	public void ToggleGhost(Text input)
	{
		Physics.IgnoreLayerCollision(4, 8, input.text == "L");
		Physics.IgnoreLayerCollision(4, 9, input.text == "L");
		ui.MODIFIERS.Remove("(~'o')~");
		if (input.text == "L")
		{
			ui.MODIFIERS.Add("(~'o')~");
		}
	}

	public void SaveSettings()
	{
		bool loaded2 = loaded;
	}

	private void LoadSettings()
	{
		loaded = true;
	}
}
