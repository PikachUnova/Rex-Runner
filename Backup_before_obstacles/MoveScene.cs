using UnityEngine;

public class MoveScene : MonoBehaviour
{
    [Header("Terrian Prefabs")]
    public GameObject terrain;

    [Header("Obstacle Prefabs")]
    public GameObject[] obstaclePrefabs;

    [Header("Spawn Settings")]
    public float spawnZ = 150f;


    [Header("Random Position")]
    public float minX = -2f;
    public float maxX = 2f;

    private float timer;
    private float currentSpeed = 25f;

    void Start()
    {
        
    }

    void Update()
    {
        if (RunnerGame.runnerGame.isGameOver) return;

        timer += Time.deltaTime;
        float randomInterval = Random.Range(2f, 4f);
        if (timer >= randomInterval)
        {
            SpawnObstacle();
            timer = 0f;
        }
    }

    void SpawnObstacle()
    {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0)
            return;

        int index = Random.Range(0, obstaclePrefabs.Length);
        float randomX = Random.Range(minX, maxX);

        Vector3 spawnPosition;
        int randomHeight = Random.Range(0, 2);
        if (index == 1 && randomHeight == 1)
            spawnPosition = new Vector3(randomX, 4f, spawnZ);
        else
            spawnPosition = new Vector3(randomX, 0, spawnZ);

        GameObject newObstacle = Instantiate(obstaclePrefabs[index], spawnPosition, Quaternion.identity, transform);

        Obstacle movementScript = newObstacle.GetComponent<Obstacle>();
        if (movementScript != null)
        {
            if (index == 0)
                movementScript.currentSpeed = currentSpeed; 
            else if (index == 1)
                movementScript.currentSpeed = currentSpeed + 5; 

        }
    }
    
}
