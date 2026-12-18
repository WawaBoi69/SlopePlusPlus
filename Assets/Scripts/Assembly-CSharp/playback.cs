using System;
using System.Collections;
using System.Collections.Generic;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.UI;

public class playback : MonoBehaviour
{
	public reader read;

	public headerStruct route_info;

	public Rigidbody player;

	public Camera camera;

	public Transform fallOutZone;

	public Camera gameCamera;

	public GuiController controller;

	public InputDisplay disp;

	public static playback singleton;

	public GameObject spawnPool;

	public ClipPatch patch;

	public GUIText scoreDisplay;

	public GUIText tutorial;

	public GUIText speedUpDisplay;

	public Text specialText;

	public TrailRenderer trail;

	public galleryManager galman;

	public Text seedStateText;

	public Text missedPointText;

	public toolBarManager[] toolBars;

	public hudToggle toggle;

	[Header("visual Editor")]
	public Text velocity;

	public Text timer;

	public GameObject replayHUD;

	public InGameUI gameUI;

	public List<playbackPoolObject> pool = new List<playbackPoolObject>();

	public int[] poolIndexs;

	private IEnumerator projector;

	public int pos;

	[Header("Special Seed Fields")]
	public Seed_Cope cope;

	[HideInInspector]
	public bool running;

	private bool b;

	private const float DELAY = 1f / 60f;

	private float CURRENTDELAY;

	public long STARTTIME;

	private long LAG_THRESHOLD = 35L;

	private Gradient gamePlayGradient;

	public MeshFilter mf;

	private List<Vector3> previousPositions = new List<Vector3>();

	public List<idolObjectInfo> idols = new List<idolObjectInfo>();

	public List<idolObjectInfo> dynamics = new List<idolObjectInfo>();

	public List<Vector3> positions = new List<Vector3>();

	public frame_data f0 = new frame_data();

	public frame_data f1 = new frame_data();

	private void Start()
	{
		singleton = this;
		projector = playbackLoop();
	}

	private void Update()
	{
		if (mf.gameObject.activeInHierarchy)
		{
			mf.mesh = replayTrailMesh.createMesh(previousPositions, 0.5f, camera.transform.position);
		}
		if (pool.Count != 0 || objPrefabList.singleton == null)
		{
			return;
		}
		for (int i = 0; i < objPrefabList.singleton.prefabs.Length; i++)
		{
			for (int j = 0; j < 2; j++)
			{
				GameObject gameObject = UnityEngine.Object.Instantiate(objPrefabList.singleton.prefabs[i]);
				gameObject.SetActive(false);
				playbackPoolObject playbackPoolObject2 = new playbackPoolObject();
				playbackPoolObject2.obj = gameObject;
				playbackPoolObject2.objID = i;
				pool.Add(playbackPoolObject2);
			}
		}
	}

	private void getFractionStuff(out long numerator, out long denominator)
	{
		int speedIndex = replayVisuals.singleton.getSpeedIndex();
		numerator = 0L;
		denominator = 0L;
		switch (speedIndex)
		{
		case 0:
			numerator = 1L;
			denominator = 4L;
			break;
		case 1:
			numerator = 1L;
			denominator = 2L;
			break;
		case 2:
			numerator = 1L;
			denominator = 1L;
			break;
		case 3:
			numerator = 3L;
			denominator = 2L;
			break;
		case 4:
			numerator = 2L;
			denominator = 1L;
			break;
		case 5:
			numerator = 5L;
			denominator = 2L;
			break;
		case 6:
			numerator = 3L;
			denominator = 1L;
			break;
		case 7:
			numerator = 7L;
			denominator = 2L;
			break;
		case 8:
			numerator = 4L;
			denominator = 1L;
			break;
		}
	}

	private long getTIME()
	{
		DateTime now = DateTime.Now;
		DateTimeOffset dateTimeOffset = new DateTimeOffset(now);
		long numerator = 0L;
		long denominator = 0L;
		getFractionStuff(out numerator, out denominator);
		return (dateTimeOffset.ToUnixTimeMilliseconds() - STARTTIME) * numerator / denominator;
	}

	private IEnumerator playbackLoop()
	{
		do
		{
			if (!string.IsNullOrEmpty(route_info.extraText))
			{
				specialText.text = route_info.extraText;
			}
			else
			{
				specialText.text = string.Empty;
			}
			renderFrame();
			for (int i = 0; i < toolBars.Length; i++)
			{
				toolBars[i].turnOnForceUp(pos >= route_info.numberFrames - 2);
			}
			replayVisuals.singleton.updateProgress((float)pos / (float)route_info.numberFrames);
			yield return new WaitForSecondsRealtime(CURRENTDELAY);
		}
		while (running);
	}

