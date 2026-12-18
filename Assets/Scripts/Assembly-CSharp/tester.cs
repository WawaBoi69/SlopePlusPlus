using System.IO;
using UnityEngine;

public class tester : MonoBehaviour
{
	public string fileName;

	public bool run;

	public headerStruct hs;

	private void Start()
	{
		FileStream fileStream = File.Open(Application.persistentDataPath + "/save0.rply", FileMode.Open);
		File.Open(Application.persistentDataPath + "/save0.rply", FileMode.Open);
		fileStream.Close();
	}

	private void Update()
	{
		if (run)
		{
			run = false;
			converter.singleton.convertToBasicHeader(Application.persistentDataPath + fileName);
		}
	}
}
