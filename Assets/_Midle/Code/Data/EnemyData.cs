using UnityEngine;

[CreateAssetMenu(fileName = "New Enemy", menuName = "Midle/Enemy")]
public class EnemyData : ScriptableObject
{
    [Header("Enemy Info")]
    public string enemyName;
    public Sprite icon;
    public EnemyType enemyType;

    [Header("Stats")]
    public int maxHp = 100;
    public int xpReward = 10;

    [Header("Drops")]
    public DropTableData dropTable;
}
