using UnityEngine;

public static class WeaponFactory
{
    public static WeaponInstance Create(WeaponData data)
    {
        if (data == null) return null;
        return new WeaponInstance(data);
    }

    public static WeaponInstance CreatePreview(WeaponInstance source, int targetLevel)
    {
        if (source == null || source.Data == null) return null;

        WeaponInstance preview = new WeaponInstance(source.Data);

        for (int i = 0; i < targetLevel && !preview.IsMaxRefined; i++)
        {
            preview.TryRefine();
        }

        foreach (ModifierInstance mod in source.Modifiers)
        {
            preview.AddModifier(mod);
        }

        return preview;
    }

    public static WeaponInstance CreateWithRandomModifiers(WeaponData data, ModifierData[] possibleModifiers, int modifierCount)
    {
        if (data == null) return null;
        WeaponInstance weapon = new WeaponInstance(data);

        if (possibleModifiers == null || possibleModifiers.Length == 0 || modifierCount <= 0)
        {
            return weapon;
        }

        for (int i = 0; i < modifierCount; i++)
        {
            int randomIndex = Random.Range(0, possibleModifiers.Length);
            ModifierData modData = possibleModifiers[randomIndex];

            if (modData != null)
            {
                ModifierInstance modifier = ModifierFactory.CreateWithVariance(modData);
                weapon.AddModifier(modifier);
            }
        }

        return weapon;
    }

    public static WeaponInstance CreateWithModifiers(WeaponData data, ModifierData[] modifiers)
    {
        if (data == null) return null;

        WeaponInstance weapon = new WeaponInstance(data);

        if (modifiers == null)
        {
            return weapon;
        }

        for (int i = 0; i < modifiers.Length; i++)
        {
            if (modifiers[i] != null)
            {
                ModifierInstance modifier = ModifierFactory.Create(modifiers[i]);
                weapon.AddModifier(modifier);
            }
        }

        return weapon;
    }

    public static WeaponInstance Clone(WeaponInstance source)
    {
        if (source == null || source.Data == null) return null;

        WeaponInstance clone = new WeaponInstance(source.Data);

        // Clone refine level
        for (int i = 0; i < source.RefineLevel && !clone.IsMaxRefined; i++)
        {
            clone.TryRefine();
        }

        // Clone modifiers
        foreach (ModifierInstance mod in source.Modifiers)
        {
            ModifierInstance modClone = new ModifierInstance(mod.Data, mod.Value);
            clone.AddModifier(modClone);
        }

        // Clone gems
        for (int i = 0; i < source.GemSlotCount; i++)
        {
            if (source.Gems[i] != null)
            {
                GemInstance gemClone = new GemInstance(source.Gems[i].Data);
                clone.TryApplyGem(i, gemClone);
            }
        }

        return clone;
    }
}
