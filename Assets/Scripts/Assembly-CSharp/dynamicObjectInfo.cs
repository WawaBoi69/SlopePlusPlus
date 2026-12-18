using System;
using System.Collections.Generic;

[Serializable]
public class dynamicObjectInfo
{
	public int spawnFrame = -1;

	public int despawnFrame = -1;

	public float posX;

	public float posY;

	public float posZ;

	public int objID;

	public List<dynamicFrame> frames = new List<dynamicFrame>();

	public byte[] getBytes()
	{
		byte[] array = new byte[24 + frames.Count * 12];
		BitConverter.GetBytes(spawnFrame).CopyTo(array, 0);
		BitConverter.GetBytes(despawnFrame).CopyTo(array, 4);
		BitConverter.GetBytes(posX).CopyTo(array, 8);
		BitConverter.GetBytes(posY).CopyTo(array, 12);
		BitConverter.GetBytes(posZ).CopyTo(array, 16);
		BitConverter.GetBytes(objID).CopyTo(array, 20);
		int num = 24;
		for (int i = 0; i < frames.Count; i++)
		{
			frames[i].getBytes().CopyTo(array, num);
			num += 12;
		}
		return array;
	}
}
