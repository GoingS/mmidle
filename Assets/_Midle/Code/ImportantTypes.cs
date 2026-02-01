using System;
using UnityEngine;

// Region Progression Event Args
[Serializable]
public class RegionChangedEventArgs
{
    public RegionData PreviousRegion;
    public RegionData NewRegion;
}

[Serializable]
public class RegionUnlockedEventArgs
{
    public RegionData UnlockedRegion;
}

[Serializable]
public class RegionProgressionSaveData
{
    public string CurrentRegionName;
    public string[] UnlockedRegionNames;
}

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
    public ItemBundle Items;
    public int[] MaterialAmounts;
    public int GoldCost;
}

// Drop System
public enum DropType
{
    Weapon,
    Gem,
    Material,
    Gold
}

// Player Save Data
[Serializable]
public class PlayerSaveData
{
    public int Level;
    public int CurrentXp;
    public int Gold;
    public int EquippedWeaponIndex;
    public WeaponInstanceSaveData[] OwnedWeapons;
}

[Serializable]
public class WeaponInstanceSaveData
{
    public string WeaponDataName;
    public int RefineLevel;
    public ModifierSaveData[] Modifiers;
    public string[] GemNames;
}

[Serializable]
public class ModifierSaveData
{
    public string ModifierDataName;
    public float Value;
}

// Combat Events
[Serializable]
public class EncounterStartedEventArgs
{
    public RegionData Region;
    public bool IsBoss;
}

// Refinement System
public enum RefinementFailureReason
{
    None,
    RequirementsNotMet,
    RefineFailed
}

[Serializable]
public class RefinementResult
{
    public bool Success;
    public RefinementFailureReason FailureReason;
    public int OldLevel;
    public int NewLevel;
    public WeaponInstance DestroyedWeapon;

    public RefinementResult(bool success, int oldLevel, int newLevel)
    {
        Success = success;
        FailureReason = RefinementFailureReason.None;
        OldLevel = oldLevel;
        NewLevel = newLevel;
        DestroyedWeapon = null;
    }

    public RefinementResult(bool success, RefinementFailureReason reason, WeaponInstance destroyed = null)
    {
        Success = success;
        FailureReason = reason;
        OldLevel = -1;
        NewLevel = -1;
        DestroyedWeapon = destroyed;
    }
}

