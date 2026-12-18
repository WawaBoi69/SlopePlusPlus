public class Seed_Trehors : Seed
{
	public Generation gen;

	public override string Indicator
	{
		get
		{
			return "trehor hell";
		}
	}

	public override string[] Triggers
	{
		get
		{
			return new string[1] { "trehor hell" };
		}
	}

	public override void Setup()
	{
		base.Setup();
		gen.VertsWeight = 0f;
		gen.DeathTunnelWeight = 0f;
	}

	public override void Cleanup()
	{
		base.Cleanup();
		gen.VertsWeight = 1f;
		gen.DeathTunnelWeight = 1f;
	}
}
