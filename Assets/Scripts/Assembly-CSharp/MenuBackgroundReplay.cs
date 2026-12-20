using System.Collections;
using System.IO;
using HutongGames.PlayMaker;
using UnityEngine;

public class MenuBackgroundReplay : MonoBehaviour
{
    public playback player;
    public GuiController controller;
    public GameObject inGameHud;

    public AudioSource gameMusic;  // AudioController
    public AudioClip mainSong;
    public AudioClip altSong;

    private AudioSource menuSource;
    private bool playing;
    private bool starting;
    private bool skipped;
    private int oldSeed;
    private bool oldSetSeed;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private bool startKinematic;
    private RigidbodyConstraints startConstraints;
    private bool startMeshVisible;
    private bool startFallZone;
    private bool savedStart;

    private void Awake()
    {
        menuSource = gameObject.AddComponent<AudioSource>();
        menuSource.playOnAwake = false;
        menuSource.loop = true;
    }

    private void Update()
    {
        if (Time.frameCount % 120 == 0)
    Debug.Log("BG update: playing=" + playing + " starting=" + starting + " skipped=" + skipped + " menuActive=" + controller.menuScreen.activeInHierarchy + " inGame=" + controller.InGame);
        if (!controller.menuScreen.activeInHierarchy) skipped = false;

        if (!playing && !starting && !skipped && !controller.InGame && controller.menuScreen.activeInHierarchy)
        {
            starting = true;
            StartCoroutine(Begin());
        }
        else if (!playing && !starting && !skipped && controller.InGame && controller.menuScreen.activeInHierarchy)
        {
            // a live run is behind the menu: let Begin decide (replay or freeze)
            starting = true;
            StartCoroutine(Begin());
        }
    }

    private bool IsValidReplay(string path)
    {
        try
        {
            FileInfo fi = new FileInfo(path);
            return fi.Exists && fi.Length > 512;
        }
        catch { return false; }
    }

    // Copies the bundled replay (Assets/Resources/menu-fallback.bytes) to disk
private string GetFallbackPath()
{
    TextAsset ta = Resources.Load<TextAsset>("menu-fallback");
    if (ta == null)
    {
        Debug.LogWarning("BG fallback: Resources/menu-fallback not found");
        return null;
    }
    string fb = Application.persistentDataPath + "/menu-fallback.rply";
    try { File.WriteAllBytes(fb, ta.bytes); return fb; }
    catch (System.Exception e)
    {
        Debug.LogWarning("BG fallback: could not write " + fb + ": " + e.Message);
        return null;
    }
}

    // Tries to start a replay; if the file is bad, undoes it and returns false
    private bool TryStart(string replayPath)
    {
        try
        {
            player.onRunStart(replayPath);
            if (player.route_info == null || player.route_info.numberFrames < 10)
                throw new System.Exception("Replay has no frames");
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("Menu replay failed (" + replayPath + "): " + e.Message);
            player.CancelInvoke("delayedTurnOn");
            try { player.stop_player(); } catch { }
            RestoreBall();
            return false;
        }
    }

    private IEnumerator Begin()
    {
        yield return null;
        starting = false;

Debug.Log("BG Begin: playing=" + playing + " player=" + (player != null) + " running=" + (player != null && player.running));
if (playing || player == null || player.running) yield break;

        // Only save the ball's state the first time, so it isn't saved mid-death
        if (!savedStart)
        {
            Rigidbody ball = player.player;
            startPosition = ball.transform.position;
            startRotation = ball.transform.rotation;
            startKinematic = ball.isKinematic;
            startConstraints = ball.constraints;
            startMeshVisible = ball.GetComponent<MeshRenderer>().enabled;
            startFallZone = player.fallOutZone.gameObject.activeSelf;
            savedStart = true;
        }
        oldSeed = controller.seed;
        oldSetSeed = controller.isSetSeed();

        string replayPath = Application.persistentDataPath + "/save-2.rply";
        Debug.Log("BG save-2 valid=" + IsValidReplay(replayPath) + " path=" + replayPath);
        bool ok = IsValidReplay(replayPath) && TryStart(replayPath);
        Debug.Log("BG started=" + ok);
        if (!ok)
        {
            string fb = GetFallbackPath();
            ok = fb != null && TryStart(fb);
        }
        if (!ok)
        {
            skipped = true;
            if (controller.InGame) controller.FreezeForMenu();
            yield break;
        }

        playing = true;

        replayAudioMan.singleton.audioPlayer.mute = true;
        player.replayHUD.SetActive(false);
        if (inGameHud != null) inGameHud.SetActive(false);

        if (gameMusic != null) gameMusic.mute = true;
        bool useAlt = PlayerPrefs.GetString("PREFS-ALTMENUSONG", "") == "L";
        menuSource.clip = (useAlt && altSong != null) ? altSong : mainSong;
        if (gameMusic != null) menuSource.volume = gameMusic.volume;
        if (menuSource.clip != null) menuSource.Play();
    }

    private void LateUpdate()
    {
        if (!playing) return;

        player.scoreDisplay.gameObject.SetActive(false);
        player.tutorial.gameObject.SetActive(false);
        player.speedUpDisplay.gameObject.SetActive(false);

        if (gameMusic != null)
        {
            gameMusic.mute = true;
            menuSource.volume = gameMusic.volume; // follows your volume slider
        }

        // Switch songs right away if the checkbox changes
        bool useAlt = PlayerPrefs.GetString("PREFS-ALTMENUSONG", "") == "L";
        AudioClip wanted = (useAlt && altSong != null) ? altSong : mainSong;
        if (menuSource.clip != wanted)
        {
            menuSource.clip = wanted;
            if (wanted != null) menuSource.Play();
        }

        if (player.route_info == null || player.route_info.numberFrames < 10) return;
        if (player.pos >= player.route_info.numberFrames - 2) player.jumpToFrame(1);
    }

    private void RestoreBall()
    {
        if (!savedStart) return;
        Rigidbody ball = player.player;
        ball.isKinematic = startKinematic;
        ball.constraints = startConstraints;
        ball.transform.position = startPosition;
        ball.transform.rotation = startRotation;
        ball.position = startPosition;
        ball.rotation = startRotation;
        if (!ball.isKinematic)
        {
            ball.velocity = Vector3.zero;
            ball.angularVelocity = Vector3.zero;
        }
        ball.GetComponent<MeshRenderer>().enabled = startMeshVisible;
        player.trail.Clear();

        player.fallOutZone.gameObject.SetActive(startFallZone);
        missedPoints.singleton.setDetection(true);
        missedPoints.singleton.trueScore = 0;
        FsmVariables.GlobalVariables.GetFsmInt("Score").Value = 0;
        controller.seedSet(oldSeed, oldSetSeed);
        controller.runIsFromGallery = false;
    }

    public void StopBackground()
    {
        StopAllCoroutines();
        starting = false;
        if (!playing) return;
        playing = false;

        menuSource.Stop();

        // stop_player() restores the previous clip, so keep the song the player chose
        AudioClip chosenSong = (gameMusic != null) ? gameMusic.clip : null;

        player.CancelInvoke("delayedTurnOn");
        player.stop_player();
        replayAudioMan.singleton.audioPlayer.mute = false;

        if (gameMusic != null)
        {
            gameMusic.mute = false;
            if (chosenSong != null) gameMusic.clip = chosenSong;
        }

        RestoreBall();
    }

    private void OnDisable()
    {
        StopBackground();
    }
}