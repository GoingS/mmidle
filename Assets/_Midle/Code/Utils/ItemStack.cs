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

    public bool CanStackWith(ItemStack other)
    {
        if (other == null)
        {
            return false;
        }

        // Non-weapon items stack by item type (handled by ItemBundle logic)
        if (!IsWeapon && !other.IsWeapon)
        {
            return item == other.item;
        }

        // Weapons can only stack with weapons
        if (IsWeapon != other.IsWeapon)
        {
            return false;
        }

        // Weapons stack if they have the same base data and refine level
        // Note: Weapons with modifiers or gems should not stack (future enhancement)
        return weaponInstance.Data == other.weaponInstance.Data &&
               weaponInstance.RefineLevel == other.weaponInstance.RefineLevel;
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
