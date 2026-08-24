using UnityEngine;

public class ObjectSpawner : MonoBehaviour
{
    [Header("Objects")]
    [SerializeField] private GameObject[] foodPrefabs;
    [SerializeField] private GameObject hazardPrefab;

    [Header("Spawn Position")]
    [SerializeField] private float minY = -2f;
    [SerializeField] private float maxY = 3.5f;

    [Header("Spawn Time")]
    [SerializeField] private float minSpawnTime = 1f;
    [SerializeField] private float maxSpawnTime = 2f;

    [Header("Hazards")]
    [Range(0f, 1f)]
    [SerializeField] private float hazardChance = 0.1f;

    [Header("Throw - Horizontal Force")]
    [SerializeField] private float minHorizontalForce = 4.5f;
    [SerializeField] private float maxHorizontalForce = 6f;

    [Header("Throw - Vertical Force")]
    [SerializeField] private float minVerticalForce = 3.5f;
    [SerializeField] private float maxVerticalForce = 5.5f;

    private float spawnTimer;

    private void Start()
    {
        SetNextSpawnTime();
    }

    private void Update()
    {
        if (GameManager.Instance.CurrentState !=
            GameManager.GameState.Playing)
        {
            return;
        }

        spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0f)
        {
            SpawnObject();
            SetNextSpawnTime();
        }
    }

    private void SetNextSpawnTime()
    {
        spawnTimer = Random.Range(
            minSpawnTime,
            maxSpawnTime
        );
    }

    private void SpawnObject()
    {
        float randomY = Random.Range(
            minY,
            maxY
        );

        Vector3 spawnPosition = new Vector3(
            transform.position.x,
            randomY,
            0f
        );

        GameObject objectToSpawn;

        if (Random.value < hazardChance &&
            hazardPrefab != null)
        {
            objectToSpawn = hazardPrefab;
        }
        else
        {
            if (foodPrefabs.Length == 0)
            {
                Debug.LogError(
                    "Nenhum Food Prefab foi colocado no ObjectSpawner!"
                );

                return;
            }

            objectToSpawn =
                foodPrefabs[
                    Random.Range(
                        0,
                        foodPrefabs.Length
                    )
                ];
        }

        GameObject spawnedObject =
            Instantiate(
                objectToSpawn,
                spawnPosition,
                Quaternion.identity
            );

        ObjectMover mover =
            spawnedObject.GetComponent<ObjectMover>();

        if (mover == null)
        {
            Debug.LogError(
                spawnedObject.name +
                " precisa ter o componente ObjectMover!"
            );

            return;
        }

        // Descobre de qual lado o objeto está sendo lançado.
        float direction;

        if (transform.position.x < 0f)
        {
            direction = 1f;
        }
        else
        {
            direction = -1f;
        }

        // Escolhe uma força aleatória dentro dos valores definidos.
        float horizontalForce = Random.Range(
            minHorizontalForce,
            maxHorizontalForce
        );

        float verticalForce = Random.Range(
            minVerticalForce,
            maxVerticalForce
        );

        mover.Initialize(
            direction,
            horizontalForce,
            verticalForce
        );
    }
}