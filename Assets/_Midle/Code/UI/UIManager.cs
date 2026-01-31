using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    [SerializeField] private UIInventoryPanel inventoryPanel;
    [SerializeField] private UIPlayerHUD playerHUD;

    public UIInventoryPanel Inventory => inventoryPanel;
    public UIPlayerHUD PlayerHUD => playerHUD;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void CloseAllPanels()
    {
        inventoryPanel?.Close();
    }
}
