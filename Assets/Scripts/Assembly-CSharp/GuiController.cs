using System;
using System.Collections.Generic;
using Canvas;
using HutongGames.PlayMaker;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class GuiController : MonoBehaviour
{
	public static GuiController instance;

	public Rigidbody sphere;

	public Camera cam;

	public PlayMakerFSM SpeedManagerFSM;

	public Transform SpawnPool;

	public InGameUI inGameUi;

	public Text SplitsDisplay;

	public AudioSource InGameAudio;

	public Text SpecialRunDisplay;

	public GUIText ScoreDisplay;

	public Text GameOverSeed;

	public GameObject Background;

	public GameObject SeedInputToggle;

	public InputField SeedInput;

	public int seed;

	public bool setseed;

	public bool specialSeed;

	public bool illegitimateRun;

	public bool InGame;

	public bool runJustResetted;

	[SerializeField]
	public Text ResetAngularVel;

	[Space(10f)]
	[Header("Seed Thingys")]
	public SeedManager SeedMan;

	public Mesh sphereMesh;

	public Mesh cubeMesh;

	public Material sphereMaterial;

	public Material cubeMaterial;

	public Text ghost;

	public GameObject mainCam;

	public GameObject FPSCam;

	public GameObject TopdownCam;

	public GameObject DebugMenu;

	public Text DebugEnabledToggle;

	public bool NoDeath;

	[Space(10f)]
	public Generation gen;

	public StatsHandler stats;

	private PlayMakerFSM eventManagerFsm;

	private FsmInt fsmScoreInt;

	public FsmInt fsmHighScoreInt;

	public GameObject menuScreen;

	public GameObject settingsScreen;

	public GameObject creditScreen;

	public GameObject gameOverScreen;

	public GameObject quitGameScreen;

	public GameObject customScreen;

	public GameObject skinScreen;

	public Text bestScoreText;

	public Text scoreText;

	public Text timerText;

	public GameState currentState = GameState.MENU;

	private GameState prevState;

	public static int adsCounter;

	private Vector3 SphereStartPos;

	public List<string> MODIFIERS = new List<string>();

	[Space(10f)]
	public Text QuickResetTime;

	public Text QuickResetDisplay;

	private float fadeTimer;

	private bool isFading;

	private bool hasRunFunction;

	private string Page1 = "Syntax:\r\n\tOBSTACLE-AMOUNT\r\n\t\r\n\tObstacles are separated by commas.\r\n\tGroup a set of obstacles to loop them together with [square brackets].\r\n\tIf no amount is given, 1 obstacle will be generated.\r\n\tIf the amount 0 is given, the obstacle will repeat infinitely.\r\n\t\r\n\tExample:\r\n\trng-2, [tunnel, slant]-0\r\n\t\r\n\tStarting speed replicates the number of speed ups. For example, a starting speed of 10 is equivalent to touching 10 speedups.\r\n\tA Starting speed of 1 is the default value, if nothing is entered.";

	private string Page2 = "Obstacles:\r\n\tslope(_), (slope5 = slope of length 5)\r\n\trng,\r\n\tslant/tilt,\r\n\tleft/lslant/ltilt,\r\n\tnright/rslant/rtilt,\r\n\tstraight/thin,\r\n\ttreblock,\r\n\ttunnel/deathtunnel,\r\n\tsnake/dogleg,\r\n\tfirstsnake/fsnake, (snake + dropdown)\r\n\thor/hori,\r\n\tvert,\r\n\tspeedtunnel/speed,\r\n\t\r\n\tSlashes separate valid names for the same obstacle.\r\n\t\r\n\tDistance Based Generation generates obstacles as you go, while Speedtunnel Based generates everytime a speed trigger is contacted.";

	private int page = 1;

	private int prevHighScore;

	public const string pbName = "data.pb";

	private bool canReset = true;

	private int highScoreBeforeRun = -1;

	public recorder rec;

	public GameObject quitResetButton;

	[HideInInspector]
	public bool runIsFromGallery;

	public galleryManager galMan;

	public GameObject saveObj;

	public MenuBackgroundReplay backgroundReplay;

	[Header("Sound Effects")]
	public AudioClip speedUpSound;

	public AudioClip deathSound;

	private AudioSource effects;

	[Header("Speed Up Zoom")]
	public float zoomAmount = 12f;

	public float zoomOutTime = 0.15f;

	public float zoomInTime = 1.2f;

	private float zoomOffset;

	private Coroutine zoomRoutine;

	private void Awake()
	{
		instance = this;
	}

	private void Start()
	{
		gen = Generation.instance;
		for (int i = 0; i < Fsm.FsmList.Count; i++)
		{
			Fsm fsm = Fsm.FsmList[i];
			if (fsm.FsmComponent.FsmName == "EventManager")
			{
				eventManagerFsm = fsm.FsmComponent;
			}
		}
		fsmScoreInt = FsmVariables.GlobalVariables.GetFsmInt("Score");
		fsmHighScoreInt = FsmVariables.GlobalVariables.GetFsmInt("HighScoreVar");
		ShowSettings();
		Invoke("InitializeSettingsLoop", 0.005f);
	}

	private void InitializeSettingsLoop()
	{
		HideAllScreens();
		ShowMenu();
	}

	private void CalculateStats()
	{
		float num = float.Parse(ScoreDisplay.text);
		float newValue = inGameUi.RunDeathPoint - inGameUi.RunBeginPoint;
		float topSpeed = inGameUi.topSpeed;
		float newValue2 = Mathf.Clamp(sphere.transform.position.z - SphereStartPos.z, 0f, sphere.transform.position.z - SphereStartPos.z);
		float num2 = Mathf.Abs(inGameUi.split50 - inGameUi.RunBeginPoint);
		float newValue3 = Mathf.Abs(inGameUi.split100 - inGameUi.RunBeginPoint);
		if (!illegitimateRun && !setseed && !gen.CustomGame)
		{
			stats.IncrementStat("TimePlayed", newValue);
			stats.IncrementStat("GamesPlayed");
			stats.SetNewAverage("AverageScore", num);
			stats.IncrementStat("TotalScore", num);
			stats.CompareAndSetStat("LongestRun", newValue, true);
			stats.SetNewAverage("AverageRun", newValue);
			stats.CompareAndSetStat("HighestSpeed", topSpeed, true);
			stats.IncrementStat("TotalDistance", newValue2);
			if (num >= 50f)
			{
				Debug.Log(!PlayerPrefs.HasKey("PlayerSplitsProgress"));
				Debug.Log(PlayerPrefs.GetInt("PlayerSplitsProgress") == 0);
				Debug.Log(num2);
				if (!PlayerPrefs.HasKey("PlayerSplitsProgress") || PlayerPrefs.GetInt("PlayerSplitsProgress") == 0)
				{
					PlayerPrefs.SetInt("PlayerSplitsProgress", 1);
				}
				stats.CompareAndSetStat("Split50", num2, false);
			}
			if (num >= 100f)
			{
				PlayerPrefs.SetInt("PlayerSplitsProgress", 2);
				stats.CompareAndSetStat("Split100", newValue3, false);
			}
		}
		else if (gen.CustomGame || specialSeed)
		{
			stats.IncrementStat("Custom-TimePlayed", newValue);
			stats.IncrementStat("Custom-GamesPlayed");
			stats.SetNewAverage("Custom-AverageScore", num);
			stats.IncrementStat("Custom-TotalScore", num);
			stats.CompareAndSetStat("Custom-LongestRun", newValue, true);
			stats.SetNewAverage("Custom-AverageRun", newValue);
			stats.CompareAndSetStat("Custom-HighestSpeed", topSpeed, true);
			stats.IncrementStat("Custom-TotalDistance", newValue2);
			if (num >= 50f)
			{
				if (!PlayerPrefs.HasKey("Custom-PlayerSplitsProgress") || PlayerPrefs.GetInt("Custom-PlayerSplitsProgress") == 0)
				{
					PlayerPrefs.SetInt("Custom-PlayerSplitsProgress", 1);
				}
				stats.CompareAndSetStat("Custom-Split50", num2, false);
			}
			if (num >= 100f)
			{
				PlayerPrefs.SetInt("Custom-PlayerSplitsProgress", 2);
				stats.CompareAndSetStat("Custom-Split100", newValue3, false);
			}
		}
		else if (setseed && !specialSeed)
		{
			stats.IncrementStat("Seeded-TimePlayed", newValue);
			stats.IncrementStat("Seeded-GamesPlayed");
			stats.SetNewAverage("Seeded-AverageScore", num);
			stats.IncrementStat("Seeded-TotalScore", num);
			stats.CompareAndSetStat("Seeded-LongestRun", newValue, true);
			stats.SetNewAverage("Seeded-AverageRun", newValue);
			stats.CompareAndSetStat("Seeded-HighestSpeed", topSpeed, true);
			stats.IncrementStat("Seeded-TotalDistance", newValue2);
			if (num >= 50f)
			{
				if (!PlayerPrefs.HasKey("Seeded-PlayerSplitsProgress") || PlayerPrefs.GetInt("Seeded-PlayerSplitsProgress") == 0)
				{
					PlayerPrefs.SetInt("Seeded-PlayerSplitsProgress", 1);
				}
				stats.CompareAndSetStat("Seeded-Split50", num2, false);
			}
			if (num >= 100f)
			{
				PlayerPrefs.SetInt("Seeded-PlayerSplitsProgress", 2);
				stats.CompareAndSetStat("Seeded-Split100", newValue3, false);
			}
		}
		stats.UpdateStats();
	}

	private void Update()
	{
		float result;
		if (QuickResetTime.text == "Off" || !float.TryParse(QuickResetTime.text, out result))
		{
			return;
		}
		if (Input.GetAxis("ResetRun") > 0f && InGame && !hasRunFunction)
		{
			if (!isFading)
			{
				isFading = true;
				fadeTimer = 0f;
				QuickResetDisplay.color = new Color(QuickResetDisplay.color.r, QuickResetDisplay.color.g, QuickResetDisplay.color.b, 0f);
			}
			fadeTimer += Time.deltaTime;
			float a = Mathf.Clamp01(fadeTimer / result);
			QuickResetDisplay.color = new Color(QuickResetDisplay.color.r, QuickResetDisplay.color.g, QuickResetDisplay.color.b, a);
			if (fadeTimer >= result && canReset)
			{
				canReset = false;
				runJustResetted = true;
				missedPoints.singleton.setDetection(false);
				Handle_ShowGameOver();
				PlayMakerFSM.BroadcastEvent("Reset Game");
				HandlePlay_GameOver();
				cam.fieldOfView = 60f;
				inGameUi.DisableUI();
				sphere.angularVelocity = Vector3.zero;
				sphere.rotation = Quaternion.identity;
				inGameUi.StartGameUILoop();
				hasRunFunction = true;
				QuickResetDisplay.color = new Color(QuickResetDisplay.color.r, QuickResetDisplay.color.g, QuickResetDisplay.color.b, 0f);
				isFading = false;
			}
		}
		else if (Input.GetAxis("ResetRun") == 0f)
		{
			hasRunFunction = false;
			isFading = false;
			fadeTimer = 0f;
			QuickResetDisplay.color = new Color(QuickResetDisplay.color.r, QuickResetDisplay.color.g, QuickResetDisplay.color.b, 0f);
		}
	}

	private void SphereStartPosLoop()
	{
		if (!playback.singleton.running)
		{
			missedPoints.singleton.setDetection(true);
		}
		canReset = true;
		SphereStartPos = sphere.transform.position;
	}

	public void HandlePlayClick(bool custom)
	{	
		if (backgroundReplay != null)
		{
			backgroundReplay.StopBackground();
		}
		SetPaused(false);
		SetPaused(false);
		ResetZoom();
		recorder.singleton.specialText = string.Empty;
		trailFix.singleton.trail.SetActive(true);
		runJustResetted = false;
		highScoreBeforeRun = PlayerPrefs.GetInt("data.pb");
		FsmVariables.GlobalVariables.GetFsmInt("Score").Value = 0;
		deathHandler.singleton.isDead = false;
		missedPoints.singleton.trueScore = 0;
		runIsFromGallery = false;
		playback.singleton.fallOutZone.gameObject.SetActive(true);
		for (int i = 0; i < SpawnPool.childCount; i++)
		{
			Transform child = SpawnPool.GetChild(i);
			if (child.gameObject.activeSelf)
			{
				UnityEngine.Object.Destroy(child.gameObject);
			}
		}
		if (ResetAngularVel.text == "L")
		{
			sphere.angularVelocity = Vector3.zero;
			sphere.rotation = Quaternion.identity;
		}
		gen.CustomGame = custom;
		ScoreDisplay.text = "0";
		SpecialRunDisplay.text = string.Empty;
		setseed = false;
		specialSeed = false;
		illegitimateRun = false;
		InGame = true;
		Background.SetActive(false);
		InGameAudio.Play();
		SeedMan.Cleanup();
		Seed seed = SeedMan.CheckSeed(SeedInput.text);
		if (seed != null)
		{
			UnityEngine.Random.InitState(DateTime.Now.GetHashCode());
			this.seed = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
			illegitimateRun = seed.Illegitimate;
			specialSeed = true;
		}
		else if (SeedInput.text == string.Empty)
		{
			UnityEngine.Random.InitState(DateTime.Now.GetHashCode());
			this.seed = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
		}
		else
		{
			setseed = true;
			int result;
			if (int.TryParse(SeedInput.text, out result))
			{
				this.seed = result;
			}
			else
			{
				this.seed = SeedInput.text.GetHashCode();
			}
		}
		illegitimateRun = (illegitimateRun | custom) || setseed;
		UnityEngine.Random.InitState(this.seed);
		GameOverSeed.text = "Seed: " + this.seed;
		if (custom && setseed)
		{
			SpecialRunDisplay.text = "Custom Game, Seeded (" + this.seed + ")";
			recorder.singleton.specialText = SpecialRunDisplay.text;
		}
		else if (custom)
		{
			SpecialRunDisplay.text = "Custom Game";
			recorder.singleton.specialText = SpecialRunDisplay.text;
		}
		else if (setseed)
		{
			SpecialRunDisplay.text = "Seeded (" + this.seed + ")";
			GameOverSeed.text += " (Set)";
			recorder.singleton.specialText = SpecialRunDisplay.text;
		}
		if (MODIFIERS.Count > 0)
		{
			illegitimateRun = true;
		}
		List<string> list = new List<string>();
		foreach (Seed seed2 in SeedMan.seeds)
		{
			if (seed2.used)
			{
				list.Add(seed2.Indicator);
			}
		}
		string text = string.Join(", ", list.ToArray());
		Text specialRunDisplay = SpecialRunDisplay;
		specialRunDisplay.text = specialRunDisplay.text + ((!(SpecialRunDisplay.text == string.Empty)) ? ", " : string.Empty) + text;
		SpecialRunDisplay.text = SpecialRunDisplay.text.Trim(' ', ',');
		recorder.singleton.specialText = specialRunDisplay.text;
		currentState = GameState.GAME;
		PlayMakerFSM.BroadcastEvent("Reset Game");
		gen.ResetGame();
		HideAllScreens();
		rec.start_recording();
		inGameUi.StartGameUILoop();
		Invoke("SphereStartPosLoop", 0.15f);
	}

	public void HandleHelpClick(GameObject display)
	{
		display.SetActive(!display.activeSelf);
	}

	public void HandleHelpScroll(Text label)
	{
		page++;
		if (page == 3)
		{
			page = 1;
			label.text = Page1;
		}
		else if (page == 2)
		{
			label.text = Page2;
		}
	}

	public void ToggleGenMode(Text label)
	{
		string[] array = new string[2] { "Distance Based", "Speedtunnel Based" };
		int num = Array.IndexOf(array, label.text);
		num = (num + 1) % array.Length;
		label.text = array[num];
	}

	public void HandlePlay_Main()
	{
		HandlePlayClick(false);
	}	
	public void HandlePlay_Skins()
	{
		ShowSkins();
	}

	public void HandlePlay_Custom()
	{
		HandlePlayClick(true);
	}

	public void HandlePlay_GameOver()
	{
		HandlePlayClick(gen.CustomGame);
	}

	public void HandleMainMenu_LeaderboardClick()
	{
	}

	public void HandleGameOver_ShowAdClick()
	{
	}

	public void ShowAdTimer()
	{
	}

	public void ShowAdOnGameover()
	{
	}

	public void HandleMainMenu_SettingsClick()
	{
		ShowSettings();
	}

	public void HandleCustomGameClick()
	{
		ShowCustomGame();
	}

	public void HandleMainMenu_CreditsClick()
	{
		ShowCredits();
	}

	public void Handle_BackClick()
	{
		ShowMenu();
		Background.SetActive(true);
		SpecialRunDisplay.text = string.Empty;
	}

	public void Handle_ShowGameOver()
	{
		SetPaused(false);
		ResetZoom();
		missedPoints.singleton.setDetection(false);
		SpecialRunDisplay.text = "";
		rec.stop_recording();
		int value = FsmVariables.GlobalVariables.GetFsmInt("Score").Value;
		int value2 = FsmVariables.GlobalVariables.GetFsmInt("HighScoreVar").Value;
		if (!runJustResetted && PlayerPrefs.GetInt("SaveAuto", 1) != -1)
		{
			galMan.SaveLastRun(-1);
		}
		if (value > highScoreBeforeRun && !illegitimateRun)
		{
			galMan.SaveLastRun(-2);
		}
		InGame = false;
		Cursor.lockState = CursorLockMode.None;
		Cursor.visible = true;
		InGameAudio.Stop();
		if (!runJustResetted)
		{
			PlayEffect(deathSound);
		}
		SetPB(int.Parse(ScoreDisplay.text));
		ShowGameOverScreen();
		SeedMan.Cleanup();
		Background.SetActive(true);
		if (ResetAngularVel.text == "L")
		{
			sphere.angularVelocity = Vector3.zero;
			sphere.rotation = Quaternion.identity;
		}
		inGameUi.DisableUI();
		gen.Started = false;
		for (int i = 0; i < SpawnPool.childCount; i++)
		{
			Transform child = SpawnPool.GetChild(i);
			if (child.gameObject.activeSelf)
			{
				UnityEngine.Object.Destroy(child.gameObject);
			}
		}
		CalculateStats();
		float num = float.Parse(ScoreDisplay.text);
		float timeInSeconds = Mathf.Abs(inGameUi.split50 - inGameUi.RunBeginPoint);
		float timeInSeconds2 = Mathf.Abs(inGameUi.split100 - inGameUi.RunBeginPoint);
		SplitsDisplay.text = string.Empty;
		Text splitsDisplay = SplitsDisplay;
		splitsDisplay.text = splitsDisplay.text + "50: " + ((!(num >= 50f)) ? "None" : stats.FormatTime(timeInSeconds)) + "\n";
		Text splitsDisplay2 = SplitsDisplay;
		splitsDisplay2.text = splitsDisplay2.text + "100: " + ((!(num >= 100f)) ? "None" : stats.FormatTime(timeInSeconds2));
	}

	public void PostScore()
	{
	}

	public void ShowInterstitial()
	{
	}

	private void HideAllScreens()
	{
		menuScreen.SetActive(false);
		settingsScreen.SetActive(false);
		creditScreen.SetActive(false);
		gameOverScreen.SetActive(false);
		quitGameScreen.SetActive(false);
		customScreen.SetActive(false);
		skinScreen.SetActive(false);
	}

	private void ShowMenu()
	{
		SetPaused(false);
		currentState = GameState.MENU;
		HideAllScreens();
		menuScreen.SetActive(true);
		Background.SetActive(true);
	}

	private void ShowCustomGame()
	{
		currentState = GameState.CUSTOM;
		HideAllScreens();
		customScreen.SetActive(true);
		Background.SetActive(true);
	}

	private void ShowSettings()
	{
		currentState = GameState.SETTINGS;
		HideAllScreens();
		settingsScreen.SetActive(true);
		Background.SetActive(true);
	}

	private void ShowSkins()
	{
		currentState = GameState.SETTINGS;
		HideAllScreens();
		skinScreen.SetActive(true);
		Background.SetActive(true);
	}

	private void ShowCredits()
	{
		currentState = GameState.CREDITS;
		HideAllScreens();
		creditScreen.SetActive(true);
		Background.SetActive(true);
	}
	private void SetPaused(bool paused)
	{
		Time.timeScale = paused ? 0f : 1f;
		if (paused)
		{
			InGameAudio.Pause();
		}
		else
		{
			InGameAudio.UnPause();
		}
	}
	public void FreezeForMenu()
{
    SetPaused(true);
}
	private void ShowQuitGame()
	{
		prevState = currentState;
		currentState = GameState.QUIT_GAME;
		quitGameScreen.SetActive(true);
		Background.SetActive(false);
		if (prevState == GameState.GAME)
		{
			SetPaused(true);
		}
	}

	public void HideQuitGame()
	{
		SetPaused(false);
		currentState = prevState;
		quitGameScreen.SetActive(false);
	}

	public void SeedBlankToggle()
	{
		if (string.IsNullOrEmpty(SeedInput.text))
		{
			SeedInput.gameObject.SetActive(false);
			SeedInputToggle.SetActive(true);
		}
	}

	public void PlaySpeedUp()
	{
		PlayEffect(speedUpSound);
		if (zoomRoutine != null)
		{
			StopCoroutine(zoomRoutine);
		}
		zoomRoutine = StartCoroutine(SpeedUpZoom());
	}

	private IEnumerator SpeedUpZoom()
	{
		float start = zoomOffset;
		for (float t = 0f; t < zoomOutTime; t += Time.deltaTime)
		{
			float k = t / zoomOutTime;
			SetZoom(Mathf.Lerp(start, zoomAmount, 1f - (1f - k) * (1f - k)));
			yield return null;
		}
		for (float t = 0f; t < zoomInTime; t += Time.deltaTime)
		{
			SetZoom(Mathf.SmoothStep(zoomAmount, 0f, t / zoomInTime));
			yield return null;
		}
		SetZoom(0f);
	}

	private void SetZoom(float value)
	{
		cam.fieldOfView += value - zoomOffset;
		zoomOffset = value;
	}

	private void ResetZoom()
	{
		if (zoomRoutine != null)
		{
			StopCoroutine(zoomRoutine);
			zoomRoutine = null;
		}
		SetZoom(0f);
	}

	private void PlayEffect(AudioClip clip)
	{
		if (clip == null)
		{
			return;
		}
		if (effects == null)
		{
			effects = gameObject.AddComponent<AudioSource>();
			effects.playOnAwake = false;
		}
		effects.PlayOneShot(clip, PlayerPrefs.GetFloat("PREFS-VOLUME", 1f));
	}

	public void Die()
	{
		PlayMakerFSM.BroadcastEvent("collide death");
		InGameAudio.Stop();
	}

	public void GuitGame()
	{
		Application.Quit();
	}

	public void ShowGameOverScreen()
	{
		if (runIsFromGallery)
		{
			currentState = GameState.MENU;
			return;
		}
		currentState = GameState.GAME_OVER;
		HideAllScreens();
		scoreText.text = "Score: " + ScoreDisplay.text;
		gameOverScreen.SetActive(true);
		Background.SetActive(true);
	}

	public void ResetStats()
	{
		galMan.deletePBRun();
		stats.ResetStats();
		stats.UpdateStats();
	}

	public void ResetPB()
	{
		PlayerPrefs.SetInt("data.pb", 0);
		PlayerPrefs.Save();
	}

	public void SetPB(int score)
	{
		if (!setseed && !gen.CustomGame && !illegitimateRun)
		{
			if (score > PlayerPrefs.GetInt("data.pb"))
			{
				PlayerPrefs.SetInt("data.pb", score);
				PlayerPrefs.Save();
			}
			bestScoreText.text = "Personal Best: " + PlayerPrefs.GetInt("data.pb");
		}
		if (gen.CustomGame && score > PlayerPrefs.GetInt("Custom-data.pb"))
		{
			PlayerPrefs.SetInt("Custom-data.pb", score);
			PlayerPrefs.Save();
		}
		if (setseed && !specialSeed && score > PlayerPrefs.GetInt("Seeded-data.pb"))
		{
			PlayerPrefs.SetInt("Seeded-data.pb", score);
			PlayerPrefs.Save();
		}
	}

	public void HandleMainMenu_LogoClick()
	{
		Application.OpenURL("https://www.y8.com/");
	}

	public void Handle_OpenLink(string url)
	{
		Application.OpenURL(url);
	}

	private void OnGUI()
	{
		if (Event.current.type == EventType.KeyUp && Event.current.keyCode == KeyCode.Escape)
		{
			switch (currentState)
			{
			case GameState.GAME:
				quitResetButton.SetActive(true);
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
				ShowQuitGame();
				break;
			case GameState.MENU:
				quitResetButton.SetActive(false);
				Cursor.lockState = CursorLockMode.None;
				Cursor.visible = true;
				ShowQuitGame();
				break;
			case GameState.QUIT_GAME:
				HideQuitGame();
				break;
			case GameState.SETTINGS:
			case GameState.CREDITS:
			case GameState.GAME_OVER:
			case GameState.CUSTOM:
				break;
			}
		}
	}

	public void disableQuitMenu()
	{
		currentState = GameState.DONTOPEN;
	}

	public int getSeed()
	{
		return seed;
	}

	public bool isSetSeed()
	{
		return setseed;
	}

	public void seedSet(int value, bool value2)
	{
		seed = value;
		UnityEngine.Random.InitState(value);
		setseed = value2;
		runIsFromGallery = true;
	}

	public void onGalleryRunStart()
	{
		Background.SetActive(false);
		gen.ResetGame();
		HideAllScreens();
		inGameUi.StartGameUILoop();
		Invoke("SphereStartPosLoop", 0.15f);
	}
}
