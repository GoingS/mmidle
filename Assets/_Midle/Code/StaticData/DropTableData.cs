using System;
using UnityEngine;

[Serializable]
public class DropTable
{
    public DropTableEntry[] Entries;

    public bool HasEntries => Entries != null && Entries.Length > 0;

    public ItemStack RollDrop()
    {
        if (Entries == null || Entries.Length == 0)
        {
            return null;
        }

        float totalChance = 0f;
        for (int i = 0; i < Entries.Length; i++)
        {
            totalChance += Entries[i].DropChance;
        }

        float roll = UnityEngine.Random.Range(0f, totalChance);
        float cumulative = 0f;

        for (int i = 0; i < Entries.Length; i++)
        {
            cumulative += Entries[i].DropChance;
            if (roll <= cumulative)
            {
                return RollEntry(Entries[i]);
            }
        }

        return null;
    }

    private ItemStack RollEntry(DropTableEntry entry)
    {
        int amount = UnityEngine.Random.Range(entry.MinAmount, entry.MaxAmount + 1);
        return new ItemStack(entry.Item, amount);
    }
}

[Serializable]
public class DropTableEntry
{
    [Tooltip("Reference to weapon, gem, or material")]
    public ItemData Item;

    [Range(0f, 1f)]
    public float DropChance;

    [Tooltip("Min/max stack size for stackable items")]
    public int MinAmount = 1;
    public int MaxAmount = 1;
}

[CreateAssetMenu(fileName = "New Drop Table", menuName = "Midle/Drop Table")]
public class DropTableData : ScriptableObject
{
    public DropTable Table;

    public ItemStack RollDrop()
    {
        return Table?.RollDrop();
    }
}