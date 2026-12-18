using System;

[Serializable]
public class dynamicFrame
{
	public float posX;

	public float posY;

	public float posZ;

	public byte[] getBytes()
	{
		byte[] array = new byte[12];
		BitConverter.GetBytes(posX).CopyTo(array, 0);
		BitConverter.GetBytes(posY).CopyTo(array, 4);
		BitConverter.GetBytes(posZ).CopyTo(array, 8);
		return array;
	}
}
