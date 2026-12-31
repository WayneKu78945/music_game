using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// 計分，並在執行時建立分數與判定文字
public class ScoreManager : MonoBehaviour
{
    public enum Judgment { Perfect, Good, Bad, Miss }

    public int perfectScore = 1000;
    public int goodScore = 500;
    public float popupDuration = 0.5f;

    public int Score { get; private set; }
    public int Combo { get; private set; }
    public int MaxCombo { get; private set; }

    private readonly int[] counts = new int[4];
    private readonly Dictionary<Transform, Text> popups = new Dictionary<Transform, Text>();
    private readonly Dictionary<Text, float> popupTimes = new Dictionary<Text, float>();

    private Transform canvas;
    private Font font;
    private Text hud;

    void Awake()
    {
        font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        GameObject canvasObject = new GameObject("ScoreCanvas", typeof(Canvas), typeof(CanvasScaler));
        canvasObject.transform.SetParent(transform);
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;

        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 1f;

        canvas = canvasObject.transform;

        hud = CreateText("Hud", 40, TextAnchor.UpperLeft, new Vector2(520, 460));
        RectTransform rect = hud.rectTransform;
        rect.anchorMin = rect.anchorMax = rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = new Vector2(30, -30);

        RefreshHud();
    }

    // zone：被判定的格子，判定文字會出現在它上方
    public void Register(Judgment judgment, Transform zone)
    {
        counts[(int)judgment]++;

        if (judgment == Judgment.Perfect || judgment == Judgment.Good)
        {
            Score += judgment == Judgment.Perfect ? perfectScore : goodScore;
            Combo++;
            MaxCombo = Mathf.Max(MaxCombo, Combo);
        }
        else
        {
            Combo = 0;
        }

        RefreshHud();
        ShowPopup(judgment, zone);
    }

    void Update()
    {
        foreach (var pair in popupTimes)
        {
            Text text = pair.Key;
            float remain = pair.Value + popupDuration - Time.unscaledTime;

            Color color = text.color;
            color.a = Mathf.Clamp01(remain / popupDuration * 2f);
            text.color = color;
        }
    }

    void RefreshHud()
    {
        hud.text =
            "<size=64>" + Score + "</size>\n" +
            "Combo " + Combo + "  (Max " + MaxCombo + ")\n\n" +
            "Perfect  " + counts[(int)Judgment.Perfect] + "\n" +
            "Good  " + counts[(int)Judgment.Good] + "\n" +
            "Bad  " + counts[(int)Judgment.Bad] + "\n" +
            "Miss  " + counts[(int)Judgment.Miss];
    }

    void ShowPopup(Judgment judgment, Transform zone)
    {
        if (!popups.TryGetValue(zone, out Text text))
        {
            text = CreateText("Popup " + zone.name, 44, TextAnchor.MiddleCenter, new Vector2(260, 70));
            popups.Add(zone, text);
        }

        text.text = judgment.ToString();
        text.color = judgment switch
        {
            Judgment.Perfect => new Color(1f, 0.85f, 0.2f),
            Judgment.Good => new Color(0.3f, 1f, 0.5f),
            Judgment.Bad => new Color(1f, 0.55f, 0.2f),
            _ => new Color(1f, 0.3f, 0.3f)
        };
        text.rectTransform.position = Camera.main.WorldToScreenPoint(zone.position);
        popupTimes[text] = Time.unscaledTime;
    }

    Text CreateText(string objectName, int fontSize, TextAnchor anchor, Vector2 size)
    {
        GameObject textObject = new GameObject(objectName, typeof(Text), typeof(Outline));
        textObject.transform.SetParent(canvas, false);

        Text text = textObject.GetComponent<Text>();
        text.font = font;
        text.fontSize = fontSize;
        text.fontStyle = FontStyle.Bold;
        text.alignment = anchor;
        text.color = Color.white;
        text.raycastTarget = false;
        text.rectTransform.sizeDelta = size;

        textObject.GetComponent<Outline>().effectDistance = new Vector2(2, -2);

        return text;
    }
}
