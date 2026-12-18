using UnityEngine;

public class Seed_Void : Seed
{
	public MonoBehaviour BuildingsFSM;

	public override string Indicator
	{
		get
		{
			return "V\u0334\u030d\u031f\u0348o\u0337\u034b\u0313\u030b\u0355i\u0337\u035b\u0360\u0322\u0324d\u0334\u0300\u030d\u035c";
		}
	}

	public override string[] Triggers
	{
		get
		{
			return new string[1] { "BJLEM:90" };
		}
	}

	public override void Setup()
	{
		base.Setup();
		BuildingsFSM.enabled = false;
	}

	public override void Cleanup()
	{
		base.Cleanup();
		BuildingsFSM.enabled = true;
	}
}
