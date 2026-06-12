using UnityEngine;

public class MoveLeft2D : MonoBehaviour
{
    public static float GlobalSpeed = 5f;

    public bool useGlobalSpeed = true;
    public float speed = 5f;
    public float destroyDistance = 30f;

    private Rigidbody2D rb;
    private float startX;
    private float CurrentSpeed => useGlobalSpeed ? GlobalSpeed : speed;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        startX = transform.position.x;
    }

    void Update()
    {
        if (rb == null)
        {
            transform.position += Vector3.left * CurrentSpeed * Time.deltaTime;
        }

        if (transform.position.x <= startX - destroyDistance)
        {
            Destroy(gameObject);
        }
    }

    void FixedUpdate()
    {
        if (rb != null)
        {
            rb.velocity = new Vector2(-CurrentSpeed, rb.velocity.y);
        }
    }
}
