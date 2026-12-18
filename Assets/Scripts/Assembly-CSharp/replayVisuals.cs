using UnityEngine;
using UnityEngine.UI;

public class replayVisuals : MonoBehaviour
{
	public Slider progressBar;

	public static replayVisuals singleton;

	public Text speedText;

	public GameObject speedIncreaseButton;

	public GameObject speedDecreaseButton;

	public Image playPauseImage;

	public GameObject rightSkipButton;

	public GameObject leftSkipButton;

	public string skipTooltipTextLeft;

	public string skipTooltipTextRight;

	public GameObject rightAdvanceButton;

	public GameObject leftAdvanceButton;

	public string advanceTooltipTextLeft;

	public string advanceTooltipTextRight;

	public Text forwardTooltip;

	public Text backwardTooltip;

	public Sprite playSprite;

	public Sprite pauseSprite;

	public GameObject freeCamButton;

	public GameObject standardCamButton;

	public toolBarManager toolbox;

	[HideInInspector]
	public bool paused;

	private float[] speeds = new float[9] { 0.25f, 0.5f, 1f, 1.5f, 2f, 2.5f, 3f, 3.5f, 4f };

	private int speedIndex = 2;

	private bool scrubbing;

	private void Start()
	{
		singleton = this;
	}

	private void Update()
	{
	}

	public int getSpeedIndex()
	{
		return speedIndex;
	}

	public void resetPlayerSettings()
	{
		scrubbing = false;
		progressBar.value = 0f;
		speedText.text = speeds[2].ToString("F2") + "x";
		speedIndex = 2;
		speedIncreaseButton.SetActive(true);
		speedDecreaseButton.SetActive(true);
		paused = false;
		playPauseImage.sprite = pauseSprite;
		leftAdvanceButton.SetActive(false);
		rightAdvanceButton.SetActive(false);
		leftSkipButton.SetActive(true);
		rightSkipButton.SetActive(true);
		standardCamButton.SetActive(false);
		freeCamButton.SetActive(true);
		Freecam.singleton.endFreeCam();
		toolbox.resetBox();
	}

	public void onSliderDown()
	{
		pausePlayer();
		Invoke("onSliderValueChanged", 0.05f);
		scrubbing = true;
	}

	public void onSliderUp()
	{
		scrubbing = false;
		if (!paused)
		{
			resumePlayer();
		}
	}

	public void onPlayButtonClicked()
	{
		if (paused)
		{
			paused = false;
			playPauseImage.sprite = pauseSprite;
			leftAdvanceButton.SetActive(false);
			rightAdvanceButton.SetActive(false);
			leftSkipButton.SetActive(true);
			rightSkipButton.SetActive(true);
			backwardTooltip.text = skipTooltipTextLeft;
			forwardTooltip.text = skipTooltipTextRight;
			resumePlayer();
		}
		else
		{
			paused = true;
			playPauseImage.sprite = playSprite;
			leftAdvanceButton.SetActive(true);
			rightAdvanceButton.SetActive(true);
			leftSkipButton.SetActive(false);
			rightSkipButton.SetActive(false);
			backwardTooltip.text = advanceTooltipTextLeft;
			forwardTooltip.text = advanceTooltipTextRight;
			pausePlayer();
		}
	}

	public void onSliderValueChanged()
	{
		if (scrubbing)
		{
			playback.singleton.jumpToFrame(Mathf.FloorToInt(((float)playback.singleton.read.frameTimeStamp.Length - 1f) * progressBar.value));
		}
	}

	public void onSpeedButtonClicked(bool increase)
	{
		if (increase)
		{
			speedIndex++;
			if (speedIndex >= speeds.Length)
			{
				speedIndex = speeds.Length - 1;
			}
		}
		else
		{
			speedIndex--;
			if (speedIndex < 0)
			{
				speedIndex = 0;
			}
		}
		speedText.text = speeds[speedIndex].ToString("F2") + "x";
		speedIncreaseButton.SetActive(speedIndex < speeds.Length - 1);
		speedDecreaseButton.SetActive(speedIndex > 0);
		playback.singleton.setPlaybackSpeed(speeds[speedIndex], paused);
	}

	public void skipButtonClicked(float timeDelta)
	{
		playback.singleton.skipTime(timeDelta);
	}

	public void advanceButtonClicked(int delta)
	{
		playback.singleton.frameAdvance(delta);
	}

	public void onFreeCamClicked()
	{
		Freecam.singleton.startFreeCam();
		freeCamButton.SetActive(false);
		standardCamButton.SetActive(true);
	}

	public void onStandardCamClicked()
	{
		Freecam.singleton.endFreeCam();
		freeCamButton.SetActive(true);
		standardCamButton.SetActive(false);
	}

	public void updateProgress(float v)
	{
		progressBar.value = v;
	}

	private void resumePlayer()
	{
		playback.singleton.resume_player();
	}

	private void pausePlayer()
	{
		playback.singleton.pause_player();
	}
}
