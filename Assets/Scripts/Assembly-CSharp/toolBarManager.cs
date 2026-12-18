using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class toolBarManager : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
{
	public Transform toolbox;

	public bool onRightSide;

	public Transform MAX;

	public Transform MIN;

	public Transform STORED_MAX;

	public Transform STORED_MIN;

	public float outTransitionTime;

	public float inTransitionTime;

	public float idolTime;

	public float minimumMouseDistance;

	private bool isUp = true;

	private bool mouseInToolbox;

	public float timer;

	private Vector3 previousMousePosition;

	public float delta;

	public RectTransform controls;

	public Text toggleControls;

	public toolBarManager other;

	public float targetVal;

	public bool negativeDifference;

	public bool forceUp;

	private void Start()
	{
		previousMousePosition = Input.mousePosition;
	}

	public void ToggleControls()
	{
		bool flag = toggleControls.text == ">";
		toggleControls.text = (flag ? "<" : ">");
		Transform mIN = MIN;
		MIN = STORED_MIN;
		STORED_MIN = mIN;
		mIN = MAX;
		MAX = STORED_MAX;
		STORED_MAX = mIN;
		float dOld = delta;
		delta = (MAX.position.x - STORED_MAX.position.x) / outTransitionTime;
		targetVal = MAX.position.x;
		if ((toolbox.position.x > targetVal && delta > 0f) || (toolbox.position.x < targetVal && delta < 0f))
		{
			delta *= -1f;
		}
		if (delta > 0f)
		{
			negativeDifference = toolbox.position.x - targetVal < 0f;
		}
		else
		{
			negativeDifference = toolbox.position.x - targetVal <= 0f;
		}
		delta = pickDelta(dOld, delta);
	}

	private void Update()
	{
		if (onRightSide)
		{
			controls.gameObject.SetActive(Freecam.singleton.moving);
		}
		if (!forceUp)
		{
			if (!mouseInToolbox && isUp)
			{
				timer += Time.deltaTime;
				if (timer >= idolTime)
				{
					timer = 0f;
					startDown();
				}
			}
			if (Input.GetMouseButtonDown(0) && !mouseInToolbox)
			{
				timer = 0f;
				startDown();
			}
			if (Vector3.Distance(Input.mousePosition, previousMousePosition) >= minimumMouseDistance)
			{
				timer = 0f;
				startUp();
			}
		}
		previousMousePosition = Input.mousePosition;
		if (delta == 0f)
		{
			return;
		}
		if (onRightSide)
		{
			toolbox.position += Vector3.right * delta * Time.deltaTime;
			if (toolbox.position.x - targetVal < 0f != negativeDifference)
			{
				delta = 0f;
				toolbox.position = new Vector3(targetVal, toolbox.position.y, toolbox.position.z);
			}
		}
		else
		{
			toolbox.position += Vector3.up * delta * Time.deltaTime;
			if (toolbox.position.y - targetVal < 0f != negativeDifference)
			{
				delta = 0f;
				toolbox.position = new Vector3(toolbox.position.x, targetVal, toolbox.position.z);
			}
		}
		if (delta < 0f == negativeDifference && delta != 0f)
		{
			if (onRightSide)
			{
				toolbox.position = new Vector3(targetVal, toolbox.position.y, toolbox.position.z);
			}
			else
			{
				toolbox.position = new Vector3(toolbox.position.x, targetVal, toolbox.position.z);
			}
			delta = 0f;
		}
	}

	private void startDown()
	{
		isUp = false;
		float dOld = delta;
		if (onRightSide)
		{
			delta = 0f - (MAX.position.x - MIN.position.x) / outTransitionTime;
			targetVal = MIN.position.x;
		}
		else
		{
			delta = 0f - (MAX.position.y - MIN.position.y) / outTransitionTime;
			targetVal = MIN.position.y;
		}
		if (onRightSide)
		{
			negativeDifference = toolbox.position.x - targetVal <= 0f;
			if (toolbox.position.x > MIN.position.x && delta > 0f)
			{
				delta *= -1f;
			}
		}
		else
		{
			negativeDifference = toolbox.position.y - targetVal < 0f;
			if (toolbox.position.y > MIN.position.y && delta > 0f)
			{
				delta *= -1f;
			}
		}
		delta = pickDelta(dOld, delta);
	}

	private void startUp()
	{
		isUp = true;
		float dOld = delta;
		if (onRightSide)
		{
			delta = (MAX.position.x - MIN.position.x) / inTransitionTime;
			targetVal = MAX.position.x;
		}
		else
		{
			delta = (MAX.position.y - MIN.position.y) / inTransitionTime;
			targetVal = MAX.position.y;
		}
		if (onRightSide)
		{
			negativeDifference = toolbox.position.x - targetVal < 0f;
			if (toolbox.position.x < MAX.position.x && delta < 0f)
			{
				delta *= -1f;
			}
		}
		else
		{
			negativeDifference = toolbox.position.y - targetVal <= 0f;
			if (toolbox.position.y < MAX.position.y && delta < 0f)
			{
				delta *= -1f;
			}
		}
		delta = pickDelta(dOld, delta);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		mouseInToolbox = true;
		other.otherToolbox(true);
		timer = 0f;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		mouseInToolbox = false;
		other.otherToolbox(false);
	}

	public void resetBox()
	{
		previousMousePosition = Input.mousePosition;
		toolbox.position = new Vector3(toolbox.position.x, MIN.position.y, toolbox.position.z);
		isUp = false;
		delta = 0f;
		timer = 0f;
		mouseInToolbox = false;
	}

	public void otherToolbox(bool ptrIn)
	{
		mouseInToolbox = ptrIn;
		if (ptrIn)
		{
			timer = 0f;
		}
	}

	private float pickDelta(float dOld, float dNew)
	{
		if (dOld < 0f == dNew < 0f)
		{
			return Mathf.Sign(dNew) * Mathf.Max(Mathf.Abs(dOld), Mathf.Abs(dNew));
		}
		return dNew;
	}

	public void turnOnForceUp(bool on)
	{
		forceUp = on;
		if (on)
		{
			startUp();
		}
	}
}
