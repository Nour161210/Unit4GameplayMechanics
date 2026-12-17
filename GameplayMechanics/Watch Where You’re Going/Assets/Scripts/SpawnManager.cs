using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject enemyPrefab;
    public float spawnRange = 9.0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
        
        Instantiate(enemyPrefab,GeneralSpawnPosition(), enemyPrefab.transform.rotation);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private Vector3 GeneralSpawnPosition()
    {
        float spawnPosX = Random.Range(spawnRange, spawnRange);

        float spawnPosZ = Random.Range(spawnRange, spawnRange);

        Vector3 randomPos = new Vector3(spawnPosX, 0, spawnPosZ);
        return randomPos;
    }
}
