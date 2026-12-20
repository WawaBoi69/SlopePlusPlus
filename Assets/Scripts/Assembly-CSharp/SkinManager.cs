using System.IO;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class SkinTarget
{
    public string key = "ball";
    public Material[] materials;
    public Slider hue;
    public Slider sat;
    public Slider val;

    [System.NonSerialized] public Texture[] origTex;
    [System.NonSerialized] public Color[] origColor;
    [System.NonSerialized] public Color32[][] origPixels;
    [System.NonSerialized] public Texture2D[] result;
    [System.NonSerialized] public bool dirty;
}

public class SkinManager : MonoBehaviour
{
    public SkinTarget[] targets;

    private bool loading;
    private float nextApply;

    // Remembers the true original textures so they survive scene reloads
    private class MatOrig
    {
        public Texture tex;
        public Color color;
        public Color32[] pixels;
        public Texture2D result;
    }
    private static Dictionary<Material, MatOrig> origCache = new Dictionary<Material, MatOrig>();

    private void Start()
    {
        foreach (SkinTarget t in targets)
        {
            Setup(t);
            Load(t);

            SkinTarget tt = t;
            UnityEngine.Events.UnityAction<float> changed = delegate(float x) { OnSlider(tt); };
            t.hue.onValueChanged.AddListener(changed);
            t.sat.onValueChanged.AddListener(changed);
            t.val.onValueChanged.AddListener(changed);
        }
    }

    private void Setup(SkinTarget t)
    {
        int n = t.materials.Length;
        t.origTex = new Texture[n];
        t.origColor = new Color[n];
        t.origPixels = new Color32[n][];
        t.result = new Texture2D[n];

        for (int i = 0; i < n; i++)
        {
            Material m = t.materials[i];
            MatOrig o;
            if (!origCache.TryGetValue(m, out o))
            {
                o = new MatOrig();
                o.color = m.HasProperty("_Color") ? m.color : Color.white;
                o.tex = m.mainTexture;
                if (m.mainTexture != null) o.pixels = ReadPixels(m.mainTexture);
                origCache[m] = o;
            }
            t.origColor[i] = o.color;
            t.origTex[i] = o.tex;
            t.origPixels[i] = o.pixels;
            t.result[i] = o.result;
        }
    }
    // copy = the target whose color is copied, index = the target that receives it
public void copyColor(int copy, int index)
{
    Debug.Log("COPY " + copy + " -> " + index + " (targets=" + targets.Length + ")");
    if (copy < 0 || copy >= targets.Length) return;
    if (index < 0 || index >= targets.Length) return;
    if (copy == index) return;

    SkinTarget from = targets[copy];
    SkinTarget to = targets[index];

    to.hue.value = from.hue.value;
    to.sat.value = from.sat.value;
    to.val.value = from.val.value;
}

