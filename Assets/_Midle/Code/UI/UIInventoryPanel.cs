using UnityEngine;
using UnityEngine.UI;

public class UIInventoryPanel : UIPanel
{
    [Header("Grid Settings")]
    [SerializeField] private Vector2Int _gridSize = new Vector2Int(4, 4);

    [Header("References")]
    [SerializeField] private Transform _container;
    [SerializeField] private GameObject _slotPrefab;

    [Header("Data")]
    [SerializeField] private ItemBundle _items = new ItemBundle();

    private Image[] _slotIcons;
    private int _currentPage;

    public int CurrentPage => _currentPage;
    public int TotalPages => Mathf.Max(1, Mathf.CeilToInt((float)_items.Count / SlotsPerPage));
    public int SlotsPerPage => _gridSize.x * _gridSize.y;

    private void Awake()
    {
        ClearContainer();
        CreateSlots();
    }

    public override void Open()
    {
        base.Open();
        RefreshInventory();
    }

    private void ClearContainer()
    {
        for (int i = _container.childCount - 1; i >= 0; i--)
        {
            Destroy(_container.GetChild(i).gameObject);
        }
    }

    private void CreateSlots()
    {
        int totalSlots = _gridSize.x * _gridSize.y;
        _slotIcons = new Image[totalSlots];

        for (int i = 0; i < totalSlots; i++)
        {
            GameObject slot = Instantiate(_slotPrefab, _container);
            _slotIcons[i] = slot.GetComponent<Image>();
        }
    }

    public void SetItems(ItemBundle items)
    {
        _items = items;
        _currentPage = 0;
        RefreshInventory();
    }

    public void NextPage()
    {
        if (_currentPage < TotalPages - 1)
        {
            _currentPage++;
            RefreshInventory();
        }
    }

    public void PreviousPage()
    {
        if (_currentPage > 0)
        {
            _currentPage--;
            RefreshInventory();
        }
    }

    public void GoToPage(int page)
    {
        _currentPage = Mathf.Clamp(page, 0, TotalPages - 1);
        RefreshInventory();
    }

    public void RefreshInventory()
    {
        if (_slotIcons == null)
        {
            return;
        }

        int startIndex = _currentPage * SlotsPerPage;

        for (int i = 0; i < SlotsPerPage; i++)
        {
            int itemIndex = startIndex + i;

            if (itemIndex < _items.Count)
            {
                ItemStack stack = _items[itemIndex];
                _slotIcons[i].sprite = stack.item.Icon;
                _slotIcons[i].color = Color.white;
            }
            else
            {
                _slotIcons[i].sprite = null;
                _slotIcons[i].color = Color.clear;
            }
        }
    }
}
