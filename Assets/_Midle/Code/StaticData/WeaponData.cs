using UnityEngine;

[CreateAssetMenu(fileName = "New Weapon", menuName = "Midle/Weapon")]
public class WeaponData : ItemData
{
    [Header("Requirements")]
    public int requiredPlayerLevel = 0;

    [Header("Weapon Type")]
    public WeaponType weaponType = WeaponType.Sword;

    [Header("Base Stats")]
    public int baseDamage = 10;
    public float damagePerUpgrade = 1.0f;
    public float boostMultiplier = 10f;
    public float attackSpeed = 1f;

    [Header("Gem Slots")]
    [Range(0, 3)]
    public int gemSlotCount = 0;

    [Header("Refinement")]
    public RefineChanceTableData refineChanceTable;

    [Tooltip("Requirements for each refine level (index 0 = +0 to +1, etc.)")]
    public RefineRequirement[] refineRequirements = new RefineRequirement[9];

    public override bool IsStackable
    {
        get { return false; }
    }

    public float GetDamageAtLevel(int refineLevel)
    {
        // level 1 = refineLevel 0, level 2 = refineLevel 1, etc.
        int level = refineLevel + 1;
        int boostCount = (refineLevel-1) / 5; // boost at level 6, 11, 16...

        float damage = baseDamage;
        damage *= UnityEngine.Mathf.Pow(damagePerUpgrade, refineLevel);
        damage *= UnityEngine.Mathf.Pow(boostMultiplier, boostCount);

        return damage;
    }

    public float GetRefineSuccessChance(int currentLevel)
    {
        return refineChanceTable.GetSuccessChance(currentLevel);
    }
}
