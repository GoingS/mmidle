using UnityEngine;

[CreateAssetMenu(fileName = "New Modifier", menuName = "Midle/Modifier")]
public class ModifierData : ScriptableObject
{
    [Header("Modifier Settings")]
    public ModifierType type;
    public float value;

    [TextArea]
    public string description;
}
