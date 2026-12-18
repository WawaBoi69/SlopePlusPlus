using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class SeedManager : MonoBehaviour
{
	public List<Seed> seeds = new List<Seed>();

	private void Start()
	{
		seeds = GetComponentsInChildren<Seed>().ToList();
	}

	public Seed CheckSeed(string input)
	{
		foreach (Seed seed in seeds)
		{
			if (seed.Triggers.Contains(input))
			{
				seed.Setup();
				return seed;
			}
		}
		return null;
	}

	public void Cleanup()
	{
		foreach (Seed seed in seeds)
		{
			seed.Cleanup();
		}
	}
}
