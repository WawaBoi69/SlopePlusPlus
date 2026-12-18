public class Seed_Practice : Seed
{
	public Generation gen;

	public override string Indicator
	{
		get
		{
			return "Practice";
		}
	}

	public override string[] Triggers
	{
		get
		{
			return new string[2] { "Practice", "Practise" };
		}
	}

	public override void Setup()
	{
		base.Setup();
		gen.LapsComplete_reset = 4;
		gen.repeats_reset = 4;
		gen.SpeedUpCount_reset = 4;
		gen.LongWeight_reset = 0f;
		gen.PractiseSeed = true;
	}

	public override void Cleanup()
	{
		base.Cleanup();
		gen.LapsComplete_reset = 0;
		gen.repeats_reset = 1;
		gen.SpeedUpCount_reset = 0;
		gen.LongWeight_reset = 1f;
		gen.PractiseSeed = false;
	}
}
