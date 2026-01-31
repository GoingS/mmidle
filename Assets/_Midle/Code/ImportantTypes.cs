using System;
using UnityEngine;

public enum EnemyType
{
    Normal,
    Undead,
    Demon,
    Beast,
    Plant,
    Insect,
    Dragon,
    Boss
}

public enum ModifierType
{
    FlatDamage,
    PercentDamage,
    AttackSpeed,
    DamageVsUndead,
    DamageVsDemon,
    DamageVsBeast,
    DamageVsPlant,
    DamageVsInsect,
    DamageVsDragon,
    DamageVsBoss,
    CritChance,
    CritDamage
}

[Serializable]
public class RefineRequirement
{
    [Tooltip("Materials required for this refine level")]
    public RefineMaterialData[] materials;
    public int[] MaterialAmounts;
    public int GoldCost;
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
