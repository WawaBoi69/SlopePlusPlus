using UnityEngine;
using UnityEngine.UI;

public class loadingTextScript : MonoBehaviour
{
	private float t;

	public float timeBetweenUpdates;

	public string[] strings;

	private Text text;

	[HideInInspector]
	public int i;

	private void Start()
	{
		text = base.gameObject.GetComponent<Text>();
	}

	private void Update()
	{
		if (strings.Length == 0)
		{
			MonoBehaviour.print(base.name);
		}
		t += Time.deltaTime;
		if (t >= timeBetweenUpdates)
		{
			t = 0f;
			i = (i + 1) % strings.Length;
			text.text = strings[i];
		}
	}
}
