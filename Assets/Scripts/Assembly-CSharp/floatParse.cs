using UnityEngine;

public static class floatParse
{
	private static bool isDigit(char c)
	{
		if (c != '0' && c != '1' && c != '2' && c != '3' && c != '4' && c != '5' && c != '6' && c != '7' && c != '8')
		{
			return c == '9';
		}
		return true;
	}

	private static int parseDigit(char c)
	{
		switch (c)
		{
		case '0':
			return 0;
		case '1':
			return 1;
		case '2':
			return 2;
		case '3':
			return 3;
		case '4':
			return 4;
		case '5':
			return 5;
		case '6':
			return 6;
		case '7':
			return 7;
		case '8':
			return 8;
		case '9':
			return 9;
		default:
			return -1;
		}
	}

	public static bool parse(string s, out float result)
	{
		float num = 0f;
		float num2 = 0f;
		int num3 = -1;
		for (int i = 0; i < s.Length; i++)
		{
			if (!isDigit(s[i]) && s[i] != '.' && s[i] != ',' && (i != 0 || s[i] != '-'))
			{
				result = -1f;
				return false;
			}
			if (isDigit(s[i]))
			{
				if (num3 == -1)
				{
					num *= 10f;
					num += (float)parseDigit(s[i]);
				}
				else
				{
					num2 += Mathf.Pow(10f, num3 - i) * (float)parseDigit(s[i]);
				}
			}
			if (s[i] == '.' || s[i] == ',')
			{
				if (num3 != -1)
				{
					result = -1f;
					return false;
				}
				num3 = i;
			}
		}
		result = num + num2;
		if (s.Length != 0 && s[0] == '-')
		{
			result *= -1f;
		}
		return true;
	}
}
