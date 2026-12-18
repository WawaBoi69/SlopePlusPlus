using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.Networking;

public class recorder : MonoBehaviour
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CgetWbglIDAsync_003Ed__35 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncVoidMethodBuilder _003C_003Et__builder;

		public recorder _003C_003E4__this;

		private TaskAwaiter<string> _003C_003Eu__1;

		private void MoveNext()
		{
			int num = _003C_003E1__state;
			recorder recorder2 = _003C_003E4__this;
			try
			{
				HttpClient httpClient = default(HttpClient);
				if (num != 0)
				{
					httpClient = new HttpClient();
				}
				try
				{
					TaskAwaiter<string> awaiter;
					if (num != 0)
					{
						awaiter = httpClient.GetStringAsync("https://api.ipify.org").GetAwaiter();
						if (!awaiter.IsCompleted)
						{
							num = (_003C_003E1__state = 0);
							_003C_003Eu__1 = awaiter;
							_003C_003Et__builder.AwaitUnsafeOnCompleted(ref awaiter, ref this);
							return;
						}
					}
					else
					{
						awaiter = _003C_003Eu__1;
						_003C_003Eu__1 = default(TaskAwaiter<string>);
						num = (_003C_003E1__state = -1);
					}
					string result = awaiter.GetResult();
					recorder2.webglID = result;
				}
				catch
				{
					recorder2.webglID = "";
				}
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	public Transform player;

	public Camera camera;

	public Transform fallOutZone;

	public TrailRenderer trail;

	public string specialText;

	public List<frame_data> run_data = new List<frame_data>();

	private List<dynamicObjectInfo> dynamicObjs = new List<dynamicObjectInfo>();

	private List<objectLogger> activeDynamics = new List<objectLogger>();

	private List<idolObjectInfo> idolObjs = new List<idolObjectInfo>();

	private List<int> speedupFrames = new List<int>();

	public static recorder singleton;

	public AudioSource gameMusic;

	[HideInInspector]
	public int musicIndex;

	public int deadFrame = -1;

	private IEnumerator filmer;

	private long runStart;

	private long runEnd;

	private string dateStart;

	private string webglID = "";

	private bool recording;

	private bool fell;

	private int frameNum;

	private bool L;

	private bool R;

	private bool U;

	private bool D;

	private int MAXFRAMES = 108000;

	private const float DELAY = 1f / 60f;

	private Camera storedCamera;

	private float SENS_CONST;

	private float PFPS_CONST;

	private string DEVICEID_CONST;

	private float maxVelocity;

	private void Start()
	{
		storedCamera = camera;
		singleton = this;
		filmer = recordLoop();
		musicIndex = PlayerPrefs.GetInt("PREFS-SONG");
	}

	private IEnumerator getWebglID()
	{
		UnityWebRequest www = UnityWebRequest.Get("https://api.ipify.org");
		yield return www.SendWebRequest();
		if (www.isNetworkError || www.isHttpError)
		{
			webglID = "";
		}
		else
		{
			webglID = www.downloadHandler.text;
		}
	}

	[AsyncStateMachine(typeof(_003CgetWbglIDAsync_003Ed__35))]
	private void getWbglIDAsync()
	{
		_003CgetWbglIDAsync_003Ed__35 stateMachine = default(_003CgetWbglIDAsync_003Ed__35);
		stateMachine._003C_003E4__this = this;
		stateMachine._003C_003Et__builder = AsyncVoidMethodBuilder.Create();
		stateMachine._003C_003E1__state = -1;
		AsyncVoidMethodBuilder asyncVoidMethodBuilder = stateMachine._003C_003Et__builder;
		asyncVoidMethodBuilder.Start(ref stateMachine);
	}

	public void start_recording()
	{
		frameNum = 0;
		deadFrame = -1;
		maxVelocity = 0f;
		recording = true;
		run_data.Clear();
		dynamicObjs.Clear();
		activeDynamics.Clear();
		speedupFrames.Clear();
		idolObjs.Clear();
		DateTime now = DateTime.Now;
		dateStart = now.ToString();
		runStart = new DateTimeOffset(now).ToUnixTimeMilliseconds();
		StartCoroutine(filmer);
	}

	public void stop_recording()
	{
		DateTime now = DateTime.Now;
		runEnd = new DateTimeOffset(now).ToUnixTimeMilliseconds();
		camera = storedCamera;
		recording = false;
		StopCoroutine(filmer);
	}

	private IEnumerator recordLoop()
	{
		do
		{
			frame_data frame_data2 = new frame_data();
			frame_data2.x = player.position.x;
			frame_data2.y = player.position.y;
			frame_data2.z = player.position.z;
			frame_data2.rx = player.rotation.x;
			frame_data2.ry = player.rotation.y;
			frame_data2.rz = player.rotation.z;
			frame_data2.rw = player.rotation.w;
			if (deadFrame == -1 && !player.gameObject.GetComponent<MeshRenderer>().enabled)
			{
				deathHandler.singleton.death(true);
				fell = false;
				deadFrame = run_data.Count;
				gameMusic.Stop();
			}
			frame_data2.cx = camera.transform.position.x;
			frame_data2.cy = camera.transform.position.y;
			frame_data2.cz = camera.transform.position.z;
			frame_data2.crx = camera.transform.rotation.x;
			frame_data2.cry = camera.transform.rotation.y;
			frame_data2.crz = camera.transform.rotation.z;
			frame_data2.crw = camera.transform.rotation.w;
			frame_data2.fov = camera.fieldOfView;
			frame_data2.TrailTime = trail.time;
			frame_data2.veloZ = player.gameObject.GetComponent<Rigidbody>().velocity.z;
			frame_data2.score = FsmVariables.GlobalVariables.GetFsmInt("Score").Value;
			frame_data2.missedPoint = missedPointsDisplay.getMissed();
			if (frame_data2.missedPoint < 0)
			{
				frame_data2.missedPoint = 0;
			}
			DateTime now = DateTime.Now;
			long timeStamp = new DateTimeOffset(now).ToUnixTimeMilliseconds() - runStart;
			frame_data2.timeStamp = timeStamp;
			if (frame_data2.veloZ > maxVelocity)
			{
				maxVelocity = frame_data2.veloZ;
			}
			byte b = 0;
			if (L)
			{
				b |= 1;
			}
			if (R)
			{
				b |= 2;
			}
			if (U)
			{
				b |= 4;
			}
			if (D)
			{
				b |= 8;
			}
			frame_data2.activations = b;
			for (int i = 0; i < activeDynamics.Count; i++)
			{
				activeDynamics[i].promptFrame();
			}
			if (run_data.Count <= MAXFRAMES)
			{
				run_data.Add(frame_data2);
			}
			L = false;
			R = false;
			U = false;
			D = false;
			yield return new WaitForSecondsRealtime(1f / 60f);
			frameNum++;
		}
		while (recording);
	}

	public void fillInRC(recording_class rc)
	{
		fillInRCThreadVersion(rc);
		rc.sens = PlayerPrefs.GetFloat("PREFS-SENSITIVITY", 1f);
		rc.pfps = PlayerPrefs.GetFloat("PREFS-PHYSICSFPS", 100f);
	}

	public void fillInRCThreadVersion(recording_class rc)
	{
		rc.deathFrame = deadFrame;
		listFunctions.copyTo(rc.inputs, run_data);
		listFunctions.copyTo(rc.idols, idolObjs);
		listFunctions.copyTo(rc.speedUpFrames, speedupFrames);
		listFunctions.copyTo(rc.dynamics, dynamicObjs);
		rc.musicIndex = musicIndex;
		rc.maxVelocity = maxVelocity;
		rc.collideDeath = !fell;
		rc.extraText = specialText;
		rc.versionNo = VERSION_INFORMATION.VersionNum;
		rc.startTime = runStart;
		rc.endTime = runEnd;
		if (deadFrame <= 0 || deadFrame >= rc.inputs.Count)
		{
			rc.avgVelocity = 0f;
		}
		else
		{
			rc.avgVelocity = (rc.inputs[rc.inputs.Count - 1].z * 1000f + 4129f) / (float)rc.inputs[deadFrame].timeStamp;
		}
		rc.missedPoints = missedPoints.singleton.trueScore - rc.score;
		rc.fiftySplit = -1f;
		rc.hundredSplit = -1f;
		for (int i = 0; i < rc.inputs.Count; i++)
		{
			if (rc.inputs[i].score >= 50 && rc.fiftySplit == -1f)
			{
				rc.fiftySplit = (float)rc.inputs[i].timeStamp / 1000f;
			}
			if (rc.inputs[i].score >= 100)
			{
				rc.hundredSplit = (float)rc.inputs[i].timeStamp / 1000f;
				break;
			}
		}
		rc.date = dateStart;
		rc.deviceID = DEVICEID_CONST;
		rc.sens = SENS_CONST;
		rc.pfps = PFPS_CONST;
	}

	public void gatherRCGLobals()
	{
		SENS_CONST = PlayerPrefs.GetFloat("PREFS-SENSITIVITY", 1f);
		PFPS_CONST = PlayerPrefs.GetFloat("PREFS-PHYSICSFPS", 100f);
		DEVICEID_CONST = SystemInfo.deviceUniqueIdentifier;
	}

	private void Update()
	{
		if (recording)
		{
			if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.Q))
			{
				L = true;
			}
			if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.E))
			{
				R = true;
			}
			if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
			{
				U = true;
			}
			if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
			{
				D = true;
			}
		}
	}

	public int initializeObject(bool dynamics, int ID, objectLogger dynamicHost = null)
	{
		if (dynamics)
		{
			dynamicObjectInfo dynamicObjectInfo2 = new dynamicObjectInfo();
			dynamicObjectInfo2.spawnFrame = frameNum;
			dynamicObjectInfo2.objID = ID;
			dynamicObjectInfo2.posX = dynamicHost.transform.position.x;
			dynamicObjectInfo2.posY = dynamicHost.transform.position.y;
			dynamicObjectInfo2.posZ = dynamicHost.transform.position.z;
			activeDynamics.Add(dynamicHost);
			dynamicObjs.Add(dynamicObjectInfo2);
			return dynamicObjs.Count - 1;
		}
		idolObjectInfo idolObjectInfo2 = new idolObjectInfo();
		idolObjectInfo2.spawnFrame = frameNum;
		idolObjectInfo2.objID = ID;
		idolObjectInfo2.posX = dynamicHost.transform.position.x;
		idolObjectInfo2.posY = dynamicHost.transform.position.y;
		idolObjectInfo2.posZ = dynamicHost.transform.position.z;
		idolObjs.Add(idolObjectInfo2);
		return idolObjs.Count - 1;
	}

	public void setEndFrame(int index, bool isDynamic)
	{
		if (isDynamic)
		{
			if (index < dynamicObjs.Count && index >= 0)
			{
				dynamicObjs[index].despawnFrame = frameNum;
			}
		}
		else if (index < idolObjs.Count && index >= 0)
		{
			idolObjs[index].despawnFrame = frameNum;
		}
	}

	public void addDynamicFrame(int index, Vector3 position)
	{
		if (index >= 0 && index < dynamicObjs.Count)
		{
			dynamicFrame dynamicFrame2 = new dynamicFrame();
			dynamicFrame2.posX = position.x;
			dynamicFrame2.posY = position.y;
			dynamicFrame2.posZ = position.z;
			dynamicObjs[index].frames.Add(dynamicFrame2);
		}
	}

	public void unregisterDynamic(objectLogger obj)
	{
		try
		{
			activeDynamics.Remove(obj);
		}
		catch
		{
		}
	}

	public void setDeathFrame(bool voidOut)
	{
		fell = voidOut;
		deadFrame = run_data.Count - 1;
	}

	public void logSpeedupFrame()
	{
		speedupFrames.Add(run_data.Count - 1);
	}
}
