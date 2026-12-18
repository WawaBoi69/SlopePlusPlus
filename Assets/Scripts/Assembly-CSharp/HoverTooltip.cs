using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HoverTooltip : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public enum timerState
	{
		fadeIn = 0,
		fadeOut = 1,
		Idol = 2
	}

	public Animator toolTip;

	private float timeBeforeFadeIn = 0.5f;

	private float timeBeforeFadeOut;

	private float transitionTime = 0.25f;

	public Image background;

	public Text text;

	public HoverTooltip syncPartner;

	private bool isShowingTip;

	private float timer;

	[HideInInspector]
	public float delta;

	private timerState State = timerState.Idol;

	private void Update()
	{
		syncStates();
		if (State == timerState.Idol)
		{
			if (delta != 0f)
			{
				float a = background.color.a;
				a += delta * Time.deltaTime;
				if (a <= 0f)
				{
					a = 0f;
					delta = 0f;
				}
				if (a >= 1f)
				{
					a = 1f;
					delta = 0f;
				}
				Color color = background.color;
				background.color = new Color(color.r, color.g, color.b, a);
				color = text.color;
				text.color = new Color(color.r, color.g, color.b, a);
			}
		}
		else
		{
			timer += Time.deltaTime;
			if (State == timerState.fadeIn && timer >= timeBeforeFadeIn)
			{
				timer = 0f;
				State = timerState.Idol;
				isShowingTip = true;
				delta = 2f;
			}
			if (State == timerState.fadeOut && timer >= timeBeforeFadeOut)
			{
				timer = 0f;
				State = timerState.Idol;
				isShowingTip = false;
				delta = -2f;
			}
		}
	}

	private void OnDisable()
	{
		State = timerState.Idol;
		background.color = new Color(0f, 0f, 0f, 0f);
		text.color = new Color(0f, 1f, 0f, 0f);
		syncStates();
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		timer = 0f;
		if (isShowingTip)
		{
			State = timerState.Idol;
		}
		else
		{
			State = timerState.fadeIn;
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		timer = 0f;
		if (!isShowingTip)
		{
			State = timerState.Idol;
		}
		else
		{
			State = timerState.fadeOut;
		}
	}

	public void syncStates()
	{
		if (!(syncPartner == null))
		{
			syncPartner.State = State;
			syncPartner.delta = delta;
			syncPartner.isShowingTip = isShowingTip;
		}
	}
}
