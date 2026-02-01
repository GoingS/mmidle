using System;
using System.Collections.Generic;

[Serializable]
public class WeaponInstance
{
    public WeaponData Data { get; private set; }
    public int RefineLevel { get; private set; }

    private List<ModifierInstance> _modifiers = new List<ModifierInstance>();
    private GemInstance[] _gems;

    public IReadOnlyList<ModifierInstance> Modifiers => _modifiers;
    public IReadOnlyList<GemInstance> Gems => _gems;

    public int GemSlotCount => Data.gemSlotCount;
    public float Damage => Data.GetDamageAtLevel(RefineLevel);
    public float AttackSpeed => Data.attackSpeed;
    public bool IsMaxRefined => RefineLevel >= 9;

    public WeaponInstance(WeaponData data)
    {
        Data = data;
        RefineLevel = 0;
        _gems = new GemInstance[data.gemSlotCount];
    }

    public void AddModifier(ModifierInstance modifier)
    {
        _modifiers.Add(modifier);
    }

    public bool TryRefine()
    {
        if (IsMaxRefined)
        {
            return false;
        }

        RefineLevel++;
        return true;
    }

    public bool CanApplyGem(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= _gems.Length)
        {
            return false;
        }

        return _gems[slotIndex] == null;
    }

    public bool TryApplyGem(int slotIndex, GemInstance gem)
    {
        if (!CanApplyGem(slotIndex))
        {
            return false;
        }

        _gems[slotIndex] = gem;
        return true;
    }

    public GemInstance RemoveGem(int slotIndex)
    {
        if (slotIndex < 0 || slotIndex >= _gems.Length)
        {
            return null;
        }

        GemInstance gem = _gems[slotIndex];
        _gems[slotIndex] = null;
        return gem;
    }

    public int GetFilledGemSlotCount()
    {
        int count = 0;
        for (int i = 0; i < _gems.Length; i++)
        {
            if (_gems[i] != null)
            {
                count++;
            }
        }
        return count;
    }

    public float GetTotalModifierValue(ModifierType type)
    {
        float total = 0f;

        foreach (ModifierInstance mod in _modifiers)
        {
            if (mod.Type == type)
            {
                total += mod.Value;
            }
        }

        for (int i = 0; i < _gems.Length; i++)
        {
            if (_gems[i] != null && _gems[i].Modifier != null && _gems[i].Modifier.type == type)
            {
                total += _gems[i].Modifier.value;
            }
        }

        return total;
    }
}
