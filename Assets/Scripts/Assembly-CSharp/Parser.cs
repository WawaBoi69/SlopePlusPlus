using System.Collections.Generic;
using System.Text.RegularExpressions;

public static class Parser
{
	public static List<string> ParseObstacles(string input)
	{
		List<string> list = new List<string>();
		input = input.ToLower();
		input = input.Replace(" ", string.Empty);
		MatchCollection matchCollection = new Regex("([^,\\[\\]-]+)(?:-(\\d+))?|\\[([^]]+)\\]-(\\d+)").Matches(input);
		bool flag = false;
		foreach (Match item in matchCollection)
		{
			if (flag)
			{
				break;
			}
			if (item.Groups[3].Success)
			{
				string value = item.Groups[3].Value;
				int num = int.Parse(item.Groups[4].Value);
				if (num <= 0)
				{
					list.Add("#");
					List<string> collection = ParseObstacles(value);
					list.AddRange(collection);
					flag = true;
					continue;
				}
				List<string> list2 = ParseObstacles(value);
				for (int i = 0; i < num; i++)
				{
					list.AddRange(list2);
				}
				if (list2.Contains("#"))
				{
					flag = true;
				}
				continue;
			}
			string value2 = item.Groups[1].Value;
			int num2 = ((!item.Groups[2].Success) ? 1 : int.Parse(item.Groups[2].Value));
			if (num2 <= 0)
			{
				list.Add("#");
				list.Add(value2);
				flag = true;
			}
			else
			{
				for (int j = 0; j < num2; j++)
				{
					list.Add(value2);
				}
			}
		}
		return list;
	}
}
