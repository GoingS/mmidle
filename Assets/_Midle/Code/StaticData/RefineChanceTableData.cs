using UnityEngine;

[CreateAssetMenu(fileName = "New Refine Chance Table", menuName = "Midle/Refine Chance Table")]
public class RefineChanceTableData : ScriptableObject
{
    [Header("Success Chances Per Level")]
    [Tooltip("Index 0 = chance for +0 to +1, Index 8 = chance for +8 to +9")]
    [Range(0f, 1f)]
    public float[] successChances = new float[9]
    {
        0.95f, // +0 to +1
        0.90f, // +1 to +2
        0.80f, // +2 to +3
        0.70f, // +3 to +4
        0.60f, // +4 to +5
        0.45f, // +5 to +6
        0.30f, // +6 to +7
        0.20f, // +7 to +8
        0.10f  // +8 to +9
    };

    public float GetSuccessChance(int currentLevel)
    {
        if (currentLevel < 0 || currentLevel >= successChances.Length)
        {
            return 0f;
        }
        return successChances[currentLevel];
    }
}
