using TMPro;
using UnityEngine;
using UnityEngine.UI;

// In-game HUD (lives, fuel, ammo, score, best score and level) with the same look as the menus.
// Put it on any object of the level (for example GameManager). It builds its own Canvas and finds the
// ship's scripts by itself, so there is nothing else to set up.
public class GameHud : MonoBehaviour
{
    [Header("Size")]
    [Tooltip("Lower it to make the HUD bigger (1600 x 900 = 20% bigger).")]
    [SerializeField] private Vector2 referenceResolution = new Vector2(1920f, 1080f);

    [Header("Style")]
    [Tooltip("Optional. A TextMeshPro font asset (for example Orbitron-Bold SDF).")]
    [SerializeField] private TMP_FontAsset font;
    [SerializeField] private Color panelColor = new Color32(11, 18, 32, 215);
    [SerializeField] private Color accentColor = new Color32(45, 226, 230, 255);      // cyan
    [SerializeField] private Color highlightColor = new Color32(255, 138, 61, 255);   // orange
    [SerializeField] private Color lifeColor = new Color32(255, 84, 96, 255);
    [SerializeField] private Color ammoColor = new Color32(255, 212, 64, 255);
    [SerializeField] private Color emptyColor = new Color32(30, 42, 58, 255);

    static readonly Vector2 TopLeft = new Vector2(0f, 1f);
    static readonly Vector2 TopRight = new Vector2(1f, 1f);
    static readonly Vector2 TopCenter = new Vector2(0.5f, 1f);
    static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);

    const float StatusWidth = 520f;
    const float StatusHeight = 216f;

    PlayerHealth health;
    PlayerShooting shooting;
    PlayerFuel fuel;

    Image[] lifePips = new Image[0];

    GameObject fuelRow;
    RectTransform fuelFill;
    Image fuelFillImage;
    TMP_Text fuelValue;

    GameObject ammoRow;
    RectTransform ammoFill;
    Image ammoFillImage;
    TMP_Text ammoValue;

    TMP_Text scoreValue;
    TMP_Text bestValue;
    TMP_Text warningText;

    void Start()
    {
        health = FindAnyObjectByType<PlayerHealth>();
        shooting = FindAnyObjectByType<PlayerShooting>();
        fuel = FindAnyObjectByType<PlayerFuel>();

        BuildHud();
    }

    void Update()
    {
        UpdateLives();
        UpdateFuel();
        UpdateAmmo();
        UpdateScore();
    }

    // ---------- Updates ----------

    void UpdateLives()
    {
        if (health == null) return;

        int current = health.CurrentLives;
        for (int i = 0; i < lifePips.Length; i++)
        {
            lifePips[i].color = i < current ? lifeColor : emptyColor;
        }
    }

    void UpdateFuel()
    {
        if (fuelRow == null) return;

        bool hasFuelSystem = fuel != null;
        fuelRow.SetActive(hasFuelSystem);
        if (!hasFuelSystem) return;

        float fraction = Mathf.Clamp01(fuel.Fraction);
        SetBar(fuelFill, fuelFillImage, fraction);
        fuelValue.text = Mathf.RoundToInt(fraction * 100f) + "%";

        // Below 25% the bar blinks between orange and red.
        bool low = fraction <= 0.25f;
        float blink = Mathf.PingPong(Time.unscaledTime * 3f, 1f);
        fuelFillImage.color = low ? Color.Lerp(highlightColor, lifeColor, blink) : accentColor;

        bool empty = !fuel.HasFuel;
        warningText.gameObject.SetActive(empty);
        if (empty)
        {
            warningText.alpha = Mathf.Lerp(0.35f, 1f, blink);
        }
    }

    void UpdateAmmo()
    {
        if (ammoRow == null) return;

        bool show = shooting != null && !shooting.InfiniteAmmo;
        ammoRow.SetActive(show);
        if (!show) return;

        int current = shooting.CurrentAmmo;
        int max = Mathf.Max(1, shooting.MaxAmmo);

        SetBar(ammoFill, ammoFillImage, (float)current / max);
        ammoFillImage.color = current <= 0 ? lifeColor : ammoColor;
        ammoValue.text = current + " / " + max;
    }

    void UpdateScore()
    {
        ScoreManager score = ScoreManager.Instance;
        if (score == null) return;

        scoreValue.text = score.TotalScore.ToString("N0");
        bestValue.text = "BEST  " + score.BestScore.ToString("N0");
    }

    static void SetBar(RectTransform fill, Image image, float fraction)
    {
        image.enabled = fraction > 0.001f;
        fill.anchorMin = Vector2.zero;
        fill.anchorMax = new Vector2(fraction, 1f);
        fill.offsetMin = new Vector2(2f, 2f);
        fill.offsetMax = new Vector2(-2f, -2f);
    }

    // ---------- Building ----------

    void BuildHud()
    {
        GameObject canvasObject = new GameObject("HudCanvas", typeof(Canvas), typeof(CanvasScaler));
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = -5;   // below the pause menu

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = referenceResolution;
        scaler.matchWidthOrHeight = 0.5f;

        Transform root = canvasObject.transform;

        BuildStatusPanel(root);
        BuildScorePanel(root);
        BuildLevelPanel(root);

        warningText = CreateText("FuelWarning", root, "ZERO FUEL", 44f, highlightColor,
            TextAlignmentOptions.Center, TopCenter, TopCenter, new Vector2(0f, -120f), new Vector2(900f, 60f));
        warningText.gameObject.SetActive(false);
    }

    // Top left: lives, fuel and ammo.
    void BuildStatusPanel(Transform root)
    {
        RectTransform panel = CreatePanel("StatusPanel", root, TopLeft, new Vector2(30f, -30f), new Vector2(StatusWidth, StatusHeight));

        // Lives: one diamond per life.
        CreateText("LivesLabel", panel, "LIVES", 26f, accentColor, TextAlignmentOptions.Left,
            TopLeft, TopLeft, new Vector2(24f, -16f), new Vector2(150f, 34f));

        int maxLives = health != null ? health.MaxLives : 0;
        lifePips = new Image[maxLives];
        for (int i = 0; i < maxLives; i++)
        {
            Image pip = CreateImage("Life" + i, panel, emptyColor, TopLeft, Middle,
                new Vector2(190f + i * 46f, -33f), new Vector2(26f, 26f));
            pip.rectTransform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            lifePips[i] = pip;
        }

        // Fuel row.
        fuelRow = CreateRect("FuelRow", panel, TopLeft, TopLeft, TopLeft, Vector2.zero, new Vector2(StatusWidth, StatusHeight)).gameObject;
        CreateText("FuelLabel", fuelRow.transform, "FUEL", 24f, accentColor, TextAlignmentOptions.Left,
            TopLeft, TopLeft, new Vector2(24f, -70f), new Vector2(300f, 30f));
        fuelValue = CreateText("FuelValue", fuelRow.transform, "100%", 24f, Color.white, TextAlignmentOptions.Right,
            TopLeft, TopRight, new Vector2(496f, -70f), new Vector2(140f, 30f));
        CreateBar("FuelBar", fuelRow.transform, new Vector2(24f, -102f), new Vector2(472f, 22f), accentColor,
            out fuelFill, out fuelFillImage);

        // Ammo row.
        ammoRow = CreateRect("AmmoRow", panel, TopLeft, TopLeft, TopLeft, Vector2.zero, new Vector2(StatusWidth, StatusHeight)).gameObject;
        CreateText("AmmoLabel", ammoRow.transform, "AMMO", 24f, ammoColor, TextAlignmentOptions.Left,
            TopLeft, TopLeft, new Vector2(24f, -140f), new Vector2(300f, 30f));
        ammoValue = CreateText("AmmoValue", ammoRow.transform, "0 / 0", 24f, Color.white, TextAlignmentOptions.Right,
            TopLeft, TopRight, new Vector2(496f, -140f), new Vector2(200f, 30f));
        CreateBar("AmmoBar", ammoRow.transform, new Vector2(24f, -172f), new Vector2(472f, 22f), ammoColor,
            out ammoFill, out ammoFillImage);
    }

    // Top right: score and best score.
    void BuildScorePanel(Transform root)
    {
        RectTransform panel = CreatePanel("ScorePanel", root, TopRight, new Vector2(-30f, -30f), new Vector2(420f, 140f));

        CreateText("ScoreLabel", panel, "SCORE", 24f, accentColor, TextAlignmentOptions.Right,
            TopRight, TopRight, new Vector2(-24f, -16f), new Vector2(300f, 30f));
        scoreValue = CreateText("ScoreValue", panel, "0", 64f, Color.white, TextAlignmentOptions.Right,
            TopRight, TopRight, new Vector2(-24f, -42f), new Vector2(380f, 76f));
        bestValue = CreateText("BestValue", panel, "BEST  0", 26f, highlightColor, TextAlignmentOptions.Right,
            TopRight, TopRight, new Vector2(-24f, -106f), new Vector2(380f, 30f));
    }

    // Top center: current level.
    void BuildLevelPanel(Transform root)
    {
        int level = LevelManager.CurrentLevelNumber();
        if (level <= 0) return;

        RectTransform panel = CreatePanel("LevelPanel", root, TopCenter, new Vector2(0f, -30f), new Vector2(260f, 64f));
        CreateText("LevelText", panel, "LEVEL " + level, 34f, accentColor, TextAlignmentOptions.Center,
            Middle, Middle, new Vector2(0f, -4f), new Vector2(240f, 50f));
    }

    // ---------- Helpers ----------

    RectTransform CreatePanel(string name, Transform parent, Vector2 anchor, Vector2 position, Vector2 size)
    {
        Image image = CreateImage(name, parent, panelColor, anchor, anchor, position, size);

        Outline outline = image.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(accentColor.r, accentColor.g, accentColor.b, 0.8f);
        outline.effectDistance = new Vector2(2f, -2f);

        // Thin orange line under the top edge.
        RectTransform bar = CreateRect(name + "Accent", image.transform, new Vector2(0f, 1f), new Vector2(1f, 1f),
            new Vector2(0.5f, 1f), new Vector2(0f, -8f), new Vector2(-40f, 4f));
        Image barImage = bar.gameObject.AddComponent<Image>();
        barImage.color = highlightColor;
        barImage.raycastTarget = false;

        return image.rectTransform;
    }

    void CreateBar(string name, Transform parent, Vector2 position, Vector2 size, Color fillColor,
        out RectTransform fill, out Image fillImage)
    {
        Image back = CreateImage(name + "Back", parent, emptyColor, TopLeft, TopLeft, position, size);

        Outline outline = back.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color(accentColor.r, accentColor.g, accentColor.b, 0.5f);
        outline.effectDistance = new Vector2(1.5f, -1.5f);

        fill = CreateRect(name + "Fill", back.transform, Vector2.zero, Vector2.one, new Vector2(0f, 0.5f), Vector2.zero, Vector2.zero);
        fillImage = fill.gameObject.AddComponent<Image>();
        fillImage.color = fillColor;
        fillImage.raycastTarget = false;
    }

    static RectTransform CreateRect(string name, Transform parent, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 pivot, Vector2 position, Vector2 size)
    {
        GameObject go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);

        RectTransform rect = (RectTransform)go.transform;
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.pivot = pivot;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    static Image CreateImage(string name, Transform parent, Color color, Vector2 anchor, Vector2 pivot,
        Vector2 position, Vector2 size)
    {
        RectTransform rect = CreateRect(name, parent, anchor, anchor, pivot, position, size);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    TMP_Text CreateText(string name, Transform parent, string text, float fontSize, Color color,
        TextAlignmentOptions alignment, Vector2 anchor, Vector2 pivot, Vector2 position, Vector2 boxSize)
    {
        RectTransform rect = CreateRect(name, parent, anchor, anchor, pivot, position, boxSize);
        TextMeshProUGUI label = rect.gameObject.AddComponent<TextMeshProUGUI>();

        if (font != null)
        {
            label.font = font;
        }

        label.text = text;
        label.fontSize = fontSize;
        label.color = color;
        label.alignment = alignment;
        label.fontStyle = FontStyles.Bold;
        label.characterSpacing = 4f;
        label.overflowMode = TextOverflowModes.Overflow;
        label.raycastTarget = false;
        return label;
    }
}