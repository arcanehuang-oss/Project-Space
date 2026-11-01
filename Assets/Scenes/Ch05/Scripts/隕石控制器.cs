using System.Collections.Generic;
using UnityEngine;

public class MeteoriteSpawner : MonoBehaviour
{
    [SerializeField] private GameObject asteroid;

    public static MeteoriteSpawner Instance;

    public Vector2 spawnRange;

    public int enemyCount;

    private readonly List<GameObject> spawnedMeteorites = new();
    public List<GameObject> SpawnedMeteorites
    {
        get { return spawnedMeteorites; }
    }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Spawn();
    }

    void Spawn()
    {
        for (var i = 0; i < enemyCount; ++i)
        {
            // 距離玩家 5 個單位內不生成隕石，避免距離玩家太近
            Vector3 randomPos = new (
                Random.Range(-spawnRange.x, spawnRange.x),
                0,
                Random.Range(5, spawnRange.y)
            );

            spawnedMeteorites.Add(Instantiate(asteroid, randomPos, Quaternion.identity));
        }
    }

    public void RespawnMeteorites()
    {
        foreach (GameObject meteorite in spawnedMeteorites)
        {
            Destroy(meteorite);
        }

        // 清空已生成的隕石列表 spawnedMeteorites，然後重新生成新的隕石
        spawnedMeteorites.Clear();
        Spawn();
    }
}
