using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class MineralController : MonoBehaviour
{
    [Serializable]
    public class DropPrefab
    {
        public TipoRecurso tipo;
        public GameObject prefab;
    }

    [Header("VIDA")]
    [SerializeField] private float hits = 3f;

    [Header("DROP")]
    [SerializeField] private TipoRecurso dropResource;
    [SerializeField] private DropPrefab[] dropPrefabs;
    [SerializeField] private float spreadRadius = 0.8f;

    [Header("EFECTO")]
    [SerializeField] private GameObject breakEffect;

    private bool isBroken;

    public void TakeDamage(float damage)
    {
        if (isBroken)
        {
            return;
        }

        hits -= damage;

        if (hits <= 0)
        {
            isBroken = true;
            DropResource();
            Instantiate(breakEffect, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }

    private void DropResource()
    {
        TipoRecurso tipo = dropResource == TipoRecurso.Piedra ? TablaProbabilidades.TipoAlPicarPiedra() : dropResource;
        int amount = TablaProbabilidades.Cantidad(tipo);
        GameObject prefab = GetPrefab(tipo);

        for (int i = 0; i < amount; i++)
        {
            SpawnDrop(prefab, tipo);
        }
    }

    private GameObject GetPrefab(TipoRecurso tipo)
    {
        foreach (DropPrefab d in dropPrefabs)
        {
            if (d.tipo == tipo)
            {
                return d.prefab;
            }
        }

        return dropPrefabs[0].prefab;
    }

    private void SpawnDrop(GameObject prefab, TipoRecurso tipo)
    {
        Vector2 destino = (Vector2)transform.position + Random.insideUnitCircle * spreadRadius;
        GameObject drop = Instantiate(prefab, transform.position, Quaternion.identity);
        ResourceDrop resource = drop.GetComponent<ResourceDrop>();
        resource.SetResourceType(tipo);
        resource.Launch(destino);
    }
}