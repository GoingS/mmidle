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
        float[] weights = new float[enemies.Length];
        for (int i = 0; i < enemies.Length; i++)
        {
            weights[i] = (spawnWeights != null && i < spawnWeights.Length) ? spawnWeights[i] : 1f;
            totalWeight += weights[i];
        }

        float roll = Random.Range(0f, totalWeight);
        float cumulative = 0f;

        for (int i = 0; i < enemies.Length; i++)
        {
            cumulative += weights[i];
            if (roll <= cumulative)
            {
                return enemies[i];
            }
        }

        return enemies[0];
    }
}
