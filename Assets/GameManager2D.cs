using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager2D : MonoBehaviour
{
    public SurvivalScoreHUD2D scoreHUD;
    public KeyCode restartKey = KeyCode.R;
    public string highScoreKey = "RunnerHighScore";
    public bool pauseOnGameOver = true;
    public int gameOverTitleFontSize = 56;
    public int scoreFontSize = 30;
    public int hintFontSize = 24;
    public Color panelColor = new Color(0f, 0f, 0f, 0.72f);
    public Color titleColor = new Color(1f, 0.25f, 0.25f, 1f);
    public Color textColor = Color.white;
    public Color bestColor = new Color(1f, 0.9f, 0.25f, 1f);

    private bool isGameOver = false;
    private int finalScore = 0;
    private int highScore = 0;
    private GUIStyle titleStyle;
    private GUIStyle scoreStyle;
    private GUIStyle hintStyle;

    public bool IsGameOver => isGameOver;
    public int FinalScore => finalScore;
    public int HighScore => highScore;

    void Awake()
    {
        Time.timeScale = 1f;
        highScore = PlayerPrefs.GetInt(highScoreKey, 0);

        if (scoreHUD == null)
        {
            scoreHUD = FindObjectOfType<SurvivalScoreHUD2D>();
        }
    }

    void Update()
    {
        if (isGameOver && Input.GetKeyDown(restartKey))
        {
            RestartScene();
        }
    }

    public void GameOver()
    {
        if (isGameOver)
        {
            return;
        }

        isGameOver = true;
        finalScore = scoreHUD != null ? scoreHUD.Score : 0;

        if (finalScore > highScore)
        {
            highScore = finalScore;
            PlayerPrefs.SetInt(highScoreKey, highScore);
            PlayerPrefs.Save();
        }

        if (pauseOnGameOver)
        {
            Time.timeScale = 0f;
        }
    }

    public void RestartScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    void OnGUI()
    {
        if (!isGameOver)
        {
            return;
        }

        EnsureStyles();

        float panelWidth = Mathf.Min(520f, Screen.width - 40f);
        float panelHeight = 260f;
        Rect panelRect = new Rect(
            (Screen.width - panelWidth) * 0.5f,
            (Screen.height - panelHeight) * 0.5f,
            panelWidth,
            panelHeight);

        Color oldColor = GUI.color;
        GUI.color = panelColor;
        GUI.DrawTexture(panelRect, Texture2D.whiteTexture);
        GUI.color = oldColor;

        Rect titleRect = new Rect(panelRect.x, panelRect.y + 24f, panelRect.width, 70f);
        Rect scoreRect = new Rect(panelRect.x, panelRect.y + 104f, panelRect.width, 42f);
        Rect bestRect = new Rect(panelRect.x, panelRect.y + 146f, panelRect.width, 42f);
        Rect hintRect = new Rect(panelRect.x, panelRect.y + 202f, panelRect.width, 34f);

        DrawCenteredLabel(titleRect, "GAME OVER", titleStyle, titleColor);
        DrawCenteredLabel(scoreRect, $"SCORE {finalScore}", scoreStyle, textColor);
        DrawCenteredLabel(bestRect, $"BEST {highScore}", scoreStyle, bestColor);
        DrawCenteredLabel(hintRect, $"PRESS {restartKey} TO RESTART", hintStyle, textColor);
    }

    private void EnsureStyles()
    {
        if (titleStyle != null)
        {
            return;
        }

        titleStyle = CreateCenteredStyle(gameOverTitleFontSize, FontStyle.Bold);
        scoreStyle = CreateCenteredStyle(scoreFontSize, FontStyle.Bold);
        hintStyle = CreateCenteredStyle(hintFontSize, FontStyle.Bold);
    }

    private GUIStyle CreateCenteredStyle(int fontSize, FontStyle fontStyle)
    {
        return new GUIStyle(GUI.skin.label)
        {
            alignment = TextAnchor.MiddleCenter,
            fontSize = fontSize,
            fontStyle = fontStyle
        };
    }

    private void DrawCenteredLabel(Rect rect, string text, GUIStyle style, Color color)
    {
        Color oldColor = GUI.color;
        Rect shadowRect = new Rect(rect.x + 2f, rect.y + 2f, rect.width, rect.height);

        GUI.color = Color.black;
        GUI.Label(shadowRect, text, style);

        GUI.color = color;
        GUI.Label(rect, text, style);

        GUI.color = oldColor;
    }
}
