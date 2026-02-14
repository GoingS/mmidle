using UnityEngine;

public abstract class ItemData : ScriptableObject
{
    [Header("Item Info")]
    public string ItemName;
    public Sprite Icon;

    [TextArea]
    public string Description;

    public abstract bool IsStackable { get; }
}
