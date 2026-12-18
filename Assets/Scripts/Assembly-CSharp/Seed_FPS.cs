using UnityEngine;

public class Seed_FPS : Seed
{
	public Camera MainCam;

	public GameObject FPSCam;

	public override string Indicator
	{
		get
		{
			return "FPS";
		}
	}

	public override string[] Triggers
	{
		get
		{
			return new string[1] { "FPS" };
		}
	}

	public override void Setup()
	{
		base.Setup();
		MainCam.enabled = false;
		FPSCam.SetActive(true);
		recorder.singleton.camera = FPSCam.GetComponent<Camera>();
		Cursor.lockState = CursorLockMode.Locked;
		Cursor.visible = false;
	}

	public override void Cleanup()
	{
		base.Cleanup();
		MainCam.enabled = true;
		FPSCam.SetActive(false);
		recorder.singleton.camera = MainCam;
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
	}
}
