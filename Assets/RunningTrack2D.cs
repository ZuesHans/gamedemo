using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class RunningTrack2D : MonoBehaviour
{
    public Sprite trackSprite;
    public float scrollSpeed = 5f;
    public float tileWidth = 4f;

    private SpriteRenderer spriteRenderer;
    private Vector3 startPosition;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        startPosition = transform.position;

        if (trackSprite != null)
        {
            spriteRenderer.sprite = trackSprite;
        }
    }

    void Update()
    {
        if (tileWidth <= 0f)
        {
            return;
        }

        float offset = Mathf.Repeat(Time.time * scrollSpeed, tileWidth);
        transform.position = startPosition + Vector3.left * offset;
    }
}
