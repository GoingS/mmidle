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

public enum WeaponType
{
    None,
    Sword,
    Staff,
    Bow
}

public enum DungeonState
{
    Idle,
    InProgress,
    BossDefeated,
    PlayerDied
}

[Serializable]
public class DungeonSaveData
{
    public int CurrentFloor;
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
public class MaterialRequirement
{
    public RefineMaterialData Material;
    public int Amount = 1;
}

[Serializable]
public class RefineRequirement
{
    [Header("Primary Material (legacy)")]
    public RefineMaterialData Material;
    public int MaterialAmount;

    [Header("Additional Materials")]
    public MaterialRequirement[] Materials;

    public int GoldCost;

    public MaterialRequirement[] GetAllMaterials()
    {
        var list = new System.Collections.Generic.List<MaterialRequirement>();

        // Legacy single material
        if (Material != null && MaterialAmount > 0)
        {
            list.Add(new MaterialRequirement { Material = Material, Amount = MaterialAmount });
        }

        // Additional materials array
        if (Materials != null)
        {
            foreach (var mat in Materials)
            {
                if (mat != null && mat.Material != null)
                {
                    list.Add(mat);
                }
            }
        }

        return list.ToArray();
    }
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