    // Works even if the texture isn't marked Read/Write
    private Color32[] ReadPixels(Texture src)
    {
        RenderTexture rt = RenderTexture.GetTemporary(src.width, src.height, 0, RenderTextureFormat.ARGB32);
        Graphics.Blit(src, rt);
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(0, 0, src.width, src.height), 0, 0);
        tex.Apply();
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);
        Color32[] pixels = tex.GetPixels32();
        Destroy(tex);
        return pixels;
    }

    private string Prefix(SkinTarget t) { return "PREFS-SKIN-" + t.key; }

    private string ImagePath(SkinTarget t) { return Application.persistentDataPath + "/skin_" + t.key + ".png"; }

    private void OnSlider(SkinTarget t)
    {
        if (loading) return;
        PlayerPrefs.SetInt(Prefix(t) + "-IMG", 0);
        PlayerPrefs.SetFloat(Prefix(t) + "-H", t.hue.value);
        PlayerPrefs.SetFloat(Prefix(t) + "-S", t.sat.value);
        PlayerPrefs.SetFloat(Prefix(t) + "-V", t.val.value);
        t.dirty = true;
    }

    private void Update()
    {
        if (Time.unscaledTime < nextApply) return;
        foreach (SkinTarget t in targets)
        {
            if (!t.dirty) continue;
            t.dirty = false;
            nextApply = Time.unscaledTime + 0.1f;
            Apply(t);
        }
    }

    // Recolors the original texture: its brightness stays as the pattern, the color comes from the sliders
    private void Apply(SkinTarget t)
    {
        float h = t.hue.value, s = t.sat.value, v = t.val.value;

        for (int i = 0; i < t.materials.Length; i++)
        {
            Material m = t.materials[i];

            if (t.origPixels[i] == null)
            {
                if (m.HasProperty("_Color")) m.color = Color.HSVToRGB(h, s, v);
                continue;
            }

            Color32[] px = t.origPixels[i];
            Color32[] outPx = new Color32[px.Length];
            for (int p = 0; p < px.Length; p++)
            {
                Color32 c = px[p];
                float mask = Mathf.Max(c.r, Mathf.Max(c.g, c.b)) / 255f;
                Color32 o = Color.HSVToRGB(h, s, v * mask);
                o.a = c.a;
                outPx[p] = o;
            }

            if (t.result[i] == null)
            {
                Texture src = t.origTex[i];
                t.result[i] = new Texture2D(src.width, src.height, TextureFormat.RGBA32, false);
                t.result[i].filterMode = src.filterMode;
                t.result[i].wrapMode = src.wrapMode;
                origCache[m].result = t.result[i];
            }
            t.result[i].SetPixels32(outPx);
            t.result[i].Apply();
            m.mainTexture = t.result[i];
            m.color = t.origColor[i];
        }
    }

    private void Load(SkinTarget t)
    {
        if (PlayerPrefs.GetInt(Prefix(t) + "-IMG", 0) == 1 && File.Exists(ImagePath(t)))
        {
            ApplyImage(t, File.ReadAllBytes(ImagePath(t)));
        }

        loading = true;
        float defHue = (System.Array.IndexOf(targets, t) == 2) ? 0f : 1f / 3f; // danger starts at hue 0
        t.hue.value = PlayerPrefs.GetFloat(Prefix(t) + "-H", defHue);
        t.sat.value = PlayerPrefs.GetFloat(Prefix(t) + "-S", 1f);
        t.val.value = PlayerPrefs.GetFloat(Prefix(t) + "-V", 1f);
        loading = false;

        if (PlayerPrefs.GetInt(Prefix(t) + "-IMG", 0) != 1) Apply(t);
    }

    // Hook the upload button's On Click to this, with the target number (0, 1, ...)
    public void UploadImage(int index)
    {
        SkinTarget t = targets[index];
        string path = directorySelector.get_image_file();
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;

        byte[] bytes = File.ReadAllBytes(path);
        if (ApplyImage(t, bytes))
        {
            File.WriteAllBytes(ImagePath(t), bytes);
            PlayerPrefs.SetInt(Prefix(t) + "-IMG", 1);
        }
    }

    private bool ApplyImage(SkinTarget t, byte[] bytes)
    {
        Texture2D img = new Texture2D(2, 2);
        if (!img.LoadImage(bytes))
        {
            Destroy(img);
            return false;
        }
        img.wrapMode = TextureWrapMode.Repeat;

        foreach (Material m in t.materials)
        {
            m.mainTexture = img;
            if (m.HasProperty("_Color")) m.color = Color.white;
        }
        return true;
    }

    // Hook the reset button to this
    public void ResetSkin(int index)
    {
        SkinTarget t = targets[index];
        PlayerPrefs.SetInt(Prefix(t) + "-IMG", 0);
        if (File.Exists(ImagePath(t))) File.Delete(ImagePath(t));

        loading = true;
        t.hue.value = (index == 2) ? 0f : 1f / 3f;
        t.sat.value = 1f;
        t.val.value = 1f;
        loading = false;

        PlayerPrefs.SetFloat(Prefix(t) + "-H", t.hue.value);
        PlayerPrefs.SetFloat(Prefix(t) + "-S", t.sat.value);
        PlayerPrefs.SetFloat(Prefix(t) + "-V", t.val.value);
        PlayerPrefs.Save();

        Restore(t);
    }

    private void Restore(SkinTarget t)
    {
        for (int i = 0; i < t.materials.Length; i++)
        {
            t.materials[i].mainTexture = t.origTex[i];
            if (t.materials[i].HasProperty("_Color")) t.materials[i].color = t.origColor[i];
        }
    }

    private void OnDestroy()
    {
        PlayerPrefs.Save();
    }

    // Stops the editor saving your changes into the material files
    private void OnApplicationQuit()
    {
        foreach (SkinTarget t in targets)
        {
            PlayerPrefs.SetFloat(Prefix(t) + "-H", t.hue.value);
            PlayerPrefs.SetFloat(Prefix(t) + "-S", t.sat.value);
            PlayerPrefs.SetFloat(Prefix(t) + "-V", t.val.value);
        }
        PlayerPrefs.Save();
        foreach (SkinTarget t in targets) Restore(t);
    }
}