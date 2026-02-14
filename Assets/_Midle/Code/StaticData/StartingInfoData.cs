using UnityEngine;

[CreateAssetMenu(fileName = "New StartingInfo", menuName = "Midle/Starting Info")]
public class StartingInfoData : ScriptableObject
{
    [Header("Starting Equipment")]
    public WeaponData EquippedWeapon;

    [Header("Starting Items")]
    public ItemStack[] StartingItems;

    public int StartingGold = 5;

    [Header("Player Stats")]
    public int PlayerMaxHp = 100;

    public XPProgressionSO xpProgression;
}
