using UnityEngine;
using UnityEngine.EventSystems;

public class SimpleButtonStateScript : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
	private bool isAnimating = true;

	private float currentScale;

	private void Start()
	{
		currentScale = base.transform.localScale.x;
	}

	private void Update()
	{
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (isAnimating)
		{
			base.transform.localScale = new Vector2(currentScale * 0.95f, currentScale * 0.95f);
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (isAnimating)
		{
			base.transform.localScale = new Vector2(currentScale, currentScale);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (isAnimating)
		{
			base.transform.localScale = new Vector2(currentScale * 1.05f, currentScale * 1.05f);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (isAnimating)
		{
			base.transform.localScale = new Vector2(currentScale, currentScale);
		}
	}
}
