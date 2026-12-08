using UnityEngine;

public class MoveScene : MonoBehaviour
{
    [Header("Terrian Prefabs")]
    public GameObject terrain;

    [Header("Obstacle Prefabs")]
    public GameObject[] obstaclePrefabs;

    [Header("Spawn Settings")]
    public float spawnZ = 500f; // Z position where obstacles will spawn
    public int crowScore = 2000; // crows appear from this score


    [Header("Random Position")]
    public float minX = -2f;
    public float maxX = 2f;

    private float timer;
    private float speed = 25f;

    void Start()
    {
        InitialObstacleSpawn();
    }

    void Update()
    {
        if (RunnerGame.runnerGame.isGameOver) return;

        timer += Time.deltaTime;
        float randomInterval = Random.Range(3f, 5f);
        if (timer >= randomInterval)
        {
            SpawnObstacle(spawnZ);
            timer = 0f;
        }
    }

    void InitialObstacleSpawn()
    {
        for (int i = 1; i < 6; i++)
        {
            float zPos = (100f * i) - Random.Range(0f, 40f);
            SpawnObstacle(zPos);
        }
    }

    void SpawnObstacle(float zPos)
    {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0)
            return;
        int index = 0;
        if (RunnerGame.runnerGame != null)
            index = RunnerGame.runnerGame.score >= crowScore ? Random.Range(0, obstaclePrefabs.Length) : Random.Range(0, obstaclePrefabs.Length - 1);
        else
            index = Random.Range(0, obstaclePrefabs.Length - 1);
        
        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPosition;
        int randomHeight = Random.Range(0, 2);
        if (index == obstaclePrefabs.Length - 1 && randomHeight == 1)
            spawnPosition = new Vector3(randomX, 4f, zPos);
        else
            spawnPosition = new Vector3(randomX, 0, zPos);

        GameObject newObstacle = Instantiate(obstaclePrefabs[index], spawnPosition, Quaternion.identity, transform);

        Obstacle movementScript = newObstacle.GetComponent<Obstacle>();
        if (movementScript != null)
        {
            // Same speed as the ground and trees, so obstacles move with the world.
            ScrollEnvironment scroll = GetComponent<ScrollEnvironment>();
            movementScript.currentSpeed = scroll != null ? scroll.speed : speed;

        }
    }
    
}
