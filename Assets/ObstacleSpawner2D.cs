using UnityEngine;

public class ObstacleSpawner2D : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;
    public GameObject[] crouchObstaclePrefabs;
    public bool enableCrouchObstacles = true;
    [Range(0f, 1f)] public float crouchObstacleChance = 0.3f;
    public float minSecondsBeforeCrouchObstacles = 5f;
    public float crouchObstacleBottomY = -1.8f;
    public Vector2 crouchObstacleScale = new Vector2(1.8f, 0.35f);
    public int maxSameObstacleTypeInRow = 2;
    public float startSpeed = 5f;
    public float speedIncreasePerSecond = 0.06f;
    public float maxSpeed = 12f;
    public float minGap = 7f;
    public float maxGap = 12f;
    public float spawnX = 10f;
    public float groundY = -2.5f;
    public bool alignGroundObstacleBottomToGroundY = false;
    public float obstacleDestroyDistance = 35f;
    public bool spawnOnStart = false;
    public float firstSpawnDelay = 1.2f;

    private float startTime;
    private float nextSpawnTime;
    private GameObject fallbackTemplate;
    private SpawnType lastSpawnType = SpawnType.Ground;
    private int sameSpawnTypeCount = 0;

    private enum SpawnType
    {
        Ground,
        Crouch
    }

    void Start()
    {
        startTime = Time.time;
        MoveLeft2D.GlobalSpeed = startSpeed;

        if (spawnOnStart)
        {
            SpawnObstacle();
            ScheduleNextSpawn();
        }
        else
        {
            nextSpawnTime = Time.time + firstSpawnDelay;
        }
    }

    void Update()
    {
        MoveLeft2D.GlobalSpeed = GetCurrentSpeed();

        if (Time.time >= nextSpawnTime)
        {
            SpawnObstacle();
            ScheduleNextSpawn();
        }
    }

    private void SpawnObstacle()
    {
        SpawnType spawnType = PickSpawnType();
        GameObject prefab = GetRandomPrefab(spawnType);
        if (prefab == null)
        {
            Debug.LogWarning("ObstacleSpawner2D needs at least one obstacle prefab.", this);
            return;
        }

        GameObject obstacle = Instantiate(prefab, new Vector3(spawnX, groundY, transform.position.z), Quaternion.identity);
        obstacle.name = spawnType == SpawnType.Crouch ? "Obstacle Crouch" : "Obstacle";
        obstacle.SetActive(true);

        MoveLeft2D moveLeft = obstacle.GetComponent<MoveLeft2D>();
        if (moveLeft == null)
        {
            moveLeft = obstacle.AddComponent<MoveLeft2D>();
        }

        moveLeft.useGlobalSpeed = true;
        moveLeft.destroyDistance = obstacleDestroyDistance;

        FitBoxColliderToSprite2D fitCollider = obstacle.GetComponent<FitBoxColliderToSprite2D>();
        if (fitCollider != null)
        {
            fitCollider.Fit();
        }

        if (spawnType == SpawnType.Crouch)
        {
            obstacle.transform.localScale = new Vector3(
                Mathf.Max(0.01f, crouchObstacleScale.x),
                Mathf.Max(0.01f, crouchObstacleScale.y),
                obstacle.transform.localScale.z);
            AlignBottomToY(obstacle, crouchObstacleBottomY);
        }
        else
        {
            if (alignGroundObstacleBottomToGroundY)
            {
                AlignBottomToY(obstacle, groundY);
            }
            else
            {
                Vector3 position = obstacle.transform.position;
                position.y = groundY;
                obstacle.transform.position = position;
            }
        }

        RememberSpawnType(spawnType);
    }

    private SpawnType PickSpawnType()
    {
        bool canSpawnCrouchObstacle = enableCrouchObstacles
            && Time.time - startTime >= minSecondsBeforeCrouchObstacles
            && crouchObstacleChance > 0f;

        if (!canSpawnCrouchObstacle)
        {
            return SpawnType.Ground;
        }

        if (sameSpawnTypeCount >= maxSameObstacleTypeInRow)
        {
            return lastSpawnType == SpawnType.Crouch ? SpawnType.Ground : SpawnType.Crouch;
        }

        return Random.value < crouchObstacleChance ? SpawnType.Crouch : SpawnType.Ground;
    }

    private void RememberSpawnType(SpawnType spawnType)
    {
        if (spawnType == lastSpawnType)
        {
            sameSpawnTypeCount++;
        }
        else
        {
            lastSpawnType = spawnType;
            sameSpawnTypeCount = 1;
        }
    }

    private GameObject GetRandomPrefab(SpawnType spawnType)
    {
        if (spawnType == SpawnType.Crouch && crouchObstaclePrefabs != null && crouchObstaclePrefabs.Length > 0)
        {
            GameObject prefab = GetRandomPrefabFrom(crouchObstaclePrefabs);
            if (prefab != null)
            {
                return prefab;
            }
        }

        GameObject groundPrefab = GetRandomPrefabFrom(obstaclePrefabs);
        if (groundPrefab != null)
        {
            return groundPrefab;
        }

        if (fallbackTemplate == null)
        {
            fallbackTemplate = CreateFallbackObstacleTemplate();
        }

        return fallbackTemplate;
    }

    private GameObject GetRandomPrefabFrom(GameObject[] prefabs)
    {
        if (prefabs != null && prefabs.Length > 0)
        {
            GameObject prefab = null;
            for (int i = 0; i < prefabs.Length && prefab == null; i++)
            {
                prefab = prefabs[Random.Range(0, prefabs.Length)];
            }

            if (prefab != null)
            {
                return prefab;
            }
        }

        return null;
    }

    private GameObject CreateFallbackObstacleTemplate()
    {
        Sprite obstacleSprite = Resources.Load<Sprite>("icecream_obstacle_sprite");
        if (obstacleSprite == null)
        {
            return null;
        }

        GameObject template = new GameObject("ObstacleFallbackTemplate");
        template.SetActive(false);

        SpriteRenderer renderer = template.AddComponent<SpriteRenderer>();
        renderer.sprite = obstacleSprite;
        renderer.sortingOrder = 3;

        template.AddComponent<BoxCollider2D>();
        FitBoxColliderToSprite2D fitCollider = template.AddComponent<FitBoxColliderToSprite2D>();
        fitCollider.Fit();

        MoveLeft2D moveLeft = template.AddComponent<MoveLeft2D>();
        moveLeft.useGlobalSpeed = true;

        return template;
    }

    private void ScheduleNextSpawn()
    {
        float gap = Random.Range(minGap, maxGap);
        nextSpawnTime = Time.time + gap / Mathf.Max(0.01f, GetCurrentSpeed());
    }

    private float GetCurrentSpeed()
    {
        float speed = startSpeed + (Time.time - startTime) * speedIncreasePerSecond;
        return Mathf.Min(maxSpeed, speed);
    }

    private void AlignBottomToY(GameObject obstacle, float targetBottomY)
    {
        Collider2D collider = obstacle.GetComponent<Collider2D>();
        if (collider == null)
        {
            return;
        }

        float bottomOffset = collider.bounds.min.y - obstacle.transform.position.y;
        Vector3 position = obstacle.transform.position;
        position.y = targetBottomY - bottomOffset;
        obstacle.transform.position = position;
    }
}
