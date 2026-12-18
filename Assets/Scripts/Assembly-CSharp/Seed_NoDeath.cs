using UnityEngine;

public class Seed_NoDeath : Seed
{
	public override string Indicator
	{
		get
		{
			return "GOD MODE";
		}
	}

	public override string[] Triggers
	{
		get
		{
			return new string[1] { "^^vv<><>ba" };
		}
	}

	public override void Setup()
	{
		base.Setup();
		Physics.IgnoreLayerCollision(4, 8, true);
	}

	public override void Cleanup()
	{
		base.Cleanup();
		Physics.IgnoreLayerCollision(4, 8, false);
	}
}
