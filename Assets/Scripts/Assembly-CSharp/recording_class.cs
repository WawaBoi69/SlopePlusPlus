using System;
using System.Collections.Generic;
using System.Text;

[Serializable]
public class recording_class
{
	public int saveVersion;

	public int seed;

	public long startTime;

	public long endTime;

	public byte runType;

	public string run_name = "";

	public string date = "";

	public int score;

	public int deathFrame = -1;

	public int musicIndex;

	public float maxVelocity;

	public float avgVelocity;

	public float fiftySplit;

	public string key = "";

	public float hundredSplit;

	public int missedPoints;

	public bool collideDeath;

	public string deviceID = "";

	public string webglID = "";

	public bool imported;

	public float pfps;

	public float sens;

	public List<frame_data> inputs = new List<frame_data>();

	public List<idolObjectInfo> idols = new List<idolObjectInfo>();

	public List<dynamicObjectInfo> dynamics = new List<dynamicObjectInfo>();

	public List<int> speedUpFrames = new List<int>();

	public string versionNo;

	public string extraText;

	public bool isSpeedingUp(long TIME)
	{
		for (int i = 0; i < speedUpFrames.Count; i++)
		{
			if (TIME - inputs[speedUpFrames[i]].timeStamp <= 1500 && TIME - inputs[speedUpFrames[i]].timeStamp >= 0)
			{
				return true;
			}
		}
		return false;
	}

	public byte[] getBytes()
	{
		int num = 67;
		num = num + date.Length + deviceID.Length + versionNo.Length + extraText.Length + webglID.Length;
		num += 85 * inputs.Count;
		num += 24 * idols.Count;
		for (int i = 0; i < dynamics.Count; i++)
		{
			num = num + 24 + 12 * dynamics[i].frames.Count;
		}
		num += 4 * speedUpFrames.Count;
		byte[] array = new byte[num];
		int num2 = 0;
		BitConverter.GetBytes(saveVersion).CopyTo(array, 0);
		BitConverter.GetBytes(seed).CopyTo(array, 4);
		BitConverter.GetBytes(score).CopyTo(array, 8);
		BitConverter.GetBytes(deathFrame).CopyTo(array, 12);
		BitConverter.GetBytes(musicIndex).CopyTo(array, 16);
		BitConverter.GetBytes(maxVelocity).CopyTo(array, 20);
		BitConverter.GetBytes(avgVelocity).CopyTo(array, 24);
		BitConverter.GetBytes(fiftySplit).CopyTo(array, 28);
		BitConverter.GetBytes(hundredSplit).CopyTo(array, 32);
		BitConverter.GetBytes(missedPoints).CopyTo(array, 36);
		BitConverter.GetBytes(pfps).CopyTo(array, 40);
		BitConverter.GetBytes(sens).CopyTo(array, 44);
		BitConverter.GetBytes(startTime).CopyTo(array, 48);
		BitConverter.GetBytes(endTime).CopyTo(array, 56);
		array[64] = runType;
		array[65] = (byte)(collideDeath ? 1 : 0);
		array[66] = 0;
		num2 = 67;
		Encoding.UTF8.GetBytes(date).CopyTo(array, num2);
		num2 += date.Length;
		Encoding.UTF8.GetBytes(deviceID).CopyTo(array, num2);
		num2 += deviceID.Length;
		Encoding.UTF8.GetBytes(versionNo).CopyTo(array, num2);
		num2 += versionNo.Length;
		Encoding.UTF8.GetBytes(extraText).CopyTo(array, num2);
		num2 += extraText.Length;
		Encoding.UTF8.GetBytes(webglID).CopyTo(array, num2);
		num2 += webglID.Length;
		for (int j = 0; j < inputs.Count; j++)
		{
			inputs[j].getBytes().CopyTo(array, num2);
			num2 += 69;
		}
		for (int k = 0; k < idols.Count; k++)
		{
			idols[k].getBytes().CopyTo(array, num2);
			num2 += 24;
		}
		for (int l = 0; l < dynamics.Count; l++)
		{
			byte[] bytes = dynamics[l].getBytes();
			bytes.CopyTo(array, num2);
			num2 += bytes.Length;
		}
		for (int m = 0; m < speedUpFrames.Count; m++)
		{
			BitConverter.GetBytes(speedUpFrames[m]).CopyTo(array, num2);
			num2 += 4;
		}
		return array;
	}
}
