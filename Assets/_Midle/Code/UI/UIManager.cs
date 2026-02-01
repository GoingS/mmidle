using UnityEngine;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [Header("Panels")]
    [SerializeField] private UIItemPanel _inventoryPanel;

    public UIItemPanel InventoryPanel => _inventoryPanel;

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
        _inventoryPanel?.Close();
    }
}