	private void renderFrame()
	{
		long tIME = getTIME();
		f0 = null;
		f1 = null;
		bool frameInfo = read.getFrameInfo(tIME, idols, dynamics, positions, out f0, out f1, out pos);
		if (pos >= 0 && pos < route_info.numberFrames)
		{
			float num = (float)((double)(tIME - f0.timeStamp) / (double)(f1.timeStamp - f0.timeStamp));
			if ((f1.timeStamp - f0.timeStamp > LAG_THRESHOLD) | frameInfo)
			{
				num = 1f;
			}
			float num2 = 1f - num;
			player.transform.position = new Vector3(f0.x, f0.y, f0.z) * num2 + new Vector3(f1.x, f1.y, f1.z) * num;
			player.transform.rotation = new Quaternion(f0.rx * num2 + f1.rx * num, f0.ry * num2 + f1.ry * num, f0.rz * num2 + f1.rz * num, f0.rw * num2 + f1.rw * num);
			if (doubleDeathBandaidFix.singleton == null)
			{
				player.gameObject.GetComponent<MeshRenderer>().enabled = pos < route_info.deathFrame || route_info.deathFrame == -1 || !route_info.collideDeath;
			}
			else
			{
				player.gameObject.GetComponent<MeshRenderer>().enabled = false;
			}
			scoreDisplay.gameObject.SetActive(tIME >= 6000);
			tutorial.gameObject.SetActive(tIME >= 1000 && tIME < 6000);
			speedUpDisplay.gameObject.SetActive(read.isSpeedingUp(tIME));
			doTrailStuff(tIME);
			if (!Freecam.singleton.moving)
			{
				camera.fieldOfView = f0.fov * num2 + f1.fov * num;
				camera.transform.position = new Vector3(f0.cx, f0.cy, f0.cz) * num2 + new Vector3(f1.cx, f1.cy, f1.cz) * num;
				camera.transform.rotation = new Quaternion(f0.crx, f0.cry, f0.crz, f0.crw);
			}
			scoreDisplay.text = f0.score.ToString();
			disp.SetTransparency(disp.A, (f0.activations & 1) != 0);
			disp.SetTransparency(disp.D, (f0.activations & 2) != 0);
			disp.SetTransparency(disp.W, (f0.activations & 4) != 0);
			disp.SetTransparency(disp.S, (f0.activations & 8) != 0);
			velocity.text = "Velocity: " + f0.veloZ.ToString("F2");
			TimeSpan timeSpan = ((pos >= route_info.deathFrame) ? TimeSpan.FromMilliseconds(read.frameTimeStamp[route_info.deathFrame]) : TimeSpan.FromMilliseconds(tIME));
			timer.text = string.Format("{0:D2}:{1:D2}.{2:D3}", timeSpan.Minutes, timeSpan.Seconds, timeSpan.Milliseconds);
			missedPointText.text = "Missed Points: " + f1.missedPoint;
			adjustObjects(num);
		}
	}

	private void adjustObjects(float T)
	{
		int num = -1;
		int num2 = 0;
		for (int i = 0; i < read.objectTable.Length; i++)
		{
			int spawnFrame = read.objectTable[i].spawnFrame;
			num = read.objectTable[i].despawnFrame;
			bool flag = pos >= spawnFrame && (pos < num || num == -1);
			if (i >= poolIndexs.Length)
			{
				break;
			}
			if (flag && poolIndexs[i] == -1)
			{
				int num3 = markObjectOfType(read.objectTable[i].objID);
				poolIndexs[i] = num3;
				pool[num3].hostIndex = i;
			}
			if (flag && poolIndexs[i] != -1)
			{
				if (i < read.dynamicStartIndex)
				{
					adjustObject(poolIndexs[i], new Vector3(read.objectTable[i].posX, read.objectTable[i].posY, read.objectTable[i].posZ));
				}
				else
				{
					if (read.objectTable[i].objID == 12)
					{
						adjustObject(poolIndexs[i], new Vector3(positions[num2].x, read.objectTable[i].posY, read.objectTable[i].posZ));
					}
					else if (read.objectTable[i].objID == 13 || read.objectTable[i].objID == 14 || read.objectTable[i].objID == 15)
					{
						adjustObject(poolIndexs[i], new Vector3(read.objectTable[i].posX, positions[num2].x, read.objectTable[i].posZ));
					}
					else
					{
						adjustObject(poolIndexs[i], positions[num2]);
					}
					num2++;
				}
			}
			if (!flag && poolIndexs[i] != -1)
			{
				unmarkObject(poolIndexs[i]);
				poolIndexs[i] = -1;
			}
		}
	}

