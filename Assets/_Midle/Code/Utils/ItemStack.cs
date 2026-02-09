using System;
using UnityEngine;

[Serializable]
public class ItemStack
{
    public ItemData item;
    public int quantity;
    [NonSerialized] public WeaponInstance weaponInstance;

    public bool IsWeapon => weaponInstance != null && weaponInstance.Data != null;
    public Sprite Icon => IsWeapon ? weaponInstance.Data.Icon : item?.Icon;
    public string DisplayName => IsWeapon ? weaponInstance.Data.ItemName : item?.ItemName;

    public ItemStack(ItemData item, int quantity)
    {
        this.item = item;
        this.quantity = quantity;
    }

    public ItemStack(WeaponInstance weapon)
    {
        this.item = weapon.Data;
        this.quantity = 1;
        this.weaponInstance = weapon;
    }

    // Shared weaponInstance reference is intentional — weapons have identity
    public ItemStack Clone()
    {
        ItemStack clone = new ItemStack(item, quantity);
        clone.weaponInstance = weaponInstance;
        return clone;
    }

    public override string ToString()
    {
        if (IsWeapon)
        {
            return $"{weaponInstance.Data.ItemName} +{weaponInstance.RefineLevel}";
        }
        return $"{item?.ItemName ?? "null"} x{quantity}";
    }

    public static implicit operator ItemStack((ItemData item, int qty) tuple)
        => new ItemStack(tuple.item, tuple.qty);
}
