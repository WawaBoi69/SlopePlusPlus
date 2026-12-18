using System;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using UnityEngine;

public class converter : MonoBehaviour
{
	public static converter singleton;

	public FileStream lastRunStream;

	public FileStream pbRunStream;

	public asyncNotification notification;

	private void Start()
	{
		singleton = this;
	}

	private void Update()
	{
	}

	private string hashVersion1(byte[] data)
	{
		return hashFunctions.getHash(data);
	}

	private byte getDynamicMotionType(dynamicObjectInfo dynamic)
	{
		if (dynamic.objID == 12)
		{
			return 0;
		}
		if (dynamic.objID == 13 || dynamic.objID == 14 || dynamic.objID == 15)
		{
			return 1;
		}
		return 3;
	}

	public void CreateVersion1FileFromRC(recording_class rc, string pathName, int fileLoc = -3)
	{
		try
		{
			int num = 85;
			int num2 = rc.run_name.Length + rc.date.Length + rc.deviceID.Length + rc.webglID.Length + rc.versionNo.Length + rc.extraText.Length + 64 + 7;
			num += num2;
			num += 61 * rc.inputs.Count;
			num += 24 * rc.idols.Count;
			num += 28 * rc.inputs.Count;
			int num3 = 0;
			for (int i = 0; i < rc.dynamics.Count; i++)
			{
				num3 += rc.dynamics[i].frames.Count;
				num = ((getDynamicMotionType(rc.dynamics[i]) == 3) ? (num + 24 + 12 * rc.dynamics[i].frames.Count) : (num + 24 + 4 * rc.dynamics[i].frames.Count));
			}
			num += 4 * rc.speedUpFrames.Count;
			byte[] array = new byte[num];
			array[0] = 4;
			array[1] = 23;
			array[2] = 4;
			array[3] = 23;
			array[4] = 4;
			array[5] = 23;
			rc.saveVersion = 1;
			BitConverter.GetBytes(rc.saveVersion).CopyTo(array, 6);
			BitConverter.GetBytes(num2).CopyTo(array, 10);
			int count = rc.inputs.Count;
			BitConverter.GetBytes(count).CopyTo(array, 14);
			BitConverter.GetBytes(rc.speedUpFrames.Count).CopyTo(array, 18);
			BitConverter.GetBytes(rc.seed).CopyTo(array, 22);
			BitConverter.GetBytes(rc.startTime).CopyTo(array, 26);
			BitConverter.GetBytes(rc.endTime).CopyTo(array, 34);
			array[42] = rc.runType;
			BitConverter.GetBytes(rc.score).CopyTo(array, 43);
			BitConverter.GetBytes(rc.deathFrame).CopyTo(array, 47);
			BitConverter.GetBytes(rc.musicIndex).CopyTo(array, 51);
			BitConverter.GetBytes(rc.maxVelocity).CopyTo(array, 55);
			BitConverter.GetBytes(rc.avgVelocity).CopyTo(array, 59);
			BitConverter.GetBytes(rc.fiftySplit).CopyTo(array, 63);
			BitConverter.GetBytes(rc.hundredSplit).CopyTo(array, 67);
			BitConverter.GetBytes(rc.missedPoints).CopyTo(array, 71);
			BitConverter.GetBytes(rc.collideDeath).CopyTo(array, 75);
			BitConverter.GetBytes(rc.imported).CopyTo(array, 76);
			BitConverter.GetBytes(rc.pfps).CopyTo(array, 77);
			BitConverter.GetBytes(rc.sens).CopyTo(array, 81);
			int num4 = 85;
			Encoding.UTF8.GetBytes(rc.run_name).CopyTo(array, num4);
			num4 += rc.run_name.Length;
			array[num4] = 0;
			num4++;
			Encoding.UTF8.GetBytes(rc.date).CopyTo(array, num4);
			num4 += rc.date.Length;
			array[num4] = 0;
			num4++;
			Encoding.UTF8.GetBytes(rc.deviceID).CopyTo(array, num4);
			num4 += rc.deviceID.Length;
			array[num4] = 0;
			num4++;
			Encoding.UTF8.GetBytes(rc.webglID).CopyTo(array, num4);
			num4 += rc.webglID.Length;
			array[num4] = 0;
			num4++;
			Encoding.UTF8.GetBytes(rc.versionNo).CopyTo(array, num4);
			num4 += rc.versionNo.Length;
			array[num4] = 0;
			num4++;
			Encoding.UTF8.GetBytes(rc.extraText).CopyTo(array, num4);
			num4 += rc.extraText.Length;
			array[num4] = 0;
			num4++;
			int index = num4;
			num4 += 64;
			array[num4] = 0;
			num4++;
			int num5 = num4;
			num4 += count * 28;
			for (int j = 0; j < rc.speedUpFrames.Count; j++)
			{
				BitConverter.GetBytes(rc.speedUpFrames[j]).CopyTo(array, num4);
				num4 += 4;
			}
			for (int k = 0; k < rc.idols.Count; k++)
			{
				BitConverter.GetBytes(rc.idols[k].spawnFrame).CopyTo(array, num4);
				BitConverter.GetBytes(rc.idols[k].despawnFrame).CopyTo(array, num4 + 4);
				BitConverter.GetBytes(rc.idols[k].posX).CopyTo(array, num4 + 8);
				BitConverter.GetBytes(rc.idols[k].posY).CopyTo(array, num4 + 12);
				BitConverter.GetBytes(rc.idols[k].posZ).CopyTo(array, num4 + 16);
				BitConverter.GetBytes(rc.idols[k].objID).CopyTo(array, num4 + 20);
				num4 += 24;
			}
			for (int l = 0; l < rc.dynamics.Count; l++)
			{
				BitConverter.GetBytes(rc.dynamics[l].spawnFrame).CopyTo(array, num4);
				BitConverter.GetBytes(rc.dynamics[l].despawnFrame).CopyTo(array, num4 + 4);
				BitConverter.GetBytes(rc.dynamics[l].posX).CopyTo(array, num4 + 8);
				BitConverter.GetBytes(rc.dynamics[l].posY).CopyTo(array, num4 + 12);
				BitConverter.GetBytes(rc.dynamics[l].posZ).CopyTo(array, num4 + 16);
				BitConverter.GetBytes(rc.dynamics[l].objID).CopyTo(array, num4 + 20);
				num4 += 24;
			}
			int num6 = 0;
			for (int m = 0; m < rc.inputs.Count; m++)
			{
				BitConverter.GetBytes(num4).CopyTo(array, num5);
				BitConverter.GetBytes(rc.inputs[m].timeStamp).CopyTo(array, num5 + 4);
				BitConverter.GetBytes(rc.inputs[m].TrailTime).CopyTo(array, num5 + 12);
				BitConverter.GetBytes(rc.inputs[m].x).CopyTo(array, num5 + 16);
				BitConverter.GetBytes(rc.inputs[m].y).CopyTo(array, num5 + 20);
				BitConverter.GetBytes(rc.inputs[m].z).CopyTo(array, num5 + 24);
				num5 += 28;
				BitConverter.GetBytes(rc.inputs[m].rx).CopyTo(array, num4);
				BitConverter.GetBytes(rc.inputs[m].ry).CopyTo(array, num4 + 4);
				BitConverter.GetBytes(rc.inputs[m].rz).CopyTo(array, num4 + 8);
				BitConverter.GetBytes(rc.inputs[m].rw).CopyTo(array, num4 + 12);
				BitConverter.GetBytes(rc.inputs[m].activations).CopyTo(array, num4 + 16);
				BitConverter.GetBytes(rc.inputs[m].cx).CopyTo(array, num4 + 17);
				BitConverter.GetBytes(rc.inputs[m].cy).CopyTo(array, num4 + 21);
				BitConverter.GetBytes(rc.inputs[m].cz).CopyTo(array, num4 + 25);
				BitConverter.GetBytes(rc.inputs[m].fov).CopyTo(array, num4 + 29);
				BitConverter.GetBytes(rc.inputs[m].crx).CopyTo(array, num4 + 33);
				BitConverter.GetBytes(rc.inputs[m].cry).CopyTo(array, num4 + 37);
				BitConverter.GetBytes(rc.inputs[m].crz).CopyTo(array, num4 + 41);
				BitConverter.GetBytes(rc.inputs[m].crw).CopyTo(array, num4 + 45);
				BitConverter.GetBytes(rc.inputs[m].veloZ).CopyTo(array, num4 + 49);
				BitConverter.GetBytes(rc.inputs[m].score).CopyTo(array, num4 + 53);
				BitConverter.GetBytes(rc.inputs[m].missedPoint).CopyTo(array, num4 + 57);
				num4 += 61;
				for (int n = 0; n < rc.dynamics.Count; n++)
				{
					if (rc.dynamics[n].spawnFrame <= m && (m < rc.dynamics[n].despawnFrame || rc.dynamics[n].despawnFrame == -1) && m - rc.dynamics[n].spawnFrame < rc.dynamics[n].frames.Count)
					{
						num6++;
						dynamicFrame dynamicFrame2 = rc.dynamics[n].frames[m - rc.dynamics[n].spawnFrame];
						switch (getDynamicMotionType(rc.dynamics[n]))
						{
						case 0:
							BitConverter.GetBytes(dynamicFrame2.posX).CopyTo(array, num4);
							num4 += 4;
							break;
						case 1:
							BitConverter.GetBytes(dynamicFrame2.posY).CopyTo(array, num4);
							num4 += 4;
							break;
						case 2:
							BitConverter.GetBytes(dynamicFrame2.posZ).CopyTo(array, num4);
							num4 += 4;
							break;
						default:
							BitConverter.GetBytes(dynamicFrame2.posX).CopyTo(array, num4);
							BitConverter.GetBytes(dynamicFrame2.posY).CopyTo(array, num4 + 4);
							BitConverter.GetBytes(dynamicFrame2.posZ).CopyTo(array, num4 + 8);
							num4 += 12;
							break;
						}
					}
				}
			}
			string s = hashVersion1(array);
			Encoding.UTF8.GetBytes(s).CopyTo(array, index);
			if (fileLoc == -1 && lastRunStream != null)
			{
				notification.unregisterSaveAction();
				lastRunStream.Close();
			}
			if (fileLoc == -2 && pbRunStream != null)
			{
				notification.unregisterSaveAction();
				pbRunStream.Close();
			}
			FileStream fileStream = File.Open(pathName, FileMode.Create);
			if (fileLoc == -1)
			{
				lastRunStream = fileStream;
			}
			if (fileLoc == -2)
			{
				pbRunStream = fileStream;
			}
			fileStream.Write(array, 0, array.Length);
			fileStream.Close();
			if (fileLoc == -1)
			{
				lastRunStream = null;
			}
			if (fileLoc == -2)
			{
				pbRunStream = null;
			}
		}
		catch (Exception message)
		{
			MonoBehaviour.print(message);
		}
	}

