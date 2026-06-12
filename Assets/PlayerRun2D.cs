using UnityEngine;
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerRun2D : MonoBehaviour
{
    public bool autoRun = false;
    public float runSpeed = 5f;
    public float jumpForce = 8f;
    public int maxJumpCount = 2;
    public float maxStamina = 1f;
    public float staminaPerJump = 0.3f;
    public float staminaRecoveryPerSecond = 0.45f;
    public float crouchStaminaRecoveryMultiplier = 2f;
    public float fallGravityMultiplier = 3f;
    public float lowJumpGravityMultiplier = 2.5f;
    public KeyCode crouchKey = KeyCode.S;
    public float crouchHeightMultiplier = 0.5f;
    public float fastFallGravityMultiplier = 4f;
    public bool canJumpWhileCrouching = false;
    public Transform visualRoot;
    public bool useRootAsVisualFallback = true;
    public bool snapToGroundOnStart = false;
    public KeyCode jumpKey = KeyCode.Space;
    public string obstacleName = "Obstacle";
    public GameManager2D gameManager;

    private Rigidbody2D rb;
    private BoxCollider2D boxCollider;
    private CapsuleCollider2D capsuleCollider;
    private int jumpsUsed = 0;
    private float stamina;
    private bool isGrounded = false;
    private bool isCrouching = false;
    private bool isDead = false;
    private bool warnedMissingCrouchCollider = false;
    private Vector2 standingColliderSize;
    private Vector2 standingColliderOffset;
    private Vector2 standingCapsuleSize;
    private Vector2 standingCapsuleOffset;
    private Vector3 standingVisualScale;
    private Vector3 standingVisualLocalPosition;

    public float Stamina => stamina;
    public float StaminaNormalized => maxStamina <= 0f ? 0f : stamina / maxStamina;
    public bool IsGrounded => isGrounded;
    public bool IsCrouching => isCrouching;

    public void SetVisualRoot(Transform newVisualRoot)
    {
        visualRoot = newVisualRoot;
        if (visualRoot != null)
        {
            standingVisualScale = visualRoot.localScale;
            standingVisualLocalPosition = visualRoot.localPosition;
        }
    }

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (gameManager == null)
        {
            gameManager = GetOrCreateGameManager();
        }

        boxCollider = GetComponent<BoxCollider2D>();
        capsuleCollider = GetComponent<CapsuleCollider2D>();
        if (boxCollider != null)
        {
            standingColliderSize = boxCollider.size;
            standingColliderOffset = boxCollider.offset;
        }
        else if (capsuleCollider != null)
        {
            standingCapsuleSize = capsuleCollider.size;
            standingCapsuleOffset = capsuleCollider.offset;
        }

        CacheVisualRoot();

        stamina = maxStamina;
    }

    void Start()
    {
        if (snapToGroundOnStart)
        {
            SnapToGroundIfAvailable();
        }
    }

    void Update()
    {
        if (isDead)
        {
            return;
        }

        RecoverStamina();
        UpdateCrouchState();

        if (Input.GetKeyDown(jumpKey) && CanJump())
        {
            Jump();
        }
    }

    void FixedUpdate()
    {
        if (isDead)
        {
            return;
        }

        if (autoRun)
        {
            rb.velocity = new Vector2(runSpeed, rb.velocity.y);
        }

        ApplyBetterJumpGravity();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        HandleCollision(collision);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        HandleCollision(collision);
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (HasGroundContact(collision))
        {
            jumpsUsed = Mathf.Max(jumpsUsed, 1);
            isGrounded = false;
            SetCrouching(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (IsObstacle(other.gameObject))
        {
            Die();
        }
    }

    private void HandleCollision(Collision2D collision)
    {
        if (HasGroundContact(collision))
        {
            jumpsUsed = 0;
            isGrounded = true;
        }

        if (IsObstacle(collision.gameObject))
        {
            Die();
        }
    }

    private bool HasGroundContact(Collision2D collision)
    {
        for (int i = 0; i < collision.contactCount; i++)
        {
            if (collision.GetContact(i).normal.y > 0.5f)
            {
                return true;
            }
        }

        return false;
    }

    private bool IsObstacle(GameObject other)
    {
        return other.name == obstacleName
            || other.name.StartsWith(obstacleName + "(", System.StringComparison.Ordinal)
            || other.name.StartsWith(obstacleName + " ", System.StringComparison.Ordinal);
    }

    private void Die()
    {
        if (isDead)
        {
            return;
        }

        isDead = true;
        SetCrouching(false);

        if (gameManager == null)
        {
            gameManager = GetOrCreateGameManager();
        }

        if (gameManager != null)
        {
            gameManager.GameOver();
        }
        else
        {
            Debug.LogWarning("PlayerRun2D could not find a GameManager2D for Game Over.", this);
        }
    }

    private GameManager2D GetOrCreateGameManager()
    {
        GameManager2D manager = FindObjectOfType<GameManager2D>();
        if (manager != null)
        {
            return manager;
        }

        GameObject managerObject = new GameObject("GameManager");
        return managerObject.AddComponent<GameManager2D>();
    }

    private void SnapToGroundIfAvailable()
    {
        GameObject ground = GameObject.Find("Ground");
        if (ground == null)
        {
            return;
        }

        Collider2D groundCollider = ground.GetComponent<Collider2D>();
        Collider2D playerCollider = GetComponent<Collider2D>();
        if (groundCollider == null || playerCollider == null)
        {
            return;
        }

        float playerBottomOffset = playerCollider.bounds.min.y - transform.position.y;
        Vector3 position = transform.position;
        position.y = groundCollider.bounds.max.y - playerBottomOffset;
        transform.position = position;
        rb.velocity = new Vector2(rb.velocity.x, 0f);
    }

    private bool CanJump()
    {
        return (canJumpWhileCrouching || !isCrouching)
            && jumpsUsed < maxJumpCount
            && stamina >= staminaPerJump;
    }

    private void Jump()
    {
        rb.velocity = new Vector2(rb.velocity.x, jumpForce);
        jumpsUsed++;
        stamina = Mathf.Max(0f, stamina - staminaPerJump);
    }

    private void RecoverStamina()
    {
        float recoveryMultiplier = isGrounded && isCrouching ? crouchStaminaRecoveryMultiplier : 1f;
        stamina = Mathf.Min(maxStamina, stamina + staminaRecoveryPerSecond * recoveryMultiplier * Time.deltaTime);
    }

    private void UpdateCrouchState()
    {
        bool wantsCrouch = Input.GetKey(crouchKey);
        SetCrouching(wantsCrouch && isGrounded);
    }

    private void SetCrouching(bool shouldCrouch)
    {
        if (isCrouching == shouldCrouch)
        {
            return;
        }

        isCrouching = shouldCrouch;

        if (isCrouching)
        {
            ApplyCrouchCollider();
            ApplyCrouchVisual();
        }
        else
        {
            RestoreStandingCollider();
            RestoreStandingVisual();
        }
    }

    private void CacheVisualRoot()
    {
        if (visualRoot == null)
        {
            SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (spriteRenderer != null && (spriteRenderer.transform != transform || useRootAsVisualFallback))
            {
                visualRoot = spriteRenderer.transform;
            }
        }

        if (visualRoot != null)
        {
            standingVisualScale = visualRoot.localScale;
            standingVisualLocalPosition = visualRoot.localPosition;
        }
    }

    private void ApplyCrouchCollider()
    {
        if (visualRoot == transform)
        {
            return;
        }

        float clampedMultiplier = Mathf.Clamp01(crouchHeightMultiplier);

        if (boxCollider != null)
        {
            float crouchHeight = standingColliderSize.y * clampedMultiplier;
            float heightDelta = standingColliderSize.y - crouchHeight;
            boxCollider.size = new Vector2(standingColliderSize.x, crouchHeight);
            boxCollider.offset = standingColliderOffset + Vector2.down * (heightDelta * 0.5f);
            return;
        }

        if (capsuleCollider != null)
        {
            float crouchHeight = standingCapsuleSize.y * clampedMultiplier;
            float heightDelta = standingCapsuleSize.y - crouchHeight;
            capsuleCollider.size = new Vector2(standingCapsuleSize.x, crouchHeight);
            capsuleCollider.offset = standingCapsuleOffset + Vector2.down * (heightDelta * 0.5f);
            return;
        }

        WarnMissingCrouchColliderOnce();
    }

    private void RestoreStandingCollider()
    {
        if (boxCollider != null)
        {
            boxCollider.size = standingColliderSize;
            boxCollider.offset = standingColliderOffset;
            return;
        }

        if (capsuleCollider != null)
        {
            capsuleCollider.size = standingCapsuleSize;
            capsuleCollider.offset = standingCapsuleOffset;
        }
    }

    private void ApplyCrouchVisual()
    {
        if (visualRoot == null)
        {
            return;
        }

        float clampedMultiplier = Mathf.Clamp01(crouchHeightMultiplier);
        float heightDelta = 1f - clampedMultiplier;
        visualRoot.localScale = new Vector3(
            standingVisualScale.x,
            standingVisualScale.y * clampedMultiplier,
            standingVisualScale.z);

        if (visualRoot != transform)
        {
            visualRoot.localPosition = standingVisualLocalPosition + Vector3.down * (heightDelta * 0.5f);
        }
    }

    private void RestoreStandingVisual()
    {
        if (visualRoot == null)
        {
            return;
        }

        visualRoot.localScale = standingVisualScale;
        visualRoot.localPosition = standingVisualLocalPosition;
    }

    private void WarnMissingCrouchColliderOnce()
    {
        if (warnedMissingCrouchCollider)
        {
            return;
        }

        warnedMissingCrouchCollider = true;
        Debug.LogWarning("PlayerRun2D needs a BoxCollider2D or CapsuleCollider2D for crouch collider resizing.", this);
    }

    private void ApplyBetterJumpGravity()
    {
        if (!isGrounded && Input.GetKey(crouchKey))
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (fastFallGravityMultiplier - 1f) * Time.fixedDeltaTime;
        }
        else if (rb.velocity.y < 0)
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (fallGravityMultiplier - 1f) * Time.fixedDeltaTime;
        }
        else if (rb.velocity.y > 0 && !Input.GetKey(jumpKey))
        {
            rb.velocity += Vector2.up * Physics2D.gravity.y * (lowJumpGravityMultiplier - 1f) * Time.fixedDeltaTime;
        }
    }
}
