using UnityEngine;

public class UIInventoryPanel : UIPanel
{
    [Header("References")]
    [SerializeField] private Transform itemContainer;

    public override void Open()
    {
        base.Open();
        RefreshInventory();
    }

    public void RefreshInventory()
    {
        // TODO: Populate inventory items
    }
}
