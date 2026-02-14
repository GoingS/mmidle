using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIItemPanel : UIPanel
{
    [Header("Grid Settings")]
    [SerializeField] private Vector2Int _gridSize = new Vector2Int(4, 4);

    [Header("References")]
    [SerializeField] private GameObject _slotPrefab;
    [SerializeField] private Button _previousPageButton;
    [SerializeField] private Button _nextPageButton;

    private UIItemSlot[] _slots;
    private List<ItemStack> _items = new List<ItemStack>();
    private int _currentPage;

    public event Action<UIItemSlot> OnSlotClicked;
    public event Action<UIItemSlot> OnSlotRightClicked;

    public int CurrentPage => _currentPage;
    public int TotalPages => Mathf.Max(1, Mathf.CeilToInt((float)_items.Count / SlotsPerPage));
    public int SlotsPerPage => _gridSize.x * _gridSize.y;

    public void Initialize()
    {
        base.Initialize();

        _nextPageButton.onClick.AddListener(NextPage);
        _previousPageButton.onClick.AddListener(PreviousPage);

        ClearContainer();
        CreateSlots();
    }

    private void OnDestroy()
    {
        _nextPageButton.onClick.RemoveListener(NextPage);
        _previousPageButton.onClick.RemoveListener(PreviousPage);

        if (_slots != null)
        {
            foreach (UIItemSlot slot in _slots)
            {
                if (slot != null)
                {
                    slot.OnClicked -= HandleSlotClicked;
                    slot.OnRightClicked -= HandleSlotRightClicked;
                }
            }
        }
    }

    private void CreateSlots()
    {
        int totalSlots = _gridSize.x * _gridSize.y;
        _slots = new UIItemSlot[totalSlots];

        for (int i = 0; i < totalSlots; i++)
        {
            GameObject slotObject = Instantiate(_slotPrefab, _contentContainer);
            _slots[i] = slotObject.GetComponent<UIItemSlot>();
            _slots[i].OnClicked += HandleSlotClicked;
            _slots[i].OnRightClicked += HandleSlotRightClicked;
        }
    }

    private void HandleSlotClicked(UIItemSlot slot)
    {
        OnSlotClicked?.Invoke(slot);
    }

    private void HandleSlotRightClicked(UIItemSlot slot)
    {
        OnSlotRightClicked?.Invoke(slot);
    }

    public void SetItems(List<ItemStack> items)
    {
        _items = items ?? new List<ItemStack>();
        _currentPage = Mathf.Clamp(_currentPage, 0, Mathf.Max(0, TotalPages - 1));
        RefreshDisplay();
    }

    public void NextPage()
    {
        if (_currentPage < TotalPages - 1)
        {
            _currentPage++;
            RefreshDisplay();
        }
    }

    public void PreviousPage()
    {
        if (_currentPage > 0)
        {
            _currentPage--;
            RefreshDisplay();
        }
    }

    public override void Open()
    {
        base.Open();
        RefreshDisplay();
    }

    private void RefreshDisplay()
    {
        if (_slots == null || _slots.Length == 0)
        {
            return;
        }

        int startIndex = _currentPage * SlotsPerPage;

        for (int i = 0; i < _slots.Length; i++)
        {
            int itemIndex = startIndex + i;

            if (itemIndex < _items.Count)
            {
                _slots[i].SetContent(_items[itemIndex]);
            }
            else
            {
                _slots[i].SetEmpty();
            }
        }

        _previousPageButton.gameObject.SetActive(_currentPage > 0);
        _nextPageButton.gameObject.SetActive(_currentPage < TotalPages - 1);
    }
}
