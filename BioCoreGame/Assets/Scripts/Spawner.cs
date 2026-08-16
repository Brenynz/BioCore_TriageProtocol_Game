using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject bacteriaPrefab;
    public float spawnRate = 1.5f; // Genera un enemigo cada 1.5 segundos
    public float minY = -7f;
    public float maxY = 7f;

    void Start()
    {
        InvokeRepeating(nameof(GenerarBacteria), 1f, spawnRate);
    }

    void GenerarBacteria()
    {
        float yPos = Random.Range(minY, maxY);
        Vector3 spawnPos = new Vector3(transform.position.x, yPos, 0);
        Instantiate(bacteriaPrefab, spawnPos, Quaternion.identity);
    }
}