	public void convertVersion0ToVersion1(string path)
	{
		try
		{
			recording_class rc = new recording_class();
			try
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = new FileStream(path, FileMode.Open);
				rc = binaryFormatter.Deserialize(fileStream) as recording_class;
				fileStream.Close();
			}
			catch (Exception message)
			{
				MonoBehaviour.print(message);
			}
			CreateVersion1FileFromRC(rc, path);
		}
		catch (Exception message2)
		{
			MonoBehaviour.print(message2);
		}
	}

	public void convertToBasicHeader(string path)
	{
		BinaryFormatter binaryFormatter = new BinaryFormatter();
		FileStream fileStream = new FileStream(path, FileMode.Open);
		recording_class recording_class2 = binaryFormatter.Deserialize(fileStream) as recording_class;
		fileStream.Close();
		int num = recording_class2.run_name.Length + recording_class2.date.Length + recording_class2.deviceID.Length + recording_class2.webglID.Length + recording_class2.versionNo.Length + recording_class2.extraText.Length + recording_class2.key.Length + 7;
		byte[] array = new byte[89 + num];
		array[0] = 4;
		array[1] = 23;
		array[2] = 4;
		array[3] = 23;
		array[4] = 4;
		array[5] = 23;
		BitConverter.GetBytes(recording_class2.saveVersion).CopyTo(array, 6);
		BitConverter.GetBytes(num).CopyTo(array, 10);
		BitConverter.GetBytes((long)recording_class2.inputs.Count).CopyTo(array, 14);
		BitConverter.GetBytes(recording_class2.seed).CopyTo(array, 22);
		BitConverter.GetBytes(recording_class2.startTime).CopyTo(array, 26);
		BitConverter.GetBytes(recording_class2.endTime).CopyTo(array, 34);
		array[42] = recording_class2.runType;
		BitConverter.GetBytes(recording_class2.score).CopyTo(array, 43);
		BitConverter.GetBytes(recording_class2.deathFrame).CopyTo(array, 47);
		BitConverter.GetBytes(recording_class2.musicIndex).CopyTo(array, 51);
		BitConverter.GetBytes(recording_class2.maxVelocity).CopyTo(array, 55);
		BitConverter.GetBytes(recording_class2.avgVelocity).CopyTo(array, 59);
		BitConverter.GetBytes(recording_class2.fiftySplit).CopyTo(array, 63);
		BitConverter.GetBytes(recording_class2.hundredSplit).CopyTo(array, 67);
		BitConverter.GetBytes(recording_class2.missedPoints).CopyTo(array, 71);
		BitConverter.GetBytes(recording_class2.collideDeath).CopyTo(array, 75);
		BitConverter.GetBytes(recording_class2.imported).CopyTo(array, 76);
		BitConverter.GetBytes(recording_class2.pfps).CopyTo(array, 77);
		BitConverter.GetBytes(recording_class2.sens).CopyTo(array, 81);
		int num2 = 85;
		Encoding.UTF8.GetBytes(recording_class2.run_name).CopyTo(array, num2);
		num2 += recording_class2.run_name.Length;
		array[num2] = 0;
		num2++;
		Encoding.UTF8.GetBytes(recording_class2.date).CopyTo(array, num2);
		num2 += recording_class2.date.Length;
		array[num2] = 0;
		num2++;
		Encoding.UTF8.GetBytes(recording_class2.deviceID).CopyTo(array, num2);
		num2 += recording_class2.deviceID.Length;
		array[num2] = 0;
		num2++;
		Encoding.UTF8.GetBytes(recording_class2.webglID).CopyTo(array, num2);
		num2 += recording_class2.webglID.Length;
		array[num2] = 0;
		num2++;
		Encoding.UTF8.GetBytes(recording_class2.versionNo).CopyTo(array, num2);
		num2 += recording_class2.versionNo.Length;
		array[num2] = 0;
		num2++;
		Encoding.UTF8.GetBytes(recording_class2.extraText).CopyTo(array, num2);
		num2 += recording_class2.extraText.Length;
		array[num2] = 0;
		num2++;
		Encoding.UTF8.GetBytes(recording_class2.key).CopyTo(array, num2);
		num2 += recording_class2.key.Length;
		array[num2] = 0;
		num2++;
		FileStream fileStream2 = File.Open(Application.persistentDataPath + "/testHeader.rply", FileMode.Create);
		fileStream2.Write(array, 0, array.Length);
		fileStream2.Close();
	}
}
