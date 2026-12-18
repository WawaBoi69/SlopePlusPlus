using System.Security.Cryptography;

public static class hashFunctions
{
	public static string getHash(byte[] data)
	{
		return hashToString(new SHA256Managed().ComputeHash(data));
	}

	public static string hashToString(byte[] hash)
	{
		string text = "";
		foreach (byte b in hash)
		{
			text += b.ToString("x2");
		}
		return text;
	}
}
