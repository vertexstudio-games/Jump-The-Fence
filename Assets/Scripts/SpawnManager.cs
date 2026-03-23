using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject spawnPrefab;
    private PlayerController playerControllerScript;
    public Vector3 spawnPos = new Vector3(40f, 0f, 0f);

    public float startDelay = 2f;
    public float repeatRate = 2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        InvokeRepeating("SpawnObstacle", startDelay, repeatRate);
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void SpawnObstacle()
    {
        if (playerControllerScript.gameOver == false)
        {
            Instantiate(spawnPrefab, spawnPos, spawnPrefab.transform.rotation);
        }
    }
}
