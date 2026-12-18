using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class reader : MonoBehaviour
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CisCurrentVersionAsync_003Ed__25 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<int> _003C_003Et__builder;

		public string path;

		public reader _003C_003E4__this;

		private TaskAwaiter<int> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			reader reader2 = _003C_003E4__this;
			int result;
			try
			{
				TaskAwaiter<int> awaiter;
				if (num == 0)
				{
					awaiter = _003C_003Eu__1;
					_003C_003Eu__1 = default(TaskAwaiter<int>);
					num = (_003C_003E1__state = -1);
					goto IL_009e;
				}
				if (File.Exists(path))
				{
					FileStream fileStream = File.Open(path, FileMode.Open);
					byte[] array = new byte[10];
					fileStream.Read(array, 0, 10);
					fileStream.Close();
					awaiter = reader2.isCurrentVersionAsync(array).GetAwaiter();
					if (!awaiter.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = awaiter;
						_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
						return;
					}
					goto IL_009e;
				}
				result = -1;
				goto end_IL_000e;
				IL_009e:
				result = awaiter.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CisCurrentVersionAsync_003Ed__26 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncTaskMethodBuilder<int> _003C_003Et__builder;

		public byte[] data;

		private void MoveNext()
		{
			int result;
			try
			{
				result = ((data[0] == 4) ? ((data[1] == 23) ? ((data[2] == 4) ? ((data[3] == 23) ? ((data[4] == 4) ? ((data[5] == 23) ? BitConverter.ToInt32(data, 6) : 0) : 0) : 0) : 0) : 0) : 0);
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private FileStream currentStream;

	public int[] frameStartByte;

	public int[] speedupIndices;

	public long[] frameTimeStamp;

	public float[] frameTrailTime;

	public Vector3[] framePositions;

	public idolObjectInfo[] objectTable;

	public byte[] dynamicMotionTable;

	public int dynamicStartIndex;

	private long LAG_THRESHOLD = 35L;

	private int[] dynamicIDs = new int[6] { 0, 12, 13, 14, 15, 40 };

	private void writeHashIntoVersion1(string path)
	{
		if (File.Exists(path))
		{
			FileStream fileStream = File.Open(path, FileMode.Open);
			byte[] array = new byte[fileStream.Length];
			fileStream.Read(array, 0, array.Length);
			int num = BitConverter.ToInt32(array, 10);
			int num2 = 85 + num - 65;
			for (int i = 0; i < 64; i++)
			{
				array[num2 + i] = 0;
			}
			string hash = hashFunctions.getHash(array);
			Encoding.UTF8.GetBytes(hash).CopyTo(array, num2);
			fileStream.Close();
			fileStream = File.Open(path, FileMode.Create);
			fileStream.Write(array, 0, array.Length);
			fileStream.Close();
		}
	}

	public bool isSpeedingUp(long time)
	{
		for (int i = 0; i < speedupIndices.Length; i++)
		{
			if (time - frameTimeStamp[speedupIndices[i]] <= 1500 && time - frameTimeStamp[speedupIndices[i]] >= 0)
			{
				return true;
			}
		}
		return false;
	}

	public long getTimeStamp(int frame)
	{
		return frameTimeStamp[frame];
	}

	public bool getFrameInfo(long currentTime, List<idolObjectInfo> idols, List<idolObjectInfo> dynamics, List<Vector3> dynamicPositions, out frame_data f0, out frame_data f1, out int pos)
	{
		bool result = false;
		int num = -1;
		for (int i = 0; i < frameTimeStamp.Length; i++)
		{
			if (frameTimeStamp[i] > currentTime)
			{
				num = i - 1;
				break;
			}
		}
		if (num < 0)
		{
			num = frameTimeStamp.Length - 2;
			result = true;
		}
		pos = num;
		int num2 = num + 1;
		if (num2 >= frameTimeStamp.Length)
		{
			num2 = frameTimeStamp.Length - 1;
		}
		idols.Clear();
		dynamics.Clear();
		dynamicPositions.Clear();
		int num3 = -1;
		int num4 = 0;
		int num5 = 0;
		for (int j = 0; j < objectTable.Length; j++)
		{
			int spawnFrame = objectTable[j].spawnFrame;
			num3 = objectTable[j].despawnFrame;
			if (num >= spawnFrame && (num < num3 || num3 == -1))
			{
				if (j < dynamicStartIndex)
				{
					idols.Add(objectTable[j]);
				}
				else
				{
					dynamics.Add(objectTable[j]);
					num5 = ((dynamicMotionTable[j - dynamicStartIndex] == 3) ? (num5 + 12) : (num5 + 4));
				}
			}
			if (num2 >= spawnFrame && (num2 <= num3 || num3 == -1) && num2 != num)
			{
				num4++;
			}
		}
		int num6 = 61;
		if (num2 != num)
		{
			num6 += 61;
		}
		num6 += num5;
		byte[] array = new byte[num6];
		currentStream.Position = frameStartByte[num];
		currentStream.Read(array, 0, num6);
		f0 = new frame_data();
		f0.x = framePositions[num].x;
		f0.y = framePositions[num].y;
		f0.z = framePositions[num].z;
		f0.timeStamp = frameTimeStamp[num];
		f0.TrailTime = frameTrailTime[num];
		f0.rx = BitConverter.ToSingle(array, 0);
		f0.ry = BitConverter.ToSingle(array, 4);
		f0.rz = BitConverter.ToSingle(array, 8);
		f0.rw = BitConverter.ToSingle(array, 12);
		f0.activations = array[16];
		f0.cx = BitConverter.ToSingle(array, 17);
		f0.cy = BitConverter.ToSingle(array, 21);
		f0.cz = BitConverter.ToSingle(array, 25);
		f0.fov = BitConverter.ToSingle(array, 29);
		f0.crx = BitConverter.ToSingle(array, 33);
		f0.cry = BitConverter.ToSingle(array, 37);
		f0.crz = BitConverter.ToSingle(array, 41);
		f0.crw = BitConverter.ToSingle(array, 45);
		f0.veloZ = BitConverter.ToSingle(array, 49);
		f0.score = BitConverter.ToInt32(array, 53);
		f0.missedPoint = BitConverter.ToInt32(array, 57);
		if (num2 != num)
		{
			int num7 = frameStartByte[num2] - frameStartByte[num];
			f1 = new frame_data();
			f1.x = framePositions[num2].x;
			f1.y = framePositions[num2].y;
			f1.z = framePositions[num2].z;
			f1.timeStamp = frameTimeStamp[num2];
			f1.TrailTime = frameTrailTime[num2];
			f1.rx = BitConverter.ToSingle(array, num7);
			f1.ry = BitConverter.ToSingle(array, 4 + num7);
			f1.rz = BitConverter.ToSingle(array, 8 + num7);
			f1.rw = BitConverter.ToSingle(array, 12 + num7);
			f1.activations = array[16 + num7];
			f1.cx = BitConverter.ToSingle(array, 17 + num7);
			f1.cy = BitConverter.ToSingle(array, 21 + num7);
			f1.cz = BitConverter.ToSingle(array, 25 + num7);
			f1.fov = BitConverter.ToSingle(array, 29 + num7);
			f1.crx = BitConverter.ToSingle(array, 33 + num7);
			f1.cry = BitConverter.ToSingle(array, 37 + num7);
			f1.crz = BitConverter.ToSingle(array, 41 + num7);
			f1.crw = BitConverter.ToSingle(array, 45 + num7);
			f1.veloZ = BitConverter.ToSingle(array, 49 + num7);
			f1.score = BitConverter.ToInt32(array, 53 + num7);
			f1.missedPoint = BitConverter.ToInt32(array, 57 + num7);
		}
		else
		{
			f1 = f0;
		}
		if (num != num2)
		{
			double num10 = (double)(currentTime - frameTimeStamp[num]) / (double)(frameTimeStamp[num2] - frameTimeStamp[num]);
			long num11 = frameTimeStamp[num2] - frameTimeStamp[num];
			long lAG_THRESHOLD = LAG_THRESHOLD;
		}
		int num8 = 61;
		for (int k = 0; k < dynamics.Count; k++)
		{
			if (getDynamicMotionType(dynamics[k].objID) != 3)
			{
				float num9 = BitConverter.ToSingle(array, num8);
				num8 += 4;
				dynamicPositions.Add(Vector3.right * num9);
				continue;
			}
			float x = BitConverter.ToSingle(array, num8);
			float y = BitConverter.ToSingle(array, num8 + 4);
			float z = BitConverter.ToSingle(array, num8 + 8);
			Vector3 item = new Vector3(x, y, z);
			dynamicPositions.Add(item);
			num8 += 12;
		}
		return result;
	}

	private byte getDynamicMotionType(int objID)
	{
		switch (objID)
		{
		case 12:
			return 0;
		case 13:
		case 14:
		case 15:
			return 1;
		default:
			return 3;
		}
	}

	public headerStruct loadRun(string path, out int objectCount)
	{
		if (!File.Exists(path))
		{
			UnityEngine.Debug.LogError("cannot load file");
			objectCount = 0;
			return null;
		}
		headerStruct headerStruct2 = new headerStruct();
		dynamicStartIndex = -1;
		currentStream = File.Open(path, FileMode.Open);
		byte[] array = new byte[75];
		currentStream.Position = 10L;
		currentStream.Read(array, 0, array.Length);
		int num = BitConverter.ToInt32(array, 0);
		int num2 = BitConverter.ToInt32(array, 4);
		int num3 = BitConverter.ToInt32(array, 8);
		headerStruct2.numberFrames = num2;
		headerStruct2.stringSizes = num;
		headerStruct2.seed = BitConverter.ToInt32(array, 12);
		headerStruct2.startTime = BitConverter.ToInt64(array, 16);
		headerStruct2.endTime = BitConverter.ToInt64(array, 24);
		headerStruct2.runType = array[32];
		headerStruct2.score = BitConverter.ToInt32(array, 33);
		headerStruct2.deathFrame = BitConverter.ToInt32(array, 37);
		headerStruct2.musicIndex = BitConverter.ToInt32(array, 41);
		headerStruct2.maxVelocity = BitConverter.ToSingle(array, 45);
		headerStruct2.avgVelocity = BitConverter.ToSingle(array, 49);
		headerStruct2.fiftySplit = BitConverter.ToSingle(array, 53);
		headerStruct2.hundredSplit = BitConverter.ToSingle(array, 57);
		headerStruct2.missedPoints = BitConverter.ToInt32(array, 61);
		headerStruct2.collideDeath = BitConverter.ToBoolean(array, 65);
		headerStruct2.imported = BitConverter.ToBoolean(array, 66);
		headerStruct2.pfps = BitConverter.ToSingle(array, 67);
		headerStruct2.sens = BitConverter.ToSingle(array, 71);
		currentStream.Position = 85L;
		array = new byte[28 * num2 + 4 * num3 + num];
		currentStream.Read(array, 0, array.Length);
		string[] array2 = Encoding.UTF8.GetString(array, 0, num).Split(default(char));
		headerStruct2.run_name = array2[0];
		headerStruct2.date = array2[1];
		headerStruct2.deviceID = array2[2];
		headerStruct2.webglID = array2[3];
		headerStruct2.versionNo = array2[4];
		headerStruct2.extraText = array2[5];
		headerStruct2.key = array2[6];
		int num4 = num;
		frameStartByte = new int[num2];
		frameTimeStamp = new long[num2];
		frameTrailTime = new float[num2];
		framePositions = new Vector3[num2];
		speedupIndices = new int[num3];
		float num5 = 0f;
		for (int i = 0; i < num2; i++)
		{
			frameStartByte[i] = BitConverter.ToInt32(array, num4);
			frameTimeStamp[i] = BitConverter.ToInt64(array, num4 + 4);
			frameTrailTime[i] = BitConverter.ToSingle(array, num4 + 12);
			float x = BitConverter.ToSingle(array, num4 + 16);
			float y = BitConverter.ToSingle(array, num4 + 20);
			num5 = BitConverter.ToSingle(array, num4 + 24);
			framePositions[i] = new Vector3(x, y, num5);
			num4 += 28;
		}
		for (int j = 0; j < num3; j++)
		{
			speedupIndices[j] = BitConverter.ToInt32(array, num4);
			num4 += 4;
		}
		array = new byte[frameStartByte[0] - currentStream.Position];
		currentStream.Read(array, 0, array.Length);
		objectTable = new idolObjectInfo[array.Length / 24];
		num4 = 0;
		for (int k = 0; k < objectTable.Length; k++)
		{
			idolObjectInfo idolObjectInfo2 = new idolObjectInfo();
			idolObjectInfo2.spawnFrame = BitConverter.ToInt32(array, num4);
			idolObjectInfo2.despawnFrame = BitConverter.ToInt32(array, num4 + 4);
			idolObjectInfo2.posX = BitConverter.ToSingle(array, num4 + 8);
			idolObjectInfo2.posY = BitConverter.ToSingle(array, num4 + 12);
			idolObjectInfo2.posZ = BitConverter.ToSingle(array, num4 + 16);
			idolObjectInfo2.objID = BitConverter.ToInt32(array, num4 + 20);
			objectTable[k] = idolObjectInfo2;
			if (dynamicStartIndex == -1 && arrayContainsElelement(dynamicIDs, idolObjectInfo2.objID))
			{
				dynamicStartIndex = k;
				dynamicMotionTable = new byte[objectTable.Length - dynamicStartIndex];
			}
			if (dynamicStartIndex != -1)
			{
				dynamicMotionTable[k - dynamicStartIndex] = getDynamicMotionType(idolObjectInfo2.objID);
			}
			num4 += 24;
		}
		objectCount = objectTable.Length;
		return headerStruct2;
	}

	private bool arrayContainsElelement<T>(T[] arr, T element)
	{
		for (int i = 0; i < arr.Length; i++)
		{
			if (arr[i].Equals(element))
			{
				return true;
			}
		}
		return false;
	}

	public void unloadRun()
	{
		currentStream.Close();
		dynamicStartIndex = -1;
	}

	public void changeRunName(string pathSource, string newName)
	{
		if (!File.Exists(pathSource))
		{
			UnityEngine.Debug.LogError("How am I supposed to change the name of a file that doesn't exist?");
			return;
		}
		try
		{
			FileStream fileStream = File.Open(pathSource, FileMode.Open);
			byte[] array = new byte[85];
			fileStream.Read(array, 0, 85);
			int num = BitConverter.ToInt32(array, 10);
			int num2 = BitConverter.ToInt32(array, 14);
			byte[] array2 = new byte[num];
			fileStream.Read(array2, 0, array2.Length);
			string[] array3 = Encoding.UTF8.GetString(array2, 0, num).Split(default(char));
			string text = array3[0];
			array2 = new byte[num - array3[0].Length + newName.Length];
			int num3 = 0;
			Encoding.UTF8.GetBytes(newName).CopyTo(array2, num3);
			num3 += newName.Length;
			array2[num3] = 0;
			num3++;
			for (int i = 1; i < array3.Length; i++)
			{
				Encoding.UTF8.GetBytes(array3[i]).CopyTo(array2, num3);
				num3 += array3[i].Length;
				if (i != array3.Length - 1)
				{
					MonoBehaviour.print(num3);
					array2[num3] = 0;
					num3++;
				}
			}
			byte[] array4 = new byte[fileStream.Length - array.Length - num];
			fileStream.Read(array4, 0, array4.Length);
			byte[] bytes = BitConverter.GetBytes(num - text.Length + newName.Length);
			for (int j = 0; j < bytes.Length; j++)
			{
				array[10 + j] = bytes[j];
			}
			int num4 = newName.Length - text.Length;
			num3 = 0;
			for (int k = 0; k < num2; k++)
			{
				byte[] bytes2 = BitConverter.GetBytes(BitConverter.ToInt32(array4, num3) + num4);
				for (int l = 0; l < bytes2.Length; l++)
				{
					array4[num3 + l] = bytes2[l];
				}
				num3 += 28;
			}
			fileStream.Close();
			FileStream fileStream2 = File.Open(pathSource, FileMode.Create);
			fileStream2.Write(array, 0, array.Length);
			fileStream2.Write(array2, 0, array2.Length);
			fileStream2.Write(array4, 0, array4.Length);
			fileStream2.Close();
			writeHashIntoVersion1(pathSource);
		}
		catch (Exception message)
		{
			MonoBehaviour.print(message);
		}
	}

	public void checkRunName(string path, string defaultName)
	{
		if (File.Exists(path))
		{
			FileStream fileStream = File.Open(path, FileMode.Open);
			byte[] array = new byte[14];
			fileStream.Read(array, 0, array.Length);
			int num = BitConverter.ToInt32(array, 10);
			fileStream.Position = 85L;
			byte[] array2 = new byte[num];
			fileStream.Read(array2, 0, num);
			fileStream.Close();
			if (!wordFilter.isWordSafe(Encoding.UTF8.GetString(array2, 0, array2.Length).Split(default(char))[0]))
			{
				changeRunName(path, defaultName);
			}
		}
	}

	public void saveAutoRun(string pathSource, string pathDest, string newName, string oldName)
	{
		if (!File.Exists(pathSource))
		{
			UnityEngine.Debug.LogError("I can't save an autorun if the source doesn't exist now can I?");
			return;
		}
		FileStream fileStream = File.Open(pathSource, FileMode.Open);
		byte[] array = new byte[85];
		fileStream.Read(array, 0, 85);
		int num = BitConverter.ToInt32(array, 10);
		int num2 = BitConverter.ToInt32(array, 14);
		byte[] array2 = new byte[num - oldName.Length - 1];
		fileStream.Position += oldName.Length + 1;
		fileStream.Read(array2, 0, array2.Length);
		byte[] array3 = new byte[fileStream.Length - array.Length - num];
		fileStream.Read(array3, 0, array3.Length);
		byte[] bytes = BitConverter.GetBytes(num - oldName.Length + newName.Length);
		for (int i = 0; i < bytes.Length; i++)
		{
			array[10 + i] = bytes[i];
		}
		int num3 = newName.Length - oldName.Length;
		int num4 = 0;
		for (int j = 0; j < num2; j++)
		{
			byte[] bytes2 = BitConverter.GetBytes(BitConverter.ToInt32(array3, num4) + num3);
			for (int k = 0; k < bytes2.Length; k++)
			{
				array3[num4 + k] = bytes2[k];
			}
			num4 += 28;
		}
		fileStream.Close();
		FileStream fileStream2 = File.Open(pathDest, FileMode.Create);
		fileStream2.Write(array, 0, array.Length);
		fileStream2.Write(Encoding.UTF8.GetBytes(newName), 0, newName.Length);
		fileStream2.WriteByte(0);
		fileStream2.Write(array2, 0, array2.Length);
		fileStream2.Write(array3, 0, array3.Length);
		fileStream2.Close();
		writeHashIntoVersion1(pathDest);
	}

	public void importFile(string pathSource, string pathDest, string deviceID)
	{
		try
		{
			if (!File.Exists(pathSource))
			{
				UnityEngine.Debug.LogError("I can't import a file that doesn't exist my dude");
				return;
			}
			FileStream fileStream = File.Open(pathSource, FileMode.Open);
			byte[] array = new byte[76];
			byte[] array2 = new byte[fileStream.Length - array.Length - 1];
			fileStream.Read(array, 0, array.Length);
			fileStream.Position++;
			fileStream.Read(array2, 0, array2.Length);
			int count = BitConverter.ToInt32(array, 10);
			string text = Encoding.UTF8.GetString(array2, 8, count).Split(default(char))[2];
			fileStream.Close();
			writeHashIntoVersion1(pathSource);
			FileStream fileStream2 = File.Open(pathDest, FileMode.Create);
			fileStream2.Write(array, 0, array.Length);
			fileStream2.WriteByte(BitConverter.GetBytes(!text.Equals(deviceID))[0]);
			fileStream2.Write(array2, 0, array2.Length);
			fileStream2.Close();
		}
		catch (Exception message)
		{
			MonoBehaviour.print(message);
		}
	}

	public void importFile(byte[] data, string pathDest)
	{
		try
		{
			string value = "n/a";
			int num = BitConverter.ToInt32(data, 10);
			string text = Encoding.UTF8.GetString(data, 84, num).Split(default(char))[2];
			data[76] = BitConverter.GetBytes(!text.Equals(value))[0];
			int num2 = 85 + num - 65;
			for (int i = 0; i < 64; i++)
			{
				data[num2 + i] = 0;
			}
			string hash = hashFunctions.getHash(data);
			Encoding.UTF8.GetBytes(hash).CopyTo(data, num2);
			FileStream fileStream = File.Open(pathDest, FileMode.Create);
			fileStream.Write(data, 0, data.Length);
			fileStream.Close();
		}
		catch (Exception message)
		{
			MonoBehaviour.print(message);
		}
	}

	public headerStruct getRunInfo(string filePath)
	{
		if (!File.Exists(filePath))
		{
			return null;
		}
		headerStruct headerStruct2 = null;
		try
		{
			FileStream fileStream = new FileStream(filePath, FileMode.Open);
			fileStream.Position = 10L;
			byte[] array = new byte[12];
			fileStream.Read(array, 0, 12);
			int num = BitConverter.ToInt32(array, 0);
			int num2 = BitConverter.ToInt32(array, 4);
			array = new byte[67 + num + 28 * num2];
			fileStream.Position = 22L;
			fileStream.Read(array, 0, array.Length);
			headerStruct2 = new headerStruct();
			headerStruct2.stringSizes = num;
			headerStruct2.numberFrames = num2;
			headerStruct2.seed = BitConverter.ToInt32(array, 0);
			headerStruct2.startTime = BitConverter.ToInt64(array, 4);
			headerStruct2.endTime = BitConverter.ToInt64(array, 12);
			headerStruct2.runType = array[20];
			headerStruct2.score = BitConverter.ToInt32(array, 21);
			headerStruct2.deathFrame = BitConverter.ToInt32(array, 25);
			headerStruct2.musicIndex = BitConverter.ToInt32(array, 29);
			headerStruct2.maxVelocity = BitConverter.ToSingle(array, 33);
			headerStruct2.avgVelocity = BitConverter.ToSingle(array, 37);
			headerStruct2.fiftySplit = BitConverter.ToSingle(array, 41);
			headerStruct2.hundredSplit = BitConverter.ToSingle(array, 45);
			headerStruct2.missedPoints = BitConverter.ToInt32(array, 49);
			headerStruct2.collideDeath = BitConverter.ToBoolean(array, 53);
			headerStruct2.imported = BitConverter.ToBoolean(array, 54);
			headerStruct2.pfps = BitConverter.ToSingle(array, 55);
			headerStruct2.sens = BitConverter.ToSingle(array, 59);
			string[] array2 = Encoding.UTF8.GetString(array, 63, num).Split(default(char));
			headerStruct2.run_name = array2[0];
			headerStruct2.date = array2[1];
			headerStruct2.deviceID = array2[2];
			headerStruct2.webglID = array2[3];
			headerStruct2.versionNo = array2[4];
			headerStruct2.extraText = array2[5];
			headerStruct2.key = array2[6];
			headerStruct2.deathTimestamp = BitConverter.ToInt64(array, 63 + num + 28 * (headerStruct2.deathFrame - 1) + 4);
			fileStream.Close();
		}
		catch (Exception message)
		{
			UnityEngine.Debug.Log(message);
		}
		return headerStruct2;
	}

	[AsyncStateMachine(typeof(_003CisCurrentVersionAsync_003Ed__25))]
	public Task<int> isCurrentVersionAsync(string path)
	{
		_003CisCurrentVersionAsync_003Ed__25 stateMachine = default(_003CisCurrentVersionAsync_003Ed__25);
		stateMachine._003C_003E4__this = this;
		stateMachine.path = path;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<int>.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncTaskMethodBuilder<int> asyncTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	[AsyncStateMachine(typeof(_003CisCurrentVersionAsync_003Ed__26))]
	public Task<int> isCurrentVersionAsync(byte[] data)
	{
		_003CisCurrentVersionAsync_003Ed__26 stateMachine = default(_003CisCurrentVersionAsync_003Ed__26);
		stateMachine.data = data;
		stateMachine._003C_003Et__builder = AsyncTaskMethodBuilder<int>.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncTaskMethodBuilder<int> asyncTaskMethodBuilder = stateMachine._003C_003Et__builder;
		asyncTaskMethodBuilder.Start(ref stateMachine);
		return stateMachine._003C_003Et__builder.Task;
	}

	public int isCurrentVersion(byte[] data)
	{
		if (data[0] != 4)
		{
			return 0;
		}
		if (data[1] != 23)
		{
			return 0;
		}
		if (data[2] != 4)
		{
			return 0;
		}
		if (data[3] != 23)
		{
			return 0;
		}
		if (data[4] != 4)
		{
			return 0;
		}
		if (data[5] != 23)
		{
			return 0;
		}
		return BitConverter.ToInt32(data, 6);
	}

	public int isCurrentVersion(string path)
	{
		if (!File.Exists(path))
		{
			return -1;
		}
		FileStream fileStream = File.Open(path, FileMode.Open);
		byte[] array = new byte[10];
		fileStream.Read(array, 0, 10);
		fileStream.Close();
		return isCurrentVersion(array);
	}
}
