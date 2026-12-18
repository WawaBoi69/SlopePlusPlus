using System;
using System.Collections;
using System.Collections.Generic;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.UI;

public class Generation : MonoBehaviour
{
	public static Generation instance;

	private Queue<GameObject> LoadedObjects = new Queue<GameObject>();

	private int DeloadDistance = 714;

	[SerializeField]
	public int PreloadCount = 12;

	[SerializeField]
	public int MinDistance = 714;

	[SerializeField]
	public Prefabs prefabs;

	[SerializeField]
	public GameObject SpawnPos;

	[SerializeField]
	public GameObject SpawnBuildingsPos;

	[SerializeField]
	public Transform SpawnPool;

	[SerializeField]
	public Transform sphere;

	[SerializeField]
	public PhysicMaterial SlopeSlow;

	[Space(10f)]
	[Header("Custom")]
	[SerializeField]
	public bool CustomGame;

	[SerializeField]
	public bool SpeedTunnelGen = true;

	[SerializeField]
	public InputField CustomGameData;

	[SerializeField]
	public Text GenerationMode;

	[SerializeField]
	public PlayMakerFSM SpeedManager;

	[SerializeField]
	public InputField SpeedMultiplier;

	[Space(10f)]
	[Header("Seed Triggers")]
	public bool NoDeath;

	public bool PractiseSeed;

	private FsmInt LapsComplete;

	private FsmInt SpeedUpCount;

	private FsmFloat TrackSpawnerX;

	private int MaxRepeats = 4;

	private int repeats;

	private int HorRepeats;

	private int VertRepeats;

	private float BlockLength = 14.14214f;

	private float MeshGap = 0.5f;

	[Space(10f)]
	[Header("Obstacle Weights (Don't Touch)")]
	public float RNGWeight = 1f;

	public float LongWeight = 1f;

	public float StraightWeight = 1f;

	public float SnakeWeight = 1f;

	public float LeftSlantWeight = 0.5f;

	public float RightSlantWeight = 0.5f;

	public float TreblockWeight = 1f;

	public float DeathTunnelWeight = 1f;

	public float VertsWeight = 1f;

	public float HorWeight = 1f;

	public float SplitWeight = 0.5f;

	public float DoglegMirroredWeight;

	public float ThinSwitchWeight;

	[Space(10f)]
	[Header("Generation Vars (Don't Touch)")]
	public int LapsComplete_reset;

	public int repeats_reset = 1;

	public int SpeedUpCount_reset;

	public float LongWeight_reset = 1f;

	private Vector3 SphereStartingPos;

	public List<string> LevelData;

	private bool InfiniteLoop;

	private int LevelIndex;

	private int LoopIndex;

	public bool Started;

	private GameObject drop;

	public GameObject Spawn(GameObject obstacle)
	{
		return Spawn(obstacle, true);
	}

