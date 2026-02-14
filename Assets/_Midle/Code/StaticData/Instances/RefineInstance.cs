using System;

[Serializable]
public class RefineInstance
{
    public RefineMaterialData Data { get; private set; }

    public RefineInstance(RefineMaterialData data)
    {
        Data = data;
    }
}
