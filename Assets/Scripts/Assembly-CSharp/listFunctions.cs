using System.Collections.Generic;

public static class listFunctions
{
	public static void copyTo<T>(List<T> destination, List<T> source)
	{
		if (destination == null)
		{
			destination = new List<T>();
		}
		destination.Clear();
		for (int i = 0; i < source.Count; i++)
		{
			destination.Add(source[i]);
		}
	}
}
