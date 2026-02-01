using UnityEngine;

[CreateAssetMenu(fileName = "New Refine Material", menuName = "Midle/Refine Material")]
public class RefineMaterialData : ItemData
{
    public override bool IsStackable
    {
        get { return true; }
    }
}
