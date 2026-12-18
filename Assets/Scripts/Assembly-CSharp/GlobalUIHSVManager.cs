using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GlobalUIHSVManager : MonoBehaviour
{
    [Header("Sliders")]
    public Slider hueSlider;
    public Slider satSlider;
    public Slider valSlider;

    [Header("Neutral Starting Values (No Effect)")]
    [Range(0f, 1f)] public float neutralHue = 0.333f;
    [Range(0f, 1f)] public float neutralSat = 1f;
    [Range(0f, 1f)] public float neutralVal = 1f;

    [Header("Optional Exclusions")]
    [Tooltip("Any UI elements inside these objects (like the sliders themselves) won't change color")]
    public Transform[] excludeContainers;

    private Material sharedTempMaterial;

    private struct TextColorData
    {
        public Text textComponent;
        public float baseH, baseS, baseV, alpha;
    }

    private List<TextColorData> textElements = new List<TextColorData>();

    private float currentHueShift = 0f;
    private float currentSatShift = 0f;
    private float currentValShift = 0f;

    void Start()
    {
        // 1. Create one temporary material from the shader and apply it to all Images
        Shader hsvShader = Shader.Find("UI/HSVShift");
        if (hsvShader != null)
        {
            sharedTempMaterial = new Material(hsvShader);
            Image[] allImages = GetComponentsInChildren<Image>(true);

            foreach (Image img in allImages)
            {
                if (IsExcluded(img.transform)) continue;
                img.material = sharedTempMaterial;
            }
        }
        else
        {
            Debug.LogError("Could not find shader 'UI/HSVShift'. Make sure you saved the shader file!");
        }

        // 2. Cache all legacy Unity UI Text elements
        Text[] allTexts = GetComponentsInChildren<Text>(true);

        foreach (Text txt in allTexts)
        {
            if (IsExcluded(txt.transform)) continue;

            float h, s, v;
            Color.RGBToHSV(txt.color, out h, out s, out v);
            textElements.Add(new TextColorData
            {
                textComponent = txt,
                baseH = h,
                baseS = s,
                baseV = v,
                alpha = txt.color.a
            });
        }

        // 3. Hook up sliders
        SetupSlider(hueSlider, neutralHue, UpdateHue);
        SetupSlider(satSlider, neutralSat, UpdateSat);
        SetupSlider(valSlider, neutralVal, UpdateVal);
    }

    private bool IsExcluded(Transform target)
    {
        if (excludeContainers == null) return false;

        foreach (Transform container in excludeContainers)
        {
            if (container != null && target.IsChildOf(container))
                return true;
        }
        return false;
    }

    private void SetupSlider(Slider slider, float startValue, UnityEngine.Events.UnityAction<float> callback)
    {
        if (slider == null) return;

        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = startValue;
        slider.onValueChanged.AddListener(callback);
    }

    public void UpdateHue(float val)
    {
        currentHueShift = Mathf.Repeat(val - neutralHue, 1f);
        if (sharedTempMaterial != null)
            sharedTempMaterial.SetFloat("_HueShift", currentHueShift);

        UpdateAllTextColors();
    }

    public void UpdateSat(float val)
    {
        currentSatShift = val - neutralSat;
        if (sharedTempMaterial != null)
            sharedTempMaterial.SetFloat("_SatShift", currentSatShift);

        UpdateAllTextColors();
    }

    public void UpdateVal(float val)
    {
        currentValShift = val - neutralVal;
        if (sharedTempMaterial != null)
            sharedTempMaterial.SetFloat("_ValShift", currentValShift);

        UpdateAllTextColors();
    }

    private void UpdateAllTextColors()
    {
        for (int i = 0; i < textElements.Count; i++)
        {
            TextColorData data = textElements[i];
            if (data.textComponent == null) continue;

            float newH = Mathf.Repeat(data.baseH + currentHueShift, 1f);
            float newS = Mathf.Clamp01(data.baseS + currentSatShift);
            float newV = Mathf.Clamp01(data.baseV + currentValShift);

            Color newColor = Color.HSVToRGB(newH, newS, newV);
            newColor.a = data.alpha;
            data.textComponent.color = newColor;
        }
    }

    void OnDestroy()
    {
        if (sharedTempMaterial != null)
            Destroy(sharedTempMaterial);
    }
}