	private int markObjectOfType(int requestId)
	{
		for (int i = 0; i < pool.Count; i++)
		{
			if (pool[i].objID == requestId && pool[i].hostIndex == -1)
			{
				return i;
			}
		}
		GameObject obj = UnityEngine.Object.Instantiate(objPrefabList.singleton.prefabs[requestId]);
		playbackPoolObject playbackPoolObject2 = new playbackPoolObject();
		playbackPoolObject2.obj = obj;
		playbackPoolObject2.objID = requestId;
		pool.Add(playbackPoolObject2);
		return pool.Count - 1;
	}

	private void adjustObject(int poolId, Vector3 position)
	{
		if (poolId < 0 || poolId >= pool.Count)
		{
			Debug.LogWarning("Adjust Object: PoolId is out of range");
			return;
		}
		pool[poolId].obj.SetActive(true);
		pool[poolId].obj.transform.position = position;
	}

	private void unmarkObject(int poolId)
	{
		if (poolId < 0 || poolId >= pool.Count)
		{
			Debug.LogWarning("Unmark Object: PoolId is out of range");
			return;
		}
		pool[poolId].hostIndex = -1;
		pool[poolId].obj.SetActive(false);
	}

	public void onRunStart(string path)
	{
		toggle.onRunStart();
		missedPoints.singleton.trueScore = 0;
		FsmVariables.GlobalVariables.GetFsmInt("Score").Value = 0;
		DateTime now = DateTime.Now;
		STARTTIME = new DateTimeOffset(now).ToUnixTimeMilliseconds();
		spawnPool.SetActive(false);
		replayHUD.SetActive(true);
		missedPoints.singleton.setDetection(false);
		fallOutZone.gameObject.SetActive(false);
		replayVisuals.singleton.resetPlayerSettings();
		replayAudioMan.singleton.setMusicId(-1);
		replayAudioMan.singleton.audioPlayer.Play();
		int objectCount = 0;
		headerStruct headerStruct2 = read.loadRun(path, out objectCount);
		GuiController.instance.seedSet(headerStruct2.seed, headerStruct2.runType > 0);
		if (headerStruct2.extraText.Contains("cope"))
		{
			cope.Setup();
		}
		trail.gameObject.SetActive(false);
		patch.enabled = false;
		CURRENTDELAY = 1f / 60f;
		player.constraints = RigidbodyConstraints.FreezeAll;
		player.gameObject.GetComponent<MeshRenderer>().enabled = true;
		camera.gameObject.SetActive(true);
		gameCamera.enabled = false;
		switch (headerStruct2.runType)
		{
		case 0:
			seedStateText.text = "";
			break;
		case 1:
			seedStateText.text = "Seeded (" + headerStruct2.seed + ")";
			break;
		case 2:
			seedStateText.text = "Custom Game";
			break;
		}
		pos = 0;
		running = true;
		route_info = headerStruct2;
		int[] array = new int[objectCount];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = -1;
		}
		poolIndexs = array;
		Invoke("delayedTurnOn", 0.15f);
	}

	public void pause_player()
	{
		replayAudioMan.singleton.pauseMusic();
		StopCoroutine(projector);
	}

	public void resume_player()
	{
		setTime(read.getTimeStamp(pos));
		replayAudioMan.singleton.startMusicAtTime((float)pos / 60f);
		StartCoroutine(projector);
	}

	public void stop_player()
	{
		toggle.onRunEnd();
		gameUI.StopStopwatch();
		spawnPool.SetActive(true);
		destroySpawnPool();
		mf.gameObject.SetActive(false);
		replayHUD.SetActive(false);
		scoreDisplay.gameObject.SetActive(false);
		seedStateText.text = "";
		tutorial.gameObject.SetActive(false);
		speedUpDisplay.gameObject.SetActive(false);
		replayAudioMan.singleton.resetMusicPlayer();
		read.unloadRun();
		camera.gameObject.SetActive(false);
		patch.enabled = true;
		gameCamera.enabled = true;
		pos = (int)(route_info.numberFrames + 1);
		player.constraints = RigidbodyConstraints.None;
		running = false;
		scoreDisplay.gameObject.SetActive(false);
		player.gameObject.GetComponent<MeshRenderer>().enabled = false;
		trail.gameObject.SetActive(true);
		StopCoroutine(projector);
		for (int i = 0; i < pool.Count; i++)
		{
			pool[i].hostIndex = -1;
			pool[i].obj.SetActive(false);
		}
		for (int j = 0; j < poolIndexs.Length; j++)
		{
			poolIndexs[j] = -1;
		}
		if (specialText.text == "cope")
		{
			cope.Cleanup();
		}
		specialText.text = "";
	}

	public void setPlaybackSpeed(float speed, bool paused)
	{
		setTime(read.getTimeStamp(pos));
		if (!paused)
		{
			StopCoroutine(projector);
			CURRENTDELAY = 1f / 60f / speed;
			StartCoroutine(projector);
		}
		else
		{
			CURRENTDELAY = 1f / 60f / speed;
		}
		replayAudioMan.singleton.setAudioSpeed(speed);
	}

	public void jumpToFrame(int frame)
	{
		pos = frame;
		if (frame > 0 && frame < route_info.numberFrames)
		{
			setTime(read.getTimeStamp(frame));
		}
		renderFrame();
		if (!replayVisuals.singleton.paused)
		{
			replayAudioMan.singleton.startMusicAtTime((float)pos / 60f);
		}
	}

	public void skipTime(float time)
	{
		int num = Mathf.FloorToInt(Mathf.Abs(time) / CURRENTDELAY);
		if (time < 0f)
		{
			num *= -1;
		}
		frameAdvance(num);
	}

	public void frameAdvance(int frames)
	{
		pos += frames;
		if (pos < 0)
		{
			pos = 0;
		}
		if (pos >= route_info.numberFrames)
		{
			pos = (int)(route_info.numberFrames - 1);
		}
		setTime(read.getTimeStamp(pos));
		renderFrame();
		if (!replayVisuals.singleton.paused)
		{
			replayAudioMan.singleton.startMusicAtTime((float)pos / 60f);
		}
	}

	public void resetCamera()
	{
		if (pos >= 0 && pos < route_info.numberFrames)
		{
			frame_data frame_data2 = f0;
			camera.fieldOfView = frame_data2.fov;
			camera.transform.position = new Vector3(frame_data2.cx, frame_data2.cy, frame_data2.cz);
		}
	}

	private void delayedTurnOn()
	{
		player.isKinematic = true;
		StartCoroutine(projector);
	}

	private void destroySpawnPool()
	{
		int childCount = spawnPool.transform.childCount;
		for (int i = 0; i < childCount; i++)
		{
			spawnPool.transform.GetChild(i).gameObject.SetActive(false);
		}
	}

	private void setTime(long t)
	{
		long numerator = 0L;
		long denominator = 0L;
		getFractionStuff(out numerator, out denominator);
		STARTTIME = new DateTimeOffset(DateTime.Now).ToUnixTimeMilliseconds() - t * denominator / numerator;
	}

	private void doTrailStuff(long TIME)
	{
		if (pos <= 0)
		{
			return;
		}
		long num = 0L;
		int num2 = -1;
		for (int i = 0; i < read.speedupIndices.Length; i++)
		{
			num = TIME - read.frameTimeStamp[read.speedupIndices[i]];
			if (num >= 0 && num <= 2000)
			{
				num2 = read.speedupIndices[i];
				break;
			}
		}
		if (num2 == -1 && read.speedupIndices.Length != 0 && pos > read.speedupIndices[0])
		{
			mf.gameObject.SetActive(false);
			return;
		}
		mf.gameObject.SetActive(true);
		List<Vector3> list = new List<Vector3>();
		num = 0L;
		int num3 = num2;
		num2 = pos;
		while ((float)num < f0.TrailTime * 1000f && num2 > num3 && !(read.frameTrailTime[num2] <= 0f))
		{
			num += read.frameTimeStamp[num2] - read.frameTimeStamp[num2 - 1];
			num2--;
		}
		Vector3 item = read.framePositions[num2];
		list.Add(item);
		for (; num2 <= pos; num2++)
		{
			Vector3 vector = read.framePositions[num2];
			if (Vector3.Distance(vector, item) >= 0.1f)
			{
				item = vector;
				list.Add(vector);
			}
		}
		if (Vector3.Distance(player.transform.position, item) >= 0.1f)
		{
			list.Add(player.transform.position);
		}
		previousPositions = list;
		Mesh mesh = replayTrailMesh.createMesh(list, 0.5f, camera.transform.position);
		mf.mesh = mesh;
	}
}
