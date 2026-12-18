using System.IO;

public static class StreamExtensions
{
	public static byte[] ReadAllBytes(this Stream instream)
	{
		if (instream is MemoryStream)
		{
			return ((MemoryStream)instream).ToArray();
		}
		using (MemoryStream memoryStream = new MemoryStream())
		{
			return memoryStream.ToArray();
		}
	}
}
