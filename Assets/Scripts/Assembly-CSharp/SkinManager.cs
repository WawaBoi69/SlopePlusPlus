using System.IO;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

[System.Serializable]
public class UISkinTarget
{
    public string key = "ui";
    public Graphic[] graphics;        // Image, RawImage and Text objects to recolor
    public GUIText[] guiTexts;        // old-style text, like the score
    public Image[] replaceableImages; // images an upload can replace (keep these out of "graphics")
    public Transform[] scanRoots;     // e.g. your Canvas
    public Transform[] excludeRoots;  // anything that should keep its own colors
    public Slider hue;
    public Slider sat;
    public Slider val;

    [System.NonSerialized] public Color[] origColors;
    [System.NonSerialized] public Color[] origGuiColors;
    [System.NonSerialized] public Sprite[] origSprites;
        [System.NonSerialized] public List<Image> maskedImages;
    [System.NonSerialized] public List<Sprite> maskedOriginals;
    [System.NonSerialized] public bool masked;
}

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
    public UISkinTarget[] uiTargets;
        [Range(0.3f, 0.9f)]
    public float uiBrightness = 0.6f; // how bright every hue should look
    
        private float Luma(Color c)
    {
        return 0.2126f * c.r + 0.7152f * c.g + 0.0722f * c.b;
    }

    private Color Balanced(float h, float s, float v)
    {
        Color c = Color.HSVToRGB(h, s, 1f);
        float target = Mathf.Lerp(1f, uiBrightness, s); // white stays white when saturation is 0

        float l = Luma(c);
        if (l > 0.0001f)
        {
            float k = target / l;
            c = new Color(Mathf.Min(c.r * k, 1f), Mathf.Min(c.g * k, 1f), Mathf.Min(c.b * k, 1f), 1f);
        }

        // dark hues like blue can't get bright enough, so lighten them slightly
        l = Luma(c);
        if (l < target) c = Color.Lerp(c, Color.white, (target - l) / (1f - l));

        return new Color(c.r * v, c.g * v, c.b * v, 1f);
    }
    private bool loading;
    private float nextApply;

        private string UIPrefix(UISkinTarget u) { return "PREFS-UISKIN-" + u.key; }

    private string UIImagePath(UISkinTarget u, int i) { return Application.persistentDataPath + "/ui_" + u.key + "_" + i + ".png"; }

        private void SetupUI(UISkinTarget u)
    {
        if (u.scanRoots != null && u.scanRoots.Length > 0) ScanUI(u);

        u.origColors = new Color[u.graphics.Length];
        for (int i = 0; i < u.graphics.Length; i++) u.origColors[i] = u.graphics[i].color;

        u.origGuiColors = new Color[u.guiTexts.Length];
        for (int i = 0; i < u.guiTexts.Length; i++) u.origGuiColors[i] = u.guiTexts[i].color;

        u.origSprites = new Sprite[u.replaceableImages.Length];
        for (int i = 0; i < u.replaceableImages.Length; i++) u.origSprites[i] = u.replaceableImages[i].sprite;
    }

    private void ScanUI(UISkinTarget u)
    {
        List<Graphic> gs = new List<Graphic>(u.graphics);
        List<GUIText> ts = new List<GUIText>(u.guiTexts);

        foreach (Transform root in u.scanRoots)
        {
            if (root == null) continue;

            foreach (Graphic g in root.GetComponentsInChildren<Graphic>(true))
            {
                Image img = g as Image;
                if (SkipUI(u, g.transform) || gs.Contains(g)) continue;
                if (img != null && System.Array.IndexOf(u.replaceableImages, img) >= 0) continue;
                gs.Add(g);
            }

            foreach (GUIText t in root.GetComponentsInChildren<GUIText>(true))
            {
                if (SkipUI(u, t.transform) || ts.Contains(t)) continue;
                ts.Add(t);
            }
        }

        u.graphics = gs.ToArray();
        u.guiTexts = ts.ToArray();
        Debug.Log("SkinManager '" + u.key + "' found " + u.graphics.Length + " graphics and " + u.guiTexts.Length + " GUITexts");
    }

    private bool SkipUI(UISkinTarget u, Transform t)
    {
        // never recolor the skin sliders themselves
        if (t.IsChildOf(u.hue.transform) || t.IsChildOf(u.sat.transform) || t.IsChildOf(u.val.transform)) return true;

        if (u.excludeRoots != null)
        {
            foreach (Transform ex in u.excludeRoots)
            {
                if (ex != null && t.IsChildOf(ex)) return true;
            }
        }
        return false;
    }

    private void OnUISlider(UISkinTarget u)
    {
        if (loading) return;
        ApplyUIColor(u);
        PlayerPrefs.SetFloat(UIPrefix(u) + "-H", u.hue.value);
        PlayerPrefs.SetFloat(UIPrefix(u) + "-S", u.sat.value);
        PlayerPrefs.SetFloat(UIPrefix(u) + "-V", u.val.value);
    }

    // Keeps each object's own transparency
    private void ApplyUIColor(UISkinTarget u)
    {
                EnsureMasked(u);
                Color c = Balanced(u.hue.value, u.sat.value, u.val.value);
        foreach (Graphic g in u.graphics) g.color = new Color(c.r, c.g, c.b, g.color.a);
        foreach (GUIText t in u.guiTexts) t.color = new Color(c.r, c.g, c.b, t.color.a);
    }

    private void LoadUI(UISkinTarget u)
    {
        for (int i = 0; i < u.replaceableImages.Length; i++)
        {
            if (File.Exists(UIImagePath(u, i))) SetUIImage(u, i, File.ReadAllBytes(UIImagePath(u, i)));
        }

        loading = true;
        u.hue.value = PlayerPrefs.GetFloat(UIPrefix(u) + "-H", 1f / 3f);
        u.sat.value = PlayerPrefs.GetFloat(UIPrefix(u) + "-S", 1f);
        u.val.value = PlayerPrefs.GetFloat(UIPrefix(u) + "-V", 1f);
        loading = false;

        // only recolor if you've changed it before, otherwise keep the original look
        if (PlayerPrefs.HasKey(UIPrefix(u) + "-H")) ApplyUIColor(u);
    }
        private Dictionary<Sprite, Sprite> maskCache = new Dictionary<Sprite, Sprite>();

    // Grayscale copy of a sprite, keeping its brightness and transparency
    private Sprite MaskSprite(Sprite src)
    {
        Sprite cached;
        if (maskCache.TryGetValue(src, out cached)) return cached;

        Rect r = src.textureRect;
        int w = Mathf.RoundToInt(r.width);
        int h = Mathf.RoundToInt(r.height);

        RenderTexture rt = RenderTexture.GetTemporary(src.texture.width, src.texture.height, 0, RenderTextureFormat.ARGB32);
        Graphics.Blit(src.texture, rt);
        RenderTexture prev = RenderTexture.active;
        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        tex.ReadPixels(new Rect(r.x, r.y, w, h), 0, 0);
        RenderTexture.active = prev;
        RenderTexture.ReleaseTemporary(rt);

        Color32[] px = tex.GetPixels32();
        for (int i = 0; i < px.Length; i++)
        {
            byte m = (byte)Mathf.Max(px[i].r, Mathf.Max(px[i].g, px[i].b));
            px[i] = new Color32(m, m, m, px[i].a);
        }
        tex.SetPixels32(px);
        tex.filterMode = src.texture.filterMode;
        tex.Apply();

        Sprite result = Sprite.Create(tex, new Rect(0f, 0f, w, h), new Vector2(src.pivot.x / w, src.pivot.y / h), src.pixelsPerUnit, 0, SpriteMeshType.FullRect, src.border);
        maskCache[src] = result;
        return result;
    }

    private void EnsureMasked(UISkinTarget u)
    {
        if (u.masked) return;
        u.masked = true;
        u.maskedImages = new List<Image>();
        u.maskedOriginals = new List<Sprite>();

        foreach (Graphic g in u.graphics)
        {
            Image img = g as Image;
            if (img != null && img.sprite != null)
            {
                u.maskedImages.Add(img);
                u.maskedOriginals.Add(img.sprite);
                img.sprite = MaskSprite(img.sprite);
            }
        }
    }

    private void RestoreMasks(UISkinTarget u)
    {
        if (!u.masked) return;
        for (int i = 0; i < u.maskedImages.Count; i++) u.maskedImages[i].sprite = u.maskedOriginals[i];
        u.masked = false;
    }

    private bool SetUIImage(UISkinTarget u, int i, byte[] bytes)
    {
        Texture2D tex = new Texture2D(2, 2);
        if (!tex.LoadImage(bytes))
        {
            Destroy(tex);
            return false;
        }
        Image img = u.replaceableImages[i];
        img.sprite = Sprite.Create(tex, new Rect(0f, 0f, tex.width, tex.height), new Vector2(0.5f, 0.5f));
        img.color = Color.white;
        return true;
    }

    // Upload button: pass the target number, then which image (see step 5)
    public void UploadUIImage(int target, int imageIndex)
    {
        UISkinTarget u = uiTargets[target];
        string path = directorySelector.get_image_file();
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;

        byte[] bytes = File.ReadAllBytes(path);
        if (SetUIImage(u, imageIndex, bytes)) File.WriteAllBytes(UIImagePath(u, imageIndex), bytes);
    }

    public void ResetUI(int target)
    {
        UISkinTarget u = uiTargets[target];
        RestoreMasks(u);

        for (int i = 0; i < u.graphics.Length; i++) u.graphics[i].color = u.origColors[i];
        for (int i = 0; i < u.guiTexts.Length; i++) u.guiTexts[i].color = u.origGuiColors[i];
        for (int i = 0; i < u.replaceableImages.Length; i++)
        {
            u.replaceableImages[i].sprite = u.origSprites[i];
            if (File.Exists(UIImagePath(u, i))) File.Delete(UIImagePath(u, i));
        }

        PlayerPrefs.DeleteKey(UIPrefix(u) + "-H");
        PlayerPrefs.DeleteKey(UIPrefix(u) + "-S");
        PlayerPrefs.DeleteKey(UIPrefix(u) + "-V");

        loading = true;
        u.hue.value = 1f / 3f;
        u.sat.value = 1f;
        u.val.value = 1f;
        loading = false;
    }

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

        foreach (UISkinTarget u in uiTargets)
        {
            SetupUI(u);
            LoadUI(u);

            UISkinTarget uu = u;
            UnityEngine.Events.UnityAction<float> uiChanged = delegate(float x) { OnUISlider(uu); };
            u.hue.onValueChanged.AddListener(uiChanged);
            u.sat.onValueChanged.AddListener(uiChanged);
            u.val.onValueChanged.AddListener(uiChanged);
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
            t.origColor[i] = m.HasProperty("_Color") ? m.color : Color.white;
            t.origTex[i] = m.mainTexture;
            if (m.mainTexture != null) t.origPixels[i] = ReadPixels(m.mainTexture);
        }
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
            PlayerPrefs.SetFloat(Prefix(t) + "-H", t.hue.value);
            PlayerPrefs.SetFloat(Prefix(t) + "-S", t.sat.value);
            PlayerPrefs.SetFloat(Prefix(t) + "-V", t.val.value);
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
        t.hue.value = PlayerPrefs.GetFloat(Prefix(t) + "-H", 1f / 3f);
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
        if (index != 2) { t.hue.value = 1f / 3f; } else {t.hue.value = 0;}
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

    // Stops the editor saving your changes into the material files
    private void OnApplicationQuit()
    {
        PlayerPrefs.Save();
        foreach (SkinTarget t in targets) Restore(t);
    }
}