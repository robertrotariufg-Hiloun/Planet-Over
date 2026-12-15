using UnityEngine;

public class SpawnRecursos : MonoBehaviour
{
    public GameObject[] recursosPrefabs;
    public Transform[] spawnPoints;

    void Start()
    {
        SpawnearRecursos();
    }

    private void SpawnearRecursos()
    {
        int cantidad = Random.Range(1, spawnPoints.Length + 1);

        for (int i = 0; i < cantidad; i++)
        {
            GameObject prefabAleatorio = recursosPrefabs[Random.Range(0, recursosPrefabs.Length)];
            Instantiate(prefabAleatorio, spawnPoints[i].position, spawnPoints[i].rotation);
        }
    }
}
