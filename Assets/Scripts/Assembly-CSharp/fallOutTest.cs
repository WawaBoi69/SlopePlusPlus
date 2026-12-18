using System;
using UnityEngine;

public class fallOutTest : MonoBehaviour
{
	private void Start()
	{
		MonoBehaviour.print(Application.streamingAssetsPath);
		DateTime now = DateTime.Now;
		new DateTimeOffset(now);
	}

	public void OnTriggerEnter(Collider other)
	{
	}
}
