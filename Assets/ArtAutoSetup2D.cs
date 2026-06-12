using UnityEngine;

public class ArtAutoSetup2D : MonoBehaviour
{
    private const float PlayerVisualFill = 0.9f;

    // Kept as a manual helper only. Do not run automatically, because the scene
    // now owns its player skin and track setup.
    private static void ApplyArt()
    {
        ApplyPlayerSprite();
        ApplyTrackSprite();
    }

    private static void ApplyPlayerSprite()
    {
        PlayerRun2D player = FindObjectOfType<PlayerRun2D>();
        if (player == null)
        {
            return;
        }

        Sprite playerSprite = Resources.Load<Sprite>("pixel_runner_player");
        if (playerSprite == null)
        {
            return;
        }

        Transform visualRoot = player.transform.Find("PlayerVisual");
        if (visualRoot == null)
        {
            GameObject visualObject = new GameObject("PlayerVisual");
            visualRoot = visualObject.transform;
            visualRoot.SetParent(player.transform, false);
        }

        SpriteRenderer renderer = visualRoot.GetComponent<SpriteRenderer>();
        if (renderer == null)
        {
            renderer = visualRoot.gameObject.AddComponent<SpriteRenderer>();
        }

        GetPlayerColliderBox(player, out Vector2 colliderSize, out Vector2 colliderOffset);
        Bounds spriteBounds = playerSprite.bounds;
        float scaleX = colliderSize.x * PlayerVisualFill / Mathf.Max(0.01f, spriteBounds.size.x);
        float scaleY = colliderSize.y * PlayerVisualFill / Mathf.Max(0.01f, spriteBounds.size.y);
        float scale = Mathf.Min(scaleX, scaleY);
        float colliderBottomY = colliderOffset.y - colliderSize.y * 0.5f;

        renderer.sprite = playerSprite;
        renderer.sortingOrder = 5;
        visualRoot.localScale = Vector3.one * scale;
        visualRoot.localPosition = new Vector3(
            colliderOffset.x - spriteBounds.center.x * scale,
            colliderBottomY - spriteBounds.min.y * scale,
            0f);
        player.SetVisualRoot(visualRoot);

        SpriteRenderer rootRenderer = player.GetComponent<SpriteRenderer>();
        if (rootRenderer != null && rootRenderer != renderer)
        {
            rootRenderer.enabled = false;
        }
    }

    private static void GetPlayerColliderBox(PlayerRun2D player, out Vector2 size, out Vector2 offset)
    {
        BoxCollider2D boxCollider = player.GetComponent<BoxCollider2D>();
        if (boxCollider != null)
        {
            size = boxCollider.size;
            offset = boxCollider.offset;
            return;
        }

        CapsuleCollider2D capsuleCollider = player.GetComponent<CapsuleCollider2D>();
        if (capsuleCollider != null)
        {
            size = capsuleCollider.size;
            offset = capsuleCollider.offset;
            return;
        }

        size = new Vector2(0.6f, 1f);
        offset = Vector2.zero;
    }

    private static void ApplyTrackSprite()
    {
        Sprite trackSprite = Resources.Load<Sprite>("pixel_running_track");
        if (trackSprite == null)
        {
            return;
        }

        GameObject ground = GameObject.Find("Ground");
        if (ground == null)
        {
            return;
        }

        SpriteRenderer renderer = ground.GetComponent<SpriteRenderer>();
        if (renderer == null)
        {
            renderer = ground.AddComponent<SpriteRenderer>();
        }

        renderer.sprite = trackSprite;
        renderer.drawMode = SpriteDrawMode.Tiled;
        BoxCollider2D groundCollider = ground.GetComponent<BoxCollider2D>();
        renderer.size = groundCollider != null ? groundCollider.size : new Vector2(8f, 1f);
        renderer.sortingOrder = -5;
    }
}
