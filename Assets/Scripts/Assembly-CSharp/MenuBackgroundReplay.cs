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
    private int oldSeed;
    private bool oldSetSeed;

    private Vector3 startPosition;
    private Quaternion startRotation;
    private bool startKinematic;
    private RigidbodyConstraints startConstraints;
    private bool startMeshVisible;
    private bool startFallZone;
        private bool starting;
    private bool savedStart;

    private void Update()
    {
        if (!playing && !starting && controller.menuScreen.activeInHierarchy)
        {
            starting = true;
            StartCoroutine(Begin());
        }
    }

    private IEnumerator Begin()
    {
        yield return null;
        starting = false;

        string path = Application.persistentDataPath + "/save-2.rply";
        if (playing || player == null || player.running || !File.Exists(path)) yield break;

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

        player.onRunStart(path);
        replayAudioMan.singleton.audioPlayer.mute = true;
        playing = true;

        player.replayHUD.SetActive(false);
        if (inGameHud != null) inGameHud.SetActive(false);

        if (menuSource == null) menuSource = gameObject.AddComponent<AudioSource>();
        menuSource.playOnAwake = false;
        menuSource.loop = true;
        bool useAlt = PlayerPrefs.GetString("PREFS-ALTMENUSONG", "") == "L";
        menuSource.clip = (useAlt && altSong != null) ? altSong : mainSong;
        menuSource.Play();
    }

    private void LateUpdate()
    {
        if (!playing) return;
                controller.Background.SetActive(false); // the menu turns this on, which can hide the replay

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
            menuSource.Play();
        }

        if (player.pos >= player.route_info.numberFrames - 2) player.jumpToFrame(1);
    }

    public void StopBackground()
    {
        StopAllCoroutines();
                starting = false;
        if (!playing) return;
        playing = false;

        menuSource.Stop();
        if (gameMusic != null) gameMusic.mute = false;

        AudioClip chosenSong = (gameMusic != null) ? gameMusic.clip : null;

        player.CancelInvoke("delayedTurnOn");
        player.stop_player();
        replayAudioMan.singleton.audioPlayer.mute = false;

        if (gameMusic != null && chosenSong != null) gameMusic.clip = chosenSong;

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
                controller.Background.SetActive(true);
    }

    private void OnDisable()
    {
        StopBackground();
    }
}