using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class SpawnRecursos : MonoBehaviour
{
    [Serializable]
    public class OpcionSpawn
    {
        public GameObject prefab;
        [Range(0, 100)] public float probabilidad;
    }

    public OpcionSpawn[] recursos;
    public Transform[] spawnPoints;

    void Start()
    {
        foreach (Transform punto in spawnPoints)
        {
            GameObject prefab = ElegirPrefab();

            if (prefab != null)
            {
                Instantiate(prefab, punto.position, punto.rotation);
            }
        }
    }

    private GameObject ElegirPrefab()
    {
        float r = Random.Range(0f, 100f);
        float acumulado = 0f;

        foreach (OpcionSpawn opcion in recursos)
        {
            acumulado += opcion.probabilidad;

            if (r < acumulado)
            {
                return opcion.prefab;
            }
        }

        return null;
    }
}