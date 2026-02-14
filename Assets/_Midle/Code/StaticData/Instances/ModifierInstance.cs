using System;

[Serializable]
public class ModifierInstance
{
    public ModifierData Data { get; private set; }
    public float Value { get; private set; }

    public ModifierType Type => Data.type;

    public ModifierInstance(ModifierData data)
    {
        Data = data;
        Value = data.value;
    }

    public ModifierInstance(ModifierData data, float rolledValue)
    {
        Data = data;
        Value = rolledValue;
    }
}
