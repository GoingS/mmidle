using System;
using System.Collections.Generic;
using UnityEngine;

public class DropSubsystem
{
    public event Action<WeaponInstance> OnWeaponDropped;
    public event Action<GemData, int> OnGemDropped;
    public event Action<RefineMaterialData, int> OnMaterialDropped;
    public event Action<int> OnGoldDropped;

    private ModifierData[] _possibleModifiers;
    private int _modifiersPerWeapon = 2;

    public void Initialize()
    {
        _possibleModifiers = Resources.LoadAll<ModifierData>("Modifiers");
        Debug.Log($"[DropSubsystem] Initialized with {_possibleModifiers?.Length ?? 0} possible modifiers");
    }

    public void SetModifierPool(ModifierData[] modifiers, int modifiersPerWeapon)
    {
        _possibleModifiers = modifiers;
        _modifiersPerWeapon = modifiersPerWeapon;
    }

    public List<DropResult> ProcessDropTable(DropTableData dropTable)
    {
        List<DropResult> results = new List<DropResult>();

        if (dropTable == null)
        {
            return results;
        }

        ItemStack drop = dropTable.RollDrop();
        if (drop == null || drop.item == null)
        {
            return results;
        }

        DropResult result = ProcessItemStack(drop);
        if (result != null)
        {
            results.Add(result);
            RaiseDropEvent(result);
        }

        return results;
    }

    private DropResult ProcessItemStack(ItemStack itemStack)
    {
        if (itemStack == null || itemStack.item == null)
        {
            return null;
        }

        ItemData item = itemStack.item;
        int amount = itemStack.quantity;

        if (item is WeaponData weaponData)
        {
            WeaponInstance weaponInstance = CreateDroppedWeapon(weaponData);
            return new DropResult
            {
                Type = DropType.Weapon,
                Item = weaponInstance,
                Amount = 1
            };
        }
        else if (item is GemData gemData)
        {
            return new DropResult
            {
                Type = DropType.Gem,
                Item = gemData,
                Amount = amount
            };
        }
        else if (item is RefineMaterialData materialData)
        {
            return new DropResult
            {
                Type = DropType.Material,
                Item = materialData,
                Amount = amount
            };
        }

        return null;
    }

    private WeaponInstance CreateDroppedWeapon(WeaponData weaponData)
    {
        if (_possibleModifiers != null && _possibleModifiers.Length > 0)
        {
            return WeaponFactory.CreateWithRandomModifiers(weaponData, _possibleModifiers, _modifiersPerWeapon);
        }
        else
        {
            return WeaponFactory.Create(weaponData);
        }
    }

    private void RaiseDropEvent(DropResult result)
    {
        switch (result.Type)
        {
            case DropType.Weapon:
                OnWeaponDropped?.Invoke((WeaponInstance)result.Item);
                Debug.Log($"[DropSubsystem] Weapon dropped: {((WeaponInstance)result.Item).Data.ItemName}");
                break;

            case DropType.Gem:
                GemData gem = (GemData)result.Item;
                OnGemDropped?.Invoke(gem, result.Amount);
                Debug.Log($"[DropSubsystem] Gem dropped: {gem.ItemName} x{result.Amount}");
                break;

            case DropType.Material:
                RefineMaterialData material = (RefineMaterialData)result.Item;
                OnMaterialDropped?.Invoke(material, result.Amount);
                Debug.Log($"[DropSubsystem] Material dropped: {material.ItemName} x{result.Amount}");
                break;

            case DropType.Gold:
                OnGoldDropped?.Invoke(result.Amount);
                Debug.Log($"[DropSubsystem] Gold dropped: {result.Amount}");
                break;
        }
    }

    public DropResult CreateGoldDrop(int amount)
    {
        DropResult result = new DropResult
        {
            Type = DropType.Gold,
            Item = null,
            Amount = amount
        };
        RaiseDropEvent(result);
        return result;
    }
}

public class DropResult
{
    public DropType Type;
    public object Item;
    public int Amount;
}
