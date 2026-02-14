using System;

[Serializable]
public class GemInstance
{
    public GemData Data { get; private set; }

    public ModifierData Modifier => Data.modifier;
    public float ApplicationChance => Data.applicationSuccessChance;

    public GemInstance(GemData data)
    {
        Data = data;
    }
}
