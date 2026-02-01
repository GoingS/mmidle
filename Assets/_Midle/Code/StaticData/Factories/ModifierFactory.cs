using UnityEngine;

public static class ModifierFactory
{
    public static ModifierInstance Create(ModifierData data)
    {
        if (data == null) return null;
        return new ModifierInstance(data);
    }

    public static ModifierInstance CreateWithVariance(ModifierData data, float minMultiplier = 0.8f, float maxMultiplier = 1.2f)
    {
        if (data == null) return null;
        float multiplier = Random.Range(minMultiplier, maxMultiplier);
        float rolledValue = data.value * multiplier;

        return new ModifierInstance(data, rolledValue);
    }
}
