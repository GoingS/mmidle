using UnityEngine;

[CreateAssetMenu(fileName = "New Gem", menuName = "Midle/Gem")]
public class GemData : ItemData
{
    [Header("Modifier")]
    public ModifierData modifier;

    [Header("Application")]
    [Range(0f, 1f)]
    [Tooltip("Chance to successfully apply this gem to a weapon")]
    public float applicationSuccessChance = 0.8f;

    public override bool IsStackable
    {
        get { return true; }
    }
}
