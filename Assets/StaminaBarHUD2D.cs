using UnityEngine;

public class StaminaBarHUD2D : MonoBehaviour
{
    public PlayerRun2D player;
    public Vector2 screenPosition = new Vector2(20f, 20f);
    public float segmentWidth = 80f;
    public float segmentHeight = 14f;
    public float segmentGap = 6f;
    public Color backgroundColor = new Color(0f, 0f, 0f, 0.55f);
    public Color staminaColor = new Color(0.2f, 0.9f, 0.65f, 1f);
    public Color borderColor = Color.white;

    void Awake()
    {
        if (player == null)
        {
            player = GetComponent<PlayerRun2D>();
        }
    }

    void OnGUI()
    {
        if (player == null)
        {
            return;
        }

        Color oldColor = GUI.color;
        int segmentCount = Mathf.Max(1, Mathf.CeilToInt(player.maxStamina));

        for (int i = 0; i < segmentCount; i++)
        {
            Rect borderRect = new Rect(
                screenPosition.x + i * (segmentWidth + segmentGap),
                screenPosition.y,
                segmentWidth,
                segmentHeight);

            Rect backgroundRect = new Rect(
                borderRect.x + 1f,
                borderRect.y + 1f,
                borderRect.width - 2f,
                borderRect.height - 2f);

            float segmentFill = Mathf.Clamp01(player.Stamina - i);
            Rect fillRect = new Rect(
                backgroundRect.x,
                backgroundRect.y,
                backgroundRect.width * segmentFill,
                backgroundRect.height);

            GUI.color = borderColor;
            GUI.DrawTexture(borderRect, Texture2D.whiteTexture);
            GUI.color = backgroundColor;
            GUI.DrawTexture(backgroundRect, Texture2D.whiteTexture);
            GUI.color = staminaColor;
            GUI.DrawTexture(fillRect, Texture2D.whiteTexture);
        }

        GUI.color = oldColor;
    }
}
