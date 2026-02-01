using UnityEngine;

[CreateAssetMenu(fileName = "New Region", menuName = "Midle/Region")]
public class RegionData : ScriptableObject
{
    [Header("Region Info")]
    public string regionName;
    public Sprite background;
    public int requiredPlayerLevel = 1;

    [Header("Enemy Pool")]
    public EnemyData[] enemies;

    [Tooltip("Spawn weights for each enemy (same order as enemies array)")]
    public float[] spawnWeights;

    public int Waves => 5;

    public EnemyData GetRandomEnemy()
    {
        if (enemies == null || enemies.Length == 0)
        {
            return null;
        }

        float totalWeight = 0f;
        for (int i = 0; i < enemies.Length; i++)
        {
            float weight = (i < spawnWeights.Length) ? spawnWeights[i] : 1f;
            totalWeight += weight;
        }

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        for (int i = 0; i < enemies.Length; i++)
        {
            float weight = (i < spawnWeights.Length) ? spawnWeights[i] : 1f;
            cumulative += weight;
            if (roll <= cumulative)
            {
                return enemies[i];
            }
        }

        return enemies[0];
    }
}
