using UnityEngine;

public class Seed_Ghost : Seed
{
	public override string Indicator
	{
		get
		{
			return "(~'o')~";
		}
	}

	public override string[] Triggers
	{
		get
		{
			return new string[1] { "(~'o')~" };
		}
	}

	public override void Setup()
	{
		base.Setup();
		Physics.IgnoreLayerCollision(4, 8, true);
		Physics.IgnoreLayerCollision(4, 9, true);
	}

	public override void Cleanup()
	{
		base.Cleanup();
		Physics.IgnoreLayerCollision(4, 8, false);
		Physics.IgnoreLayerCollision(4, 9, false);
	}
}
