using UnityEngine;
using UnityEngine.UI;

public class Seed_Debug : Seed
{
	public Text DebugEnabledToggle;

	public GameObject DebugMenu;

	public override string Indicator
	{
		get
		{
			return "";
		}
	}

	public override string[] Triggers
	{
		get
		{
			return new string[1] { "debugdebugdebugdebugdebug" };
		}
	}

	public override bool Illegitimate
	{
		get
		{
			return false;
		}
	}

	public override void Setup()
	{
		base.Setup();
		DebugMenu.SetActive(true);
	}

	public override void Cleanup()
	{
		base.Cleanup();
		DebugMenu.SetActive(DebugEnabledToggle.text == "L");
	}
}
