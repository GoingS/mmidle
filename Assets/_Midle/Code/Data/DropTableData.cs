using System;
using UnityEngine;

[CreateAssetMenu(fileName = "New Drop Table", menuName = "Midle/Drop Table")]
public class DropTableData : ScriptableObject
{
    [Header("Drop Table")]
    public DropTableEntry[] entries;

    [Header("Settings")]
    [Tooltip("If true, only one item can drop. If false, each entry is rolled independently")]
    // TODO
    [HideInInspector] public bool singleDrop = true;

    public ItemStack RollDrop()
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

        float roll = UnityEngine.Random.Range(0f, totalChance);
        float cumulative = 0f;

        for (int i = 0; i < entries.Length; i++)
        {
            cumulative += entries[i].dropChance;
            if (roll <= cumulative)
            {
                return RollEntry(entries[i]);
            }
        }

        return null;
    }

    private ItemStack RollEntry(DropTableEntry dropTableEntry)
    {
        int amount = UnityEngine.Random.Range(dropTableEntry.minAmount, dropTableEntry.maxAmount + 1);
        return new ItemStack(dropTableEntry.itemData, amount);
    }
}

[Serializable]
public class DropTableEntry
{
    [Tooltip("Reference to weapon, gem, or material")]
    public ItemData itemData;

    [Range(0f, 1f)]
    public float dropChance;

    [Tooltip("Min/max stack size for stackable items")]
    public int minAmount = 1;
    public int maxAmount = 1;
}