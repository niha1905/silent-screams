using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CollectibleSpawnData
{
    public Vector3 position;
    public Vector3 rotationEuler;
    public Vector3 scale = Vector3.one;
}

public class CollectibleSpawnController : MonoBehaviour
{
    [Header("General")]
    public GameObject collectiblePrefab;

    [Header("Floor Placement Spawn Data")]
    public CollectibleSpawnData[] spawnData = new CollectibleSpawnData[8];

    [Header("Events")]
    public GameEvent onCollectibleSpawn;

    private void Awake()
    {
        // Base (center) ground position
        Vector3 basePosition = new Vector3(-16.46678f, -3.040872f, -19.67714f);

        // Grid dimensions and spacing
        int rows = 2;
        int cols = 4;
        float xSpacing = 1.5f;
        float zSpacing = 1.5f;

        // Calculate offset so grid is centered around base position
        float totalWidth = (cols - 1) * xSpacing;
        float totalDepth = (rows - 1) * zSpacing;
        Vector3 offset = new Vector3(totalWidth / 2f, 0, totalDepth / 2f);

        // Fill grid
        int index = 0;
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                if (index >= spawnData.Length)
                    break;

                Vector3 localOffset = new Vector3(col * xSpacing, 0, row * zSpacing);
                spawnData[index] = new CollectibleSpawnData()
                {
                    position = basePosition + localOffset - offset,
                    rotationEuler = Vector3.zero,
                    scale = Vector3.one
                };

                index++;
            }
        }
    }

    public void SpawnCollectibles()
    {
        if (collectiblePrefab == null)
        {
            Debug.LogWarning("❌ Collectible prefab not assigned!");
            return;
        }

        foreach (var data in spawnData)
        {
            GameObject obj = Instantiate(collectiblePrefab, data.position, Quaternion.Euler(data.rotationEuler));
            obj.transform.localScale = data.scale;

            if (onCollectibleSpawn != null)
                onCollectibleSpawn.Raise(obj);
        }

        Debug.Log($"✅ Spawned {spawnData.Length} collectibles centered on the ground grid");
    }
}