using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIInventoryView : MonoBehaviour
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
    private FilterType _currentFilter = FilterType.All;

    public FilterType CurrentFilter => _currentFilter;

    public void Initialize(Player player)
    {
        _player = player;

        _player.OnInventoryChanged += HandleInventoryChanged;
        _player.OnWeaponAdded += HandleWeaponAdded;
        _player.OnWeaponRemoved += HandleWeaponRemoved;
        _player.OnWeaponChanged += HandleWeaponChanged;

        _itemPanel.Initialize();
        _itemPanel.OnSlotClicked += HandleSlotClicked;

        InitializeFilterButtons();
        RefreshItems();
    }

    private void InitializeFilterButtons()
    {
        if (_filterAllButton != null)
        {
            _filterAllButton.onClick.AddListener(() => SetFilter(FilterType.All));
        }
        if (_filterWeaponsButton != null)
        {
            _filterWeaponsButton.onClick.AddListener(() => SetFilter(FilterType.Weapons));
        }
        if (_filterGemsButton != null)
        {
            _filterGemsButton.onClick.AddListener(() => SetFilter(FilterType.Gems));
        }
        if (_filterRefinesButton != null)
        {
            _filterRefinesButton.onClick.AddListener(() => SetFilter(FilterType.Refines));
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
        SetButtonColor(_filterAllButton, _currentFilter == FilterType.All);
        SetButtonColor(_filterWeaponsButton, _currentFilter == FilterType.Weapons);
        SetButtonColor(_filterGemsButton, _currentFilter == FilterType.Gems);
        SetButtonColor(_filterRefinesButton, _currentFilter == FilterType.Refines);
    }

    private void SetButtonColor(Button button, bool isActive)
    {
        if (button == null)
        {
            return;
        }

        ColorBlock colors = button.colors;
        colors.normalColor = isActive ? _activeFilterColor : _inactiveFilterColor;
        colors.selectedColor = isActive ? _activeFilterColor : _inactiveFilterColor;
        button.colors = colors;
    }

    private void OnDestroy()
    {
        if (_player != null)
        {
            _player.OnInventoryChanged -= HandleInventoryChanged;
            _player.OnWeaponAdded -= HandleWeaponAdded;
            _player.OnWeaponRemoved -= HandleWeaponRemoved;
            _player.OnWeaponChanged -= HandleWeaponChanged;
        }

        if (_itemPanel != null)
        {
            _itemPanel.OnSlotClicked -= HandleSlotClicked;
        }

        if (_filterAllButton != null)
        {
            _filterAllButton.onClick.RemoveAllListeners();
        }
        if (_filterWeaponsButton != null)
        {
            _filterWeaponsButton.onClick.RemoveAllListeners();
        }
        if (_filterGemsButton != null)
        {
            _filterGemsButton.onClick.RemoveAllListeners();
        }
        if (_filterRefinesButton != null)
        {
            _filterRefinesButton.onClick.RemoveAllListeners();
        }
    }

    private void HandleInventoryChanged()
    {
        RefreshItems();
    }

    private void HandleWeaponAdded(WeaponInstance weapon)
    {
        RefreshItems();
    }

    private void HandleWeaponRemoved(WeaponInstance weapon)
    {
        RefreshItems();
    }

    private void HandleWeaponChanged(WeaponInstance weapon)
    {
        RefreshItems();
    }

    private void HandleSlotClicked(UIItemSlot slot)
    {
        if (slot.Weapon != null)
        {
            TryEquipWeapon(slot.Weapon);
        }
    }

    private void TryEquipWeapon(WeaponInstance weapon)
    {
        if (_player.CanEquipWeapon(weapon))
        {
            _player.TryEquipWeapon(weapon);
        }
        else
        {
            Debug.Log($"[UIInventoryView] Cannot equip {weapon.Data.ItemName} - requires level {weapon.Data.requiredPlayerLevel}");
        }
    }

    public void RefreshItems()
    {
        List<object> filteredItems = GetFilteredItems();
        _itemPanel.SetItems(filteredItems);
    }

    private List<object> GetFilteredItems()
    {
        List<object> items = new List<object>();

        switch (_currentFilter)
        {
            case FilterType.All:
                foreach (WeaponInstance weapon in _player.OwnedWeapons)
                {
                    items.Add(weapon);
                }
                foreach (ItemStack stack in _player.Inventory)
                {
                    items.Add(stack);
                }
                break;

            case FilterType.Weapons:
                foreach (WeaponInstance weapon in _player.OwnedWeapons)
                {
                    items.Add(weapon);
                }
                break;

            case FilterType.Gems:
                foreach (ItemStack stack in _player.Inventory)
                {
                    if (stack.item is GemData)
                    {
                        items.Add(stack);
                    }
                }
                break;

            case FilterType.Refines:
                foreach (ItemStack stack in _player.Inventory)
                {
                    if (stack.item is RefineMaterialData)
                    {
                        items.Add(stack);
                    }
                }
                break;
        }

        return items;
    }
}
