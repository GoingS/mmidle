using UnityEngine;

[CreateAssetMenu(fileName = "New Weapon", menuName = "Midle/Weapon")]
public class WeaponData : ItemData
{
    [Header("Requirements")]
    public int requiredPlayerLevel = 0;

    [Header("Base Stats")]
    public int baseDamage = 10;
    public int damagePerUpgrade = 10;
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
        return baseDamage + (damagePerUpgrade * refineLevel);
    }

    public float GetRefineSuccessChance(int currentLevel)
    {
        if (refineChanceTable == null)
        {
            return 0f;
        }
        return refineChanceTable.GetSuccessChance(currentLevel);
    }
}
