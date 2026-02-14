using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIInventoryView : UIPanel
{
    public enum FilterType
    {
        All,
        Weapons,
        Gems,
        Refines
    }

    [SerializeField] private UIItemPanel _itemPanel;

    [Header("Filter Buttons")]
    [SerializeField] private Button _filterAllButton;
    [SerializeField] private Button _filterWeaponsButton;
    [SerializeField] private Button _filterGemsButton;
    [SerializeField] private Button _filterRefinesButton;

    [Header("Filter Button Colors")]
    [SerializeField] private Color _activeFilterColor = new Color(0.8f, 0.8f, 0.2f);
    [SerializeField] private Color _inactiveFilterColor = Color.white;

    private Player _player;
    private UIRefinementPanel _refinementPanel;
    private FilterType _currentFilter = FilterType.All;
    private Button[] _filterButtons;

    public FilterType CurrentFilter => _currentFilter;

    public void Initialize(Player player, UIRefinementPanel refinementPanel = null)
    {
        _player = player;
        _refinementPanel = refinementPanel;

        _player.OnInventoryChanged += HandleInventoryChanged;

        _itemPanel.Initialize();
        _itemPanel.OnSlotClicked += HandleSlotClicked;
        _itemPanel.OnSlotRightClicked += HandleSlotRightClicked;

        InitializeFilterButtons();
        RefreshItems();
    }

    private void InitializeFilterButtons()
    {
        _filterButtons = new Button[] { _filterAllButton, _filterWeaponsButton, _filterGemsButton, _filterRefinesButton };
        FilterType[] filterTypes = new FilterType[] { FilterType.All, FilterType.Weapons, FilterType.Gems, FilterType.Refines };

        for (int i = 0; i < _filterButtons.Length; i++)
        {
            if (_filterButtons[i] == null)
            {
                continue;
            }
            FilterType filterType = filterTypes[i];
            _filterButtons[i].onClick.AddListener(() => SetFilter(filterType));
        }

        UpdateFilterButtonVisuals();
    }

    public void SetFilter(FilterType filter)
    {
        if (_currentFilter == filter)
        {
            return;
        }

        _currentFilter = filter;
        UpdateFilterButtonVisuals();
        RefreshItems();
    }

    private void UpdateFilterButtonVisuals()
    {
        FilterType[] filterTypes = new FilterType[] { FilterType.All, FilterType.Weapons, FilterType.Gems, FilterType.Refines };

        for (int i = 0; i < _filterButtons.Length; i++)
        {
            if (_filterButtons[i] == null)
            {
                continue;
            }
            bool isActive = _currentFilter == filterTypes[i];
            ColorBlock colors = _filterButtons[i].colors;
            colors.normalColor = isActive ? _activeFilterColor : _inactiveFilterColor;
            colors.selectedColor = isActive ? _activeFilterColor : _inactiveFilterColor;
            _filterButtons[i].colors = colors;
        }
    }

    private void OnDestroy()
    {
        if (_player != null)
        {
            _player.OnInventoryChanged -= HandleInventoryChanged;
        }

        if (_itemPanel != null)
        {
            _itemPanel.OnSlotClicked -= HandleSlotClicked;
            _itemPanel.OnSlotRightClicked -= HandleSlotRightClicked;
        }

        if (_filterButtons != null)
        {
            for (int i = 0; i < _filterButtons.Length; i++)
            {
                if (_filterButtons[i] != null)
                {
                    _filterButtons[i].onClick.RemoveAllListeners();
                }
            }
        }
    }

    private void HandleInventoryChanged()
    {
        if (!gameObject.activeInHierarchy) return;
        RefreshItems();
    }

    private void HandleSlotClicked(UIItemSlot slot)
    {
        if (slot.Content != null && slot.Content.IsWeapon)
        {
            TryEquipWeapon(slot.Content.weaponInstance);
        }
    }

    private void HandleSlotRightClicked(UIItemSlot slot)
    {
        if (_refinementPanel != null)
        {
            _refinementPanel.HandleItemRightClicked(slot);
        }
    }

    private void TryEquipWeapon(WeaponInstance weapon)
    {
        _player.TryEquipWeapon(weapon);
    }

    public void RefreshItems()
    {
        List<ItemStack> filteredItems = GetFilteredItems();
        _itemPanel.SetItems(filteredItems);
    }

    private List<ItemStack> GetFilteredItems()
    {
        List<ItemStack> items = new List<ItemStack>();

        foreach (ItemStack stack in _player.Inventory)
        {
            switch (_currentFilter)
            {
                case FilterType.All:
                    items.Add(stack);
                    break;
                case FilterType.Weapons:
                    if (stack.IsWeapon)
                    {
                        items.Add(stack);
                    }
                    break;
                case FilterType.Gems:
                    if (stack.item is GemData)
                    {
                        items.Add(stack);
                    }
                    break;
                case FilterType.Refines:
                    if (stack.item is RefineMaterialData)
                    {
                        items.Add(stack);
                    }
                    break;
            }
        }

        return items;
    }
}
