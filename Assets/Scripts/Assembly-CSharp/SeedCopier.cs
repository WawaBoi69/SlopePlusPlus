using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SeedCopier : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public Generation gen;

	private string cached;

	public void CopyText()
	{
		string[] array = cached.Split(' ');
		if (array.Length > 1)
		{
			GUIUtility.systemCopyBuffer = array[1];
			GetComponent<Text>().text = "Copied!";
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		cached = GetComponent<Text>().text;
		GetComponent<Text>().text = "Click to Copy!";
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		GetComponent<Text>().text = cached;
	}
}
