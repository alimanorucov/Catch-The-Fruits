using UnityEngine;

public class FruitSpawner : MonoBehaviour
{
    public Transform spawnPoint;
    public GameObject[] fruits;
    public GameObject Knife;

    private float fruitTimer;
    private float knifeTimer;

    void Start()
    {
        // Baþlangýçta rastgele süreler ata
        fruitTimer = Random.Range(1f, 7f);
        knifeTimer = Random.Range(1f, 7f);
    }

    void Update()
    {
        // Fruit timer
        fruitTimer -= Time.deltaTime;
        if (fruitTimer <= 0f)
        {
            SpawnOne();
            fruitTimer = Random.Range(1f, 7f); // Yeni random süre
        }

        // Knife timer
        knifeTimer -= Time.deltaTime;
        if (knifeTimer <= 0f)
        {
            Spawnknife();
            knifeTimer = Random.Range(1f, 7f); // Yeni random süre
        }
    }

    void SpawnOne()
    {
        if (spawnPoint == null || fruits.Length == 0) return;

        GameObject prefab = fruits[Random.Range(0, fruits.Length)];
        if (prefab == null) return;

        Vector3 spawnPos = spawnPoint.position;

        GameObject fruit = Instantiate(prefab, spawnPos, Quaternion.identity);
        Destroy(fruit, 5f);
    }

    void Spawnknife()
    {
        if (spawnPoint == null || Knife == null) return;

        Vector3 spawnPosition = spawnPoint.position;

        // Býçaðý spawn et ve rotasyonunu -90 yap
        GameObject knifeInstance = Instantiate(Knife, spawnPosition, Quaternion.Euler(0, 0, -90));
        Destroy(knifeInstance, 5f);
    }
}