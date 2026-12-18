using UnityEngine;

public class hudToggle : MonoBehaviour
{
	public Transform hud;

	public GameObject[] uielements;

	public GameObject[] conditionalUiElements;

	public GUIText[] texts;

	public Color disabledColor;

	private Color[] previousColors;

	private bool[] previousEnables;

	private int hudState;

	private bool hudOn = true;

	public KeyCode toggleKey;

	private void Start()
	{
		saveColors();
		updateConditionals();
	}

	private void saveColors()
	{
		if (previousColors != null)
		{
			return;
		}
		previousColors = new Color[texts.Length];
		for (int i = 0; i < texts.Length; i++)
		{
			if (texts[i] != null)
			{
				previousColors[i] = texts[i].color;
			}
		}
	}

	private void updateConditionals()
	{
		if (previousEnables == null)
		{
			previousEnables = new bool[conditionalUiElements.Length];
		}
		for (int i = 0; i < conditionalUiElements.Length; i++)
		{
			previousEnables[i] = conditionalUiElements[i].activeInHierarchy;
		}
	}

	public void onRunStart()
	{
		updateConditionals();
		if (hudState == 2)
		{
			setUiElements(false);
			setHud(false);
		}
	}

	public void onRunEnd()
	{
		setUiElements(true);
	}

		private void setUiElements(bool state)
	{
		saveColors();
			GameObject[] array = uielements;
			for (int i = 0; i < array.Length; i++)
			{
				array[i].SetActive(state);
			}
			for (int j = 0; j < texts.Length; j++)
			{
				if (texts[j] == null)
				{
					continue;
				}
				if (state)
				{
					texts[j].color = previousColors[j];
				}
				else
				{
					texts[j].color = disabledColor;
				}
			}
		}

	private void setHud(bool state)
	{
		if (state)
		{
			hud.rotation = Quaternion.Euler(Vector3.zero);
		}
		else
		{
			hud.rotation = Quaternion.Euler(0f, 90f, 0f);
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(toggleKey))
		{
			hudState = (hudState + 1) % 3;
			if (hudState == 0)
			{
				setHud(true);
				setUiElements(true);
			}
			else if (hudState == 1)
			{
				setHud(false);
			}
			else
			{
				setUiElements(false);
			}
		}
	}
}
