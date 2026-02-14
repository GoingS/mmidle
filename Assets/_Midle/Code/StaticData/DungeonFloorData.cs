using UnityEngine;

[CreateAssetMenu(fileName = "New Dungeon Floor", menuName = "Midle/Dungeon Floor")]
public class DungeonFloorData : ScriptableObject
{
    [Header("Floor Info")]
    public int floorNumber = 1;
    public string floorName;

    [Header("Enemy Pool (Battles 1-9)")]
    public EnemyData[] enemyPool;

    [Header("Boss (Battle 10)")]
    public EnemyData bossEnemy;

    [Header("Region Unlock")]
    [Tooltip("Regions that get unlocked when the boss of this floor is defeated")]
    public RegionData[] unlockedRegions;

    public const int BATTLES_PER_FLOOR = 10;
    public const int BOSS_BATTLE_INDEX = 9;

    public EnemyData GetRandomEnemy()
    {
        if (enemyPool == null || enemyPool.Length == 0)
        {
            return null;
        }

        return enemyPool[Random.Range(0, enemyPool.Length)];
    }

    public EnemyData GetEnemyForBattle(int battleIndex)
    {
        if (battleIndex >= BOSS_BATTLE_INDEX)
        {
            return bossEnemy;
        }

        return GetRandomEnemy();
    }

    public bool IsBossBattle(int battleIndex)
    {
        return battleIndex >= BOSS_BATTLE_INDEX;
    }
}
