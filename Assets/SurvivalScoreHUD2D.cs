using UnityEngine;

public class SurvivalScoreHUD2D : MonoBehaviour
{
    public Vector2 screenPosition = new Vector2(20f, 48f);
    public int pointsPerSecond = 1;
    public float bonusIntervalSeconds = 5f;
    public int bonusPoints = 10;
    public int fontSize = 32;
    public Color textColor = Color.white;
    public Color shadowColor = new Color(0f, 0f, 0f, 0.75f);
    public Color bonusFlashColor = new Color(1f, 0.9f, 0.25f, 1f);
    public float bonusFlashDuration = 0.8f;

    private float startTime;
    private int awardedBonusCount;
    private int score;
    private float lastBonusFlashTime = -999f;
    private GUIStyle scoreStyle;
    private GUIStyle bonusStyle;

    public int Score => score;
    public float SurvivalTime => Time.time - startTime;

    void Awake()
    {
        startTime = Time.time;
    }

    void Update()
    {
        float survivalTime = SurvivalTime;
        int timeScore = Mathf.FloorToInt(survivalTime) * pointsPerSecond;
        int earnedBonusCount = Mathf.FloorToInt(survivalTime / Mathf.Max(0.01f, bonusIntervalSeconds));

        if (earnedBonusCount > awardedBonusCount)
        {
            awardedBonusCount = earnedBonusCount;
            lastBonusFlashTime = Time.time;
        }

        score = timeScore + awardedBonusCount * bonusPoints;
    }

    void OnGUI()
    {
        EnsureStyles();

        string scoreText = $"SCORE {score}";
        string timeText = $"TIME {Mathf.FloorToInt(SurvivalTime)}s";
        DrawShadowedLabel(new Rect(screenPosition.x, screenPosition.y, 260f, 42f), scoreText, scoreStyle, textColor);
        DrawShadowedLabel(new Rect(screenPosition.x, screenPosition.y + 34f, 220f, 28f), timeText, bonusStyle, textColor);

        if (Time.time - lastBonusFlashTime <= bonusFlashDuration)
        {
            DrawShadowedLabel(
                new Rect(screenPosition.x + 170f, screenPosition.y + 2f, 180f, 32f),
                $"+{bonusPoints}",
                bonusStyle,
                bonusFlashColor);
        }
    }

    private void EnsureStyles()
    {
        if (scoreStyle != null)
        {
            return;
        }

        scoreStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = fontSize,
            fontStyle = FontStyle.Bold
        };

        bonusStyle = new GUIStyle(GUI.skin.label)
        {
            fontSize = Mathf.Max(14, Mathf.RoundToInt(fontSize * 0.65f)),
            fontStyle = FontStyle.Bold
        };
    }

    private void DrawShadowedLabel(Rect rect, string text, GUIStyle style, Color color)
    {
        Color oldColor = GUI.color;
        Rect shadowRect = new Rect(rect.x + 2f, rect.y + 2f, rect.width, rect.height);

        GUI.color = shadowColor;
        GUI.Label(shadowRect, text, style);

        GUI.color = color;
        GUI.Label(rect, text, style);

        GUI.color = oldColor;
    }
}
