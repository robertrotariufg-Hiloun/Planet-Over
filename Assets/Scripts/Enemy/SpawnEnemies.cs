using UnityEngine;

public class SpawnEnemies : MonoBehaviour
{
    public GameObject[] enemigosPrefabs;
    public Transform[] spawnPoints;

    [Range(0, 100)]
    public float probabilidad = 70f;    

    void Start()
    {
        SpawnEnemigos();
    }

    private void SpawnEnemigos()
    {
        for (int i = 0; i < spawnPoints.Length; i++)
        {
            float dado = Random.Range(0f, 100f);

            if (dado < probabilidad)
            {
                GameObject prefabAleatorio = enemigosPrefabs[Random.Range(0, enemigosPrefabs.Length)];
                Instantiate(prefabAleatorio, spawnPoints[i].position, spawnPoints[i].rotation);
            }
        }
    }
}
