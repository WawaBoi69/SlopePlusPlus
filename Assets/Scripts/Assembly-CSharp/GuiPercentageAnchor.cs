using UnityEngine;
using UnityEngine.EventSystems;

[ExecuteInEditMode]
public class GuiPercentageAnchor : UIBehaviour
{
	[Range(0f, 1f)]
	public float xPercentage;

	[Range(0f, 1f)]
	public float yPercentage;

	private UnityEngine.Canvas canvas;

	private new void Start()
	{
		canvas = GetComponentInParent<UnityEngine.Canvas>();
		if (canvas == null)
		{
			Debug.LogError("Failed to find canvas.");
		}
		OnRectTransformDimensionsChange();
	}

	private new void Awake()
	{
		canvas = GetComponentInParent<UnityEngine.Canvas>();
		if (canvas == null)
		{
			Debug.LogError("Failed to find canvas.");
		}
		OnRectTransformDimensionsChange();
	}

	private void Update()
	{
		if (canvas != null)
		{
			RectTransform rectTransform = canvas.transform as RectTransform;
			float num = rectTransform.rect.width * rectTransform.localScale.x;
			float num2 = rectTransform.rect.height * rectTransform.localScale.y;
			base.transform.position = new Vector3(xPercentage * num, yPercentage * num2);
		}
	}

	private void OnValidate()
	{
		OnRectTransformDimensionsChange();
	}
}
