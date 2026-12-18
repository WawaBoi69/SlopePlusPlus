using System;

[Serializable]
public class headerStruct
{
	public int saveVersion;

	public int stringSizes;

	public long numberFrames;

	public int seed;

	public long startTime;

	public long endTime;

	public byte runType;

	public int score;

	public int deathFrame = -1;

	public int musicIndex;

	public float maxVelocity;

	public float avgVelocity;

	public float fiftySplit;

	public float hundredSplit;

	public int missedPoints;

	public bool collideDeath;

	public bool imported;

	public float pfps;

	public float sens;

	public string run_name = "";

	public string date = "";

	public string deviceID = "";

	public string webglID = "";

	public string versionNo;

	public string extraText;

	public string key = "";

	public long deathTimestamp;
}
