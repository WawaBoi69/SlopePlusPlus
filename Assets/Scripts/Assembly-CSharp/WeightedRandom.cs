using System;
using System.Collections.Generic;
using UnityEngine;

public static class WeightedRandom
{
	[Serializable]
	public class Entry
	{
		public string name;

		public float weight;
	}

	public static Entry GetWeightedRandom(List<Entry> entries)
	{
		float num = 0f;
		foreach (Entry entry in entries)
		{
			num += entry.weight;
		}
		float num2 = UnityEngine.Random.Range(0f, num);
		float num3 = 0f;
		foreach (Entry entry2 in entries)
		{
			num3 += entry2.weight;
			if (num2 < num3)
			{
				return entry2;
			}
		}
		return null;
	}
}
