public class Seed_NoHors : Seed
{
	public Generation gen;

	public override string Indicator
	{
		get
		{
			return "death to hors";
		}
	}

	public override string[] Triggers
	{
		get
		{
			return new string[1] { "death to hors" };
		}
	}

	public override void Setup()
	{
		base.Setup();
		gen.HorWeight = 0f;
	}

	public override void Cleanup()
	{
		base.Cleanup();
		gen.HorWeight = 1f;
	}
}
