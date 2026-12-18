public class Seed_GodMode : Seed
{
	public Generation gen;

	public override string Indicator
	{
		get
		{
			return "Invincible";
		}
	}

	public override string[] Triggers
	{
		get
		{
			return new string[1] { "Up Up Down Down Left Right Left Right B A" };
		}
	}

	public override void Setup()
	{
		base.Setup();
		gen.NoDeath = true;
	}

	public override void Cleanup()
	{
		base.Cleanup();
		gen.NoDeath = false;
	}
}
