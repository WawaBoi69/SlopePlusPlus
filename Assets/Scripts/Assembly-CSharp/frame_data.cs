using System;

[Serializable]
public class frame_data
{
	public float x;

	public float y;

	public float z;

	public float rx;

	public float ry;

	public float rz;

	public float rw;

	public byte activations;

	public float cx;

	public float cy;

	public float cz;

	public float fov;

	public float crx;

	public float cry;

	public float crz;

	public float crw;

	public float veloZ;

	public int score;

	public long timeStamp;

	public int missedPoint;

	public float TrailTime;

	public byte[] getBytes()
	{
		byte[] array = new byte[85];
		BitConverter.GetBytes(x).CopyTo(array, 0);
		BitConverter.GetBytes(y).CopyTo(array, 4);
		BitConverter.GetBytes(z).CopyTo(array, 8);
		BitConverter.GetBytes(rx).CopyTo(array, 12);
		BitConverter.GetBytes(ry).CopyTo(array, 16);
		BitConverter.GetBytes(rz).CopyTo(array, 20);
		BitConverter.GetBytes(rw).CopyTo(array, 24);
		BitConverter.GetBytes(cx).CopyTo(array, 28);
		BitConverter.GetBytes(cy).CopyTo(array, 32);
		BitConverter.GetBytes(cz).CopyTo(array, 36);
		BitConverter.GetBytes(fov).CopyTo(array, 40);
		BitConverter.GetBytes(veloZ).CopyTo(array, 44);
		BitConverter.GetBytes(score).CopyTo(array, 48);
		BitConverter.GetBytes(timeStamp).CopyTo(array, 52);
		BitConverter.GetBytes(missedPoint).CopyTo(array, 60);
		BitConverter.GetBytes(TrailTime).CopyTo(array, 64);
		BitConverter.GetBytes(crx).CopyTo(array, 68);
		BitConverter.GetBytes(cry).CopyTo(array, 72);
		BitConverter.GetBytes(crz).CopyTo(array, 76);
		BitConverter.GetBytes(crw).CopyTo(array, 80);
		array[84] = activations;
		return array;
	}
}
