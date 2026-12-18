using UnityEngine;

public class Seed_Pentablocks : Seed
{
	public Camera MainCam;

	public GameObject TopdownCam;

	public override string Indicator
	{
		get
		{
			return "pentablocks?";
		}
	}

	public override string[] Triggers
	{
		get
		{
			return new string[1] { "pentablocks?" };
		}
	}

	public override void Setup()
	{
		base.Setup();
		MainCam.enabled = false;
		recorder.singleton.camera = TopdownCam.GetComponent<Camera>();
		TopdownCam.SetActive(true);
	}

	public override void Cleanup()
	{
		base.Cleanup();
		MainCam.enabled = true;
		recorder.singleton.camera = MainCam;
		TopdownCam.SetActive(false);
	}
}