	public GameObject Spawn(GameObject obstacle, bool Collideable)
	{
		Vector3 zero = Vector3.zero;
		Quaternion identity = Quaternion.identity;
		Transform transform = UnityEngine.Object.Instantiate(obstacle, zero, identity).transform;
		transform.SetParent(SpawnPool);
		transform.position = SpawnPos.transform.position;
		LoadedObjects.Enqueue(transform.gameObject);
		Collider[] componentsInChildren = transform.GetComponentsInChildren<Collider>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].enabled = Collideable;
		}
		if (transform.childCount > 0 && transform.GetChild(0).name == "Collider")
		{
			transform.GetChild(0).GetComponent<Collider>().enabled = Collideable;
		}
		if (NoDeath)
		{
			StartCoroutine(NoDeathLoop(transform));
		}
		return transform.gameObject;
	}

	private IEnumerator NoDeathLoop(Transform obj)
	{
		yield return new WaitForSeconds(0.1f);
		if (obj != null && LayerMask.LayerToName(obj.gameObject.layer) == "Death")
		{
			PlayMakerCollisionEnter component = obj.gameObject.GetComponent<PlayMakerCollisionEnter>();
			if (component != null)
			{
				UnityEngine.Object.Destroy(component);
			}
		}
	}

	private void CreateQuad(Transform parent, PhysicMaterial mat, Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, string name, bool flipNormal = false)
	{
		GameObject gameObject = new GameObject(name);
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		Mesh mesh = new Mesh();
		Vector3[] vertices = new Vector3[4] { p0, p1, p2, p3 };
		Vector2[] uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f)
		};
		int[] triangles = ((!flipNormal) ? new int[6] { 0, 2, 1, 2, 3, 1 } : new int[6] { 0, 1, 2, 2, 1, 3 });
		mesh.vertices = vertices;
		mesh.triangles = triangles;
		mesh.uv = uv;
		mesh.RecalculateNormals();
		meshFilter.mesh = mesh;
		gameObject.transform.SetParent(parent, false);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.transform.localRotation = Quaternion.identity;
		gameObject.transform.localScale = Vector3.one;
		MeshCollider meshCollider = gameObject.AddComponent<MeshCollider>();
		meshCollider.sharedMesh = mesh;
		if (mat != null)
		{
			meshCollider.material = mat;
		}
	}

	private Transform SpawnSlopeOverlay(int segments)
	{
		Transform transform = Spawn(prefabs.slope).transform;
		GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Plane);
		obj.transform.SetParent(transform);
		obj.transform.localPosition = new Vector3(5f, 0f, -25f / (float)segments);
		obj.transform.localRotation = Quaternion.identity;
		obj.transform.localScale = new Vector3(1f, 1f, 5f / (float)segments);
		Collider component = obj.GetComponent<Collider>();
		if (component != null)
		{
			component.enabled = true;
		}
		MeshRenderer component2 = obj.GetComponent<MeshRenderer>();
		if (component2 != null)
		{
			component2.enabled = false;
		}
		transform.GetChild(0).Rotate(0.1f, 0f, 0f);
		transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, transform.localPosition.z);
		transform.GetChild(0).localPosition = new Vector3(transform.GetChild(0).localPosition.x, -5f, -5f);
		transform.localScale = new Vector3(1f, segments, segments);
		transform.GetChild(0).localScale = new Vector3(1f, 1f, 1.414214f);
		transform.Rotate(-90f, 0f, 0f);
		MeshCollider component3 = transform.GetComponent<MeshCollider>();
		if (component3 != null)
		{
			component3.enabled = false;
		}
		for (int i = 0; i < 2; i++)
		{
			Vector3 p = new Vector3(0f, 0f, (0f - MeshGap) / (float)segments);
			Vector3 p2 = new Vector3(0f, 0f, -50f / (float)segments);
			Vector3 p3 = new Vector3(0f, -10f, -10f - MeshGap / (float)segments);
			Vector3 p4 = new Vector3(0f, -10f, (-10f * (float)segments - 50f) / (float)segments);
			if (i == 0)
			{
				CreateQuad(transform, SlopeSlow, p, p2, p3, p4, "CustomQuad" + i, true);
			}
			else
			{
				CreateQuad(transform, SlopeSlow, p, p2, p3, p4, "CustomQuad" + i);
			}
			transform.GetChild(transform.childCount - 1).localPosition = new Vector3((float)i * 10f, 0f, 0f);
		}
		transform.GetComponent<BoxCollider>().enabled = false;
		transform.GetComponent<PlayMakerFSM>().enabled = false;
		transform.GetComponent<MeshRenderer>().enabled = false;
		return transform;
	}

	private void SpeedUpCountCheck()
	{
		if (SpeedUpCount.Value >= MaxRepeats)
		{
			repeats = MaxRepeats;
		}
		else
		{
			repeats = SpeedUpCount.Value;
		}
	}

	private void OneLapSwitch()
	{
		if (LapsComplete.Value > 1)
		{
			SpeedUpCountCheck();
			GenerateMediumRun();
		}
		else
		{
			GenerateSpeedTunnel();
		}
	}

	private void TwoLapSwitch()
	{
		if (LapsComplete.Value > 2)
		{
			SpeedUpCountCheck();
			GenerateHardRun();
		}
		else
		{
			GenerateSpeedTunnel();
		}
	}

	public void GenerateDropTunnel()
	{
		SpawnPos.transform.Translate(0f, -6f, 0f, Space.Self);
		drop = Spawn(prefabs.dropTunnel);
		SpawnPos.transform.Translate(0f, 0f, 0f - BlockLength, Space.Self);
		SpawnSlopeOverlay(6);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.tunnelArcLong);
		Spawn(prefabs.tunnelArcLongDanger);
		Spawn(prefabs.tCloseCam);
		Spawn(prefabs.slopeSpeedArrows, false);
		Spawn(prefabs.speedUpNoSpawn).transform.rotation = Quaternion.Euler(45f, 0f, 0f);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slopeSpeedArrows, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slopeSpeedArrows, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slopeSpeedArrows, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slopeSpeedArrows, false);
		if (CustomGame || PractiseSeed)
		{
			float num = ((!(SpeedMultiplier.text == string.Empty)) ? float.Parse(SpeedMultiplier.text) : 1f);
			Spawn(prefabs.speedUp).transform.Rotate(45f, 0f, 0f);
			for (int i = 0; (float)i < num - 1f; i++)
			{
				GameObject obj = Spawn(prefabs.speedUp);
				obj.GetComponent<SpeedUpHandler>().spawn = false;
				obj.transform.Rotate(45f, 0f, 0f);
			}
		}
		else
		{
			Spawn(prefabs.speedUp).transform.Rotate(45f, 0f, 0f);
		}
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.jump);
		Spawn(prefabs.score).transform.Rotate(45f, 0f, 0f);
		for (int j = 0; j < 15; j++)
		{
			UnityEngine.Random.Range(0, 1);
		}
	}

	private void GenerateSpeedTunnel()
	{
		SpawnPos.transform.Translate(0f, -2f, 20f);
		Spawn(prefabs.slope, false);
		SpawnSlopeOverlay(7);
		SpawnPos.transform.Translate(0f, 0f, BlockLength);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength);
		Spawn(prefabs.slopeSpeedArrows, false);
		Spawn(prefabs.tunnelArc);
		Spawn(prefabs.tunnelArcDanger);
		Spawn(prefabs.tCloseCam);
		Spawn(prefabs.speedUp).transform.Rotate(45f, 0f, 0f);
		SpawnPos.transform.Translate(0f, 0f, BlockLength);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength);
		SpawnPos.transform.Translate(0f, -0.05f, 0f, Space.Self);
		Spawn(prefabs.jump, true);
		Spawn(prefabs.score).transform.Rotate(45f, 0f, 0f);
		OffsetBuildings();
	}

	private void OffsetBuildings()
	{
		TrackSpawnerX.Value = SpawnPos.transform.position.x;
		PlayMakerFSM.BroadcastEvent("OffsetX");
	}

	private void Awake()
	{
		instance = this;
		LapsComplete = FsmVariables.GlobalVariables.FindFsmInt("LapsComplete");
		SpeedUpCount = FsmVariables.GlobalVariables.FindFsmInt("SpeedUpCount");
		TrackSpawnerX = FsmVariables.GlobalVariables.FindFsmFloat("TrackSpawnerX");
	}

	private void Start()
	{
		SphereStartingPos = sphere.transform.position;
	}

	private void Update()
	{
		if (CustomGame && Started && !SpeedTunnelGen)
		{
			if (LevelIndex >= LevelData.Count - 1)
			{
				if (InfiniteLoop && SpawnPos.transform.position.z - sphere.position.z < (float)MinDistance)
				{
					LoadObstacles(new List<string> { LevelData[LevelIndex] });
				}
			}
			else if (SpawnPos.transform.position.z - sphere.position.z < (float)MinDistance)
			{
				LoadObstacles(new List<string> { LevelData[LevelIndex] });
			}
		}
		if (LoadedObjects.Count <= 0)
		{
			return;
		}
		GameObject gameObject = LoadedObjects.Peek();
		if (gameObject == null)
		{
			LoadedObjects.Dequeue();
		}
		else if (Mathf.Abs(gameObject.transform.position.z - sphere.position.z) > (float)DeloadDistance)
		{
			GameObject gameObject2 = LoadedObjects.Peek();
			if (gameObject2.GetComponent<objectLogger>() != null)
			{
				gameObject2.GetComponent<objectLogger>().despawn();
			}
			UnityEngine.Object.Destroy(LoadedObjects.Dequeue());
		}
	}

	public void SpeedUp()
	{
		if (CustomGame)
		{
			if (SpeedTunnelGen)
			{
				int num = LevelData.IndexOf("speed", LevelIndex);
				if (num == -1)
				{
					num = LevelData.Count - 1;
				}
				List<string> range = LevelData.GetRange(LevelIndex, num - LevelIndex + 1);
				Debug.Log(string.Join(",", range.ToArray()));
				LoadObstacles(range);
			}
		}
		else
		{
			LapsComplete.Value++;
			SpeedUpCount.Value++;
			if (FsmVariables.GlobalVariables.FindFsmInt("Score").Value >= 50)
			{
				FsmVariables.GlobalVariables.FindFsmFloat("ProbabilityWeightForLongSect");
				LongWeight = 0f;
			}
			SpeedUpCountCheck();
			SpawnEasy();
		}
	}

	public void ResetGame()
	{
		Invoke("DelayedReset", 0.15f);
		Resources.UnloadUnusedAssets();
		if (CustomGame)
		{
			SetUpCustom();
		}
	}

	private void SetUpCustom()
	{
		Started = false;
		LevelData = Parser.ParseObstacles(CustomGameData.text);
		Debug.Log(string.Join(",", LevelData.ToArray()));
		InfiniteLoop = false;
		LevelIndex = 0;
		LoopIndex = 0;
	}

	private void LoadObstacles(List<string> obstacles)
	{
		SpawnBuildingsPos.transform.position = new Vector3(SpawnPos.transform.position.x, SpawnBuildingsPos.transform.position.y, SpawnBuildingsPos.transform.position.z);
		foreach (string obstacle in obstacles)
		{
			switch (obstacle)
			{
			case "#":
				InfiniteLoop = true;
				LevelIndex++;
				LoopIndex = LevelIndex;
				obstacles.RemoveRange(0, obstacles.IndexOf("#") + 1);
				if (obstacles.IndexOf("speed") == -1)
				{
					SpeedTunnelGen = false;
				}
				LoadObstacles(obstacles);
				return;
			case "slope":
				SpawnSlope();
				break;
			case "rng":
				SpawnEasyObsticle(false);
				break;
			case "tilt":
			case "slant":
				if (UnityEngine.Random.Range(0, 2) == 0)
				{
					SpawnTiltLeft(false);
				}
				else
				{
					SpawnTiltRight(false);
				}
				break;
			case "left":
			case "lslant":
			case "leftslant":
			case "ltilt":
			case "lefttilt":
				SpawnTiltLeft(false);
				break;
			case "right":
			case "rslant":
			case "rightslant":
			case "rtilt":
			case "righttilt":
				SpawnTiltRight(false);
				break;
			case "straight":
			case "thin":
				SpawnThin(false);
				break;
			case "treblock":
				SpawnTreblock(false);
				break;
			case "tunnel":
			case "deathtunnel":
				SpawnDeathTunnel(false);
				break;
			case "snake":
			case "dogleg":
				SpawnDogleg(false);
				break;
			case "firstsnake":
			case "fsnake":
				SpawnPos.transform.Translate(0f, -20f, 20f, Space.Self);
				SpawnDogleg(false);
				break;
			case "hori":
			case "hor":
				SpawnHors(false);
				break;
			case "vert":
				SpawnVerts(false);
				break;
			case "split":
				SpawnSplit();
				break;
			case "speed":
			case "speedtunnel":
				GenerateSpeedTunnel();
				break;
			default:
			{
				int result = 0;
				if (obstacle.StartsWith("slope") && int.TryParse(obstacle.Substring(5), out result) && result > 0)
				{
					SpawnPos.transform.Translate(0f, -2f, 20f, Space.Self);
					Spawn(prefabs.slope, false);
					SpawnSlopeOverlay(result);
					for (int i = 1; i < result; i++)
					{
						SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
						Spawn(prefabs.slope, false);
					}
					Spawn(prefabs.score).transform.Rotate(45f, 0f, 0f);
				}
				break;
			}
			}
			if (LevelIndex == LevelData.Count - 1)
			{
				if (InfiniteLoop)
				{
					LevelIndex = LoopIndex;
				}
			}
			else
			{
				LevelIndex++;
			}
		}
		Started = true;
	}

	private void DelayedReset()
	{
		sphere.transform.position = new Vector3(5f, 10.449f, -4.129f);
		sphere.GetComponent<Rigidbody>().velocity = Vector3.zero;
		LapsComplete = LapsComplete_reset;
		repeats = repeats_reset;
		SpeedUpCount = SpeedUpCount_reset;
		FsmVariables.GlobalVariables.FindFsmFloat("ProbabilityWeightForLongSect");
		LongWeight = LongWeight_reset;
		SpeedTunnelGen = GenerationMode.text == "Speedtunnel Based";
		GenerateDropTunnel();
		if (CustomGame && !SpeedTunnelGen)
		{
			List<string> range = LevelData.GetRange(0, Math.Min(PreloadCount, LevelData.Count));
			LoadObstacles(range);
		}
	}

	private void SpawnEasy()
	{
		FsmVariables.GlobalVariables.FindFsmFloat("ProbabilityWeightForLongSect");
		switch (WeightedRandom.GetWeightedRandom(new List<WeightedRandom.Entry>
		{
			new WeightedRandom.Entry
			{
				name = "easy",
				weight = RNGWeight
			},
			new WeightedRandom.Entry
			{
				name = "thin",
				weight = LongWeight * StraightWeight
			},
			new WeightedRandom.Entry
			{
				name = "lefttilt",
				weight = LeftSlantWeight
			},
			new WeightedRandom.Entry
			{
				name = "righttilt",
				weight = RightSlantWeight
			}
		}).name)
		{
		case "easy":
			SpawnEasyObsticle();
			break;
		case "thin":
			SpawnThin();
			break;
		case "lefttilt":
			SpawnTiltLeft();
			break;
		case "righttilt":
			SpawnTiltRight();
			break;
		}
	}

	private void SpawnSlope()
	{
		SpawnPos.transform.Translate(0f, -2f, 20f, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnSlopeOverlay(1);
		Spawn(prefabs.score).transform.Rotate(45f, 0f, 0f);
	}

	private void SpawnSplit()
	{
		SpawnPos.transform.Translate(0f, -2f, 20f, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnSlopeOverlay(1);
		Spawn(prefabs.SplitSlope);
		Spawn(prefabs.score).transform.Rotate(45f, 0f, 0f);
	}

	private void SpawnEasyObsticle(bool repeat = true)
	{
		repeats--;
		SpawnPos.transform.Translate(0f, -2f, 20f, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnSlopeOverlay(3);
		Spawn(prefabs.deathTower).transform.Translate(-20f, 10f, 0f, Space.World);
		Spawn(prefabs.deathTower).transform.Translate(20f, 10f, 0f, Space.World);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		Spawn(prefabs.obsticleLeft).transform.Translate(UnityEngine.Random.Range(0f, 6.5f), 0f, 0f, Space.World);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		Spawn(prefabs.score).transform.Rotate(45f, 0f, 0f);
		if (repeat && repeats <= 0)
		{
			OneLapSwitch();
		}
		else if (repeat)
		{
			SpawnEasyObsticle();
		}
		repeats--;
	}

	private void SpawnThin(bool repeat = true)
	{
		repeats--;
		SpawnPos.transform.Translate(0f, -2f, 10f, Space.Self);
		Spawn(prefabs.thin);
		SpawnPos.transform.Translate(-2.6f, 0f, 80f, Space.Self);
		Spawn(prefabs.score).transform.Rotate(45f, 0f, 0f);
		SpawnPos.transform.Translate(0f, 0f, -5f, Space.Self);
		if (repeat && repeats <= 0)
		{
			OneLapSwitch();
		}
		else if (repeat)
		{
			SpawnThin();
		}
		repeats--;
	}

	private void SpawnTiltLeft(bool repeat = true)
	{
		repeats--;
		SpawnPos.transform.Translate(0f, -6f, 20f, Space.Self);
		GameObject obj = Spawn(prefabs.slopeWideTiltLeft, false);
		Transform parent = obj.transform;
		PhysicMaterial mat = null;
		Collider componentInChildren = obj.GetComponentInChildren<Collider>();
		if (componentInChildren != null)
		{
			mat = componentInChildren.material;
		}
		else
		{
			Debug.LogWarning("No Collider found on slopeWideTiltLeft prefab to get PhysicMaterial from!");
		}
		Vector3 p = new Vector3(0f, 0f, -5f);
		Vector3 p2 = new Vector3(16.753f, 0f, 5f);
		Vector3 p3 = new Vector3(0f, -50f, -55f);
		Vector3 p4 = new Vector3(16.753f, -50f, -45f);
		CreateQuad(parent, mat, p, p2, p3, p4, "CustomQuad0");
		Vector3 p5 = new Vector3(0f, 0f, -5f);
		Vector3 p6 = new Vector3(16.753f, 0f, 5f);
		Vector3 p7 = new Vector3(0f, 0f, -55f);
		Vector3 p8 = new Vector3(16.753f, 0f, -45f);
		CreateQuad(parent, mat, p5, p6, p7, p8, "CustomQuad1", true);
		Vector3 p9 = new Vector3(0f, 0f, -5f - MeshGap);
		Vector3 p10 = new Vector3(0f, 0f, -55f);
		Vector3 p11 = new Vector3(0f, -50f, -55f - MeshGap);
		Vector3 p12 = new Vector3(0f, -50f, -105f);
		CreateQuad(parent, mat, p9, p10, p11, p12, "CustomQuad2", true);
		Vector3 p13 = new Vector3(16.753f, 0f, 5f - MeshGap);
		Vector3 p14 = new Vector3(16.753f, 0f, -45f);
		Vector3 p15 = new Vector3(16.753f, -50f, -45f - MeshGap);
		Vector3 p16 = new Vector3(16.753f, -50f, -95f);
		CreateQuad(parent, mat, p13, p14, p15, p16, "CustomQuad3");
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slopeWideTiltLeft, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slopeWideTiltLeft, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slopeWideTiltLeft, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slopeWideTiltLeft, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.score).transform.Rotate(45f, 0f, 0f);
		SpawnPos.transform.Translate(0f, -2f, -10f, Space.Self);
		if (repeat && repeats <= 0)
		{
			OneLapSwitch();
		}
		else if (repeat)
		{
			switch (UnityEngine.Random.Range(0, 2))
			{
			case 0:
				SpawnTiltLeft();
				break;
			case 1:
				SpawnTiltRight();
				break;
			}
		}
		repeats--;
	}

	private void SpawnTiltRight(bool repeat = true)
	{
		repeats--;
		SpawnPos.transform.Translate(0f, -6f, 20f, Space.Self);
		GameObject obj = Spawn(prefabs.slopeWideTiltRight, false);
		Transform parent = obj.transform;
		PhysicMaterial mat = null;
		Collider componentInChildren = obj.GetComponentInChildren<Collider>();
		if (componentInChildren != null)
		{
			mat = componentInChildren.material;
		}
		else
		{
			Debug.LogWarning("No Collider found on slopeWideTiltRight prefab to get PhysicMaterial from!");
		}
		Vector3 p = new Vector3(0f, 0f, 5f);
		Vector3 p2 = new Vector3(16.753f, 0f, -5f);
		Vector3 p3 = new Vector3(0f, -50f, -45f);
		Vector3 p4 = new Vector3(16.753f, -50f, -55f);
		CreateQuad(parent, mat, p, p2, p3, p4, "CustomQuad0");
		Vector3 p5 = new Vector3(0f, 0f, 5f);
		Vector3 p6 = new Vector3(16.753f, 0f, -5f);
		Vector3 p7 = new Vector3(0f, 0f, -45f);
		Vector3 p8 = new Vector3(16.753f, 0f, -55f);
		CreateQuad(parent, mat, p5, p6, p7, p8, "CustomQuad1", true);
		Vector3 p9 = new Vector3(0f, 0f, 5f - MeshGap);
		Vector3 p10 = new Vector3(0f, 0f, -45f);
		Vector3 p11 = new Vector3(0f, -50f, -45f - MeshGap);
		Vector3 p12 = new Vector3(0f, -50f, -95f);
		CreateQuad(parent, mat, p9, p10, p11, p12, "CustomQuad2", true);
		Vector3 p13 = new Vector3(16.753f, 0f, -5f - MeshGap);
		Vector3 p14 = new Vector3(16.753f, 0f, -55f);
		Vector3 p15 = new Vector3(16.753f, -50f, -55f - MeshGap);
		Vector3 p16 = new Vector3(16.753f, -50f, -105f);
		CreateQuad(parent, mat, p13, p14, p15, p16, "CustomQuad3");
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slopeWideTiltRight, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slopeWideTiltRight, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slopeWideTiltRight, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slopeWideTiltRight, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.score).transform.Rotate(45f, 0f, 0f);
		SpawnPos.transform.Translate(0f, -2f, -10f, Space.Self);
		if (repeat && repeats <= 0)
		{
			OneLapSwitch();
		}
		else if (repeat)
		{
			switch (UnityEngine.Random.Range(0, 2))
			{
			case 0:
				SpawnTiltLeft();
				break;
			case 1:
				SpawnTiltRight();
				break;
			}
		}
		repeats--;
	}

	private void GenerateMediumRun()
	{
		FsmVariables.GlobalVariables.FindFsmFloat("ProbabilityWeightForLongSect");
		string text = WeightedRandom.GetWeightedRandom(new List<WeightedRandom.Entry>
		{
			new WeightedRandom.Entry
			{
				name = "5obstacles",
				weight = TreblockWeight
			},
			new WeightedRandom.Entry
			{
				name = "deathtunnel",
				weight = DeathTunnelWeight
			},
			new WeightedRandom.Entry
			{
				name = "dogleg",
				weight = LongWeight * SnakeWeight
			},
			new WeightedRandom.Entry
			{
				name = "doglegmirrored",
				weight = LongWeight * DoglegMirroredWeight
			}
		}).name;
		switch (text)
		{
		default:
		{
			bool flag = text == "doglegmirrored";
			break;
		}
		case "5obstacles":
			SpawnTreblock();
			break;
		case "deathtunnel":
			SpawnDeathTunnel();
			break;
		case "dogleg":
			SpawnPos.transform.Translate(0f, -20f, 20f, Space.Self);
			SpawnDogleg();
			break;
		}
	}

	private void SpawnTreblock(bool repeat = true)
	{
		repeats--;
		SpawnPos.transform.Translate(UnityEngine.Random.Range(-5f, 5f), -7f, 20f, Space.Self);
		Spawn(prefabs.slope);
		SpawnSlopeOverlay(16).Translate(0f, 0f, 0f);
		Spawn(prefabs.deathTower).transform.Translate(-20f, 10f, 0f);
		Spawn(prefabs.deathTower).transform.Translate(20f, 10f, 0f);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		Spawn(prefabs.obsticleLeftRight);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		Spawn(prefabs.obsticleMiddle);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		Spawn(prefabs.obsticleLeftRight);
		Spawn(prefabs.score).transform.Rotate(45f, 0f, 0f);
		if (repeat && repeats <= 0)
		{
			TwoLapSwitch();
		}
		else if (repeat)
		{
			SpawnTreblock();
		}
	}

	private void SpawnDeathTunnel(bool repeat = true)
	{
		repeats--;
		SpawnPos.transform.Translate(UnityEngine.Random.Range(-5f, 5f), -7f, 20f, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnSlopeOverlay(8);
		Spawn(prefabs.deathTower).transform.Translate(-20f, 10f, 0f);
		Spawn(prefabs.deathTower).transform.Translate(20f, 10f, 0f);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		Spawn(prefabs.tunnel);
		Spawn(prefabs.tunnelRoof);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		SpawnPos.transform.Translate(0f, -0.05f, 0f, Space.Self);
		Spawn(prefabs.jumpGapMid, true);
		Spawn(prefabs.score).transform.Rotate(45f, 0f, 0f);
		if (repeat && repeats <= 0)
		{
			TwoLapSwitch();
		}
		else if (repeat)
		{
			SpawnDeathTunnel();
		}
	}

	private void SpawnDogleg(bool repeat = true)
	{
		repeats--;
		SpawnPos.transform.Translate(UnityEngine.Random.Range(-5f, 5f), -5f, 9f, Space.Self);
		Spawn(prefabs.dogleg);
		SpawnPos.transform.Translate(0f, 0f, 76.84f);
		SpawnPos.transform.Translate(-2.6f, 0f, 80f);
		Spawn(prefabs.score).transform.Rotate(45f, 0f, 0f);
		if (repeat && repeats <= 0)
		{
			TwoLapSwitch();
		}
		else if (repeat)
		{
			SpawnDogleg();
		}
	}

	private void SpawnDoglegMirrored()
	{
		repeats--;
		float x = UnityEngine.Random.Range(-5f, 5f);
		SpawnPos.transform.Translate(x, -3f, 9f);
		Spawn(prefabs.thinNoJump);
		SpawnPos.transform.Translate(0f, 0f, 76.84f);
		Spawn(prefabs.dogleg).transform.localScale = new Vector3(-1f, 1f, 1f);
		SpawnPos.transform.Translate(-2.6f, 0f, 80f, Space.Self);
		Spawn(prefabs.score).transform.Rotate(45f, 0f, 0f);
	}

	private void GenerateHardRun()
	{
		switch (WeightedRandom.GetWeightedRandom(new List<WeightedRandom.Entry>
		{
			new WeightedRandom.Entry
			{
				name = "verts",
				weight = VertsWeight
			},
			new WeightedRandom.Entry
			{
				name = "thinswitch",
				weight = ThinSwitchWeight
			},
			new WeightedRandom.Entry
			{
				name = "hors",
				weight = HorWeight
			}
		}).name)
		{
		case "verts":
			SpawnVerts();
			break;
		case "hors":
			SpawnHors();
			break;
		case "thinswitch":
			break;
		}
	}

	private void SpawnVerts(bool repeat = true)
	{
		repeats--;
		VertRepeats++;
		SpawnPos.transform.Translate(UnityEngine.Random.Range(-3f, 3f), -3f, 22f, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnSlopeOverlay(6);
		Spawn(prefabs.deathTower).transform.Translate(-20f, 10f, 0f);
		Spawn(prefabs.deathTower).transform.Translate(20f, 10f, 0f);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		Spawn(prefabs.updown1);
		Spawn(prefabs.updown2).transform.Translate(3.333333f, 0f, 0f, Space.Self);
		Spawn(prefabs.updown3).transform.Translate(6.666667f, 0f, 0f, Space.Self);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		Spawn(prefabs.score).transform.Rotate(45f, 0f, 0f);
		if (repeat && repeats <= 0)
		{
			for (int i = 0; i < 45 * VertRepeats; i++)
			{
				UnityEngine.Random.Range(0, 1);
			}
			VertRepeats = 0;
			GenerateSpeedTunnel();
		}
		else if (repeat)
		{
			SpawnVerts();
		}
	}

	private void SpawnHors(bool repeat = true)
	{
		repeats--;
		HorRepeats++;
		SpawnPos.transform.Translate(UnityEngine.Random.Range(-3f, 3f), -3f, 22f, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnSlopeOverlay(4);
		Spawn(prefabs.deathTower).transform.Translate(-20f, 10f, 0f);
		Spawn(prefabs.deathTower).transform.Translate(20f, 10f, 0f);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		Spawn(prefabs.mover).transform.Translate(-5f, 0f, 0f);
		SpawnPos.transform.Translate(0f, 0f, BlockLength, Space.Self);
		Spawn(prefabs.slope, false);
		Spawn(prefabs.score).transform.Rotate(45f, 0f, 0f);
		if (repeat && repeats <= 0)
		{
			for (int i = 0; i < 15 * HorRepeats; i++)
			{
				UnityEngine.Random.Range(0, 1);
			}
			HorRepeats = 0;
			GenerateSpeedTunnel();
		}
		else if (repeat)
		{
			SpawnHors();
		}
	}
}