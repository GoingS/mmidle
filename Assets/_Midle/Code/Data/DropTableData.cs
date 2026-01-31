using UnityEngine;

[CreateAssetMenu(fileName = "New Drop Table", menuName = "Midle/Drop Table")]
public class DropTableData : ScriptableObject
{
    [Header("Drop Table")]
    public DropTableEntry[] entries;

    [Header("Settings")]
    [Tooltip("If true, only one item can drop. If false, each entry is rolled independently")]
    public bool singleDrop = true;

    public DropTableEntry RollDrop()
    {
        if (entries == null || entries.Length == 0)
        {
            return null;
        }

        float totalChance = 0f;
        for (int i = 0; i < entries.Length; i++)
        {
            totalChance += entries[i].dropChance;
        }

        float roll = Random.Range(0f, totalChance);
        float cumulative = 0f;

        for (int i = 0; i < entries.Length; i++)
        {
            cumulative += entries[i].dropChance;
            if (roll <= cumulative)
            {
                return entries[i];
            }
        }

        return null;
    }
}
