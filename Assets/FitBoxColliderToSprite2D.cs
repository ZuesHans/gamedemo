using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(SpriteRenderer))]
[RequireComponent(typeof(BoxCollider2D))]
public class FitBoxColliderToSprite2D : MonoBehaviour
{
    public Vector2 padding = Vector2.zero;

    private SpriteRenderer spriteRenderer;
    private BoxCollider2D boxCollider;

    void Awake()
    {
        Fit();
    }

    void OnValidate()
    {
        Fit();
    }

    void Reset()
    {
        Fit();
    }

    public void Fit()
    {
        if (spriteRenderer == null)
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        if (boxCollider == null)
        {
            boxCollider = GetComponent<BoxCollider2D>();
        }

        if (spriteRenderer == null || boxCollider == null || spriteRenderer.sprite == null)
        {
            return;
        }

        Bounds spriteBounds = spriteRenderer.sprite.bounds;
        boxCollider.size = new Vector2(
            Mathf.Max(0.01f, spriteBounds.size.x + padding.x),
            Mathf.Max(0.01f, spriteBounds.size.y + padding.y));
        boxCollider.offset = spriteBounds.center;
    }
}
