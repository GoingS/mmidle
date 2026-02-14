# UI & Inventory Unification Design

## Problem

The codebase has two parallel inventory systems: `List<WeaponInstance>` for weapons and `ItemBundle` for items (gems, refine materials). This forces every UI component to handle both paths - dual methods, dual events, dual drag data, type-unsafe `List<object>`, and no way to configure slot behavior. UIItemSlot implements 7 interfaces with no way to disable behaviors per-instance.

## Goals

1. Unify weapons into the ItemStack/ItemBundle system (single inventory)
2. Add configurable behavior flags to UIItemSlot
3. Simplify UIManager with panel tracking and ESC-to-close

## Non-Goals

- Visual polish (hover highlights, drag feedback, animations) - separate follow-up
- Save/load migration - current save is commented out
- New UI features (notifications, confirmation dialogs)

---

## Part 1: ItemStack Unification

### Changes to `ItemStack` (`Assets/_Midle/Code/Utils/ItemStack.cs`)

Add optional WeaponInstance field and helper properties:

```csharp
[Serializable]
public class ItemStack
{
    public ItemData item;
    public int quantity;
    public WeaponInstance weaponInstance;

    public bool IsWeapon => weaponInstance != null;
    public Sprite Icon => IsWeapon ? weaponInstance.Data.Icon : item?.Icon;
    public string DisplayName => IsWeapon ? weaponInstance.Data.ItemName : item?.ItemName;

    public ItemStack(ItemData item, int quantity)
    {
        this.item = item;
        this.quantity = quantity;
    }

    public ItemStack(WeaponInstance weapon)
    {
        this.item = weapon.Data;
        this.quantity = 1;
        this.weaponInstance = weapon;
    }

    public ItemStack Clone()
    {
        ItemStack clone = new ItemStack(item, quantity);
        clone.weaponInstance = weaponInstance;
        return clone;
    }

    public override string ToString()
    {
        if (IsWeapon)
        {
            return $"{weaponInstance.Data.ItemName} +{weaponInstance.RefineLevel}";
        }
        return $"{item?.ItemName ?? "null"} x{quantity}";
    }

    public static implicit operator ItemStack((ItemData item, int qty) tuple)
        => new ItemStack(tuple.item, tuple.qty);
}
```

### Changes to `ItemBundle` (`Assets/_Midle/Code/Utils/ItemBundle.cs`)

Verify that `Add()` does NOT merge stacks when `item.IsStackable == false`. If it does, add a guard:

```csharp
public void Add(ItemStack stack)
{
    if (stack.item.IsStackable)
    {
        // Find existing and merge quantity
        ItemStack existing = Find(stack.item);
        if (existing != null)
        {
            existing.quantity += stack.quantity;
            return;
        }
    }
    // Non-stackable or new item - add as separate entry
    _items.Add(stack.Clone());
}
```

Each weapon gets its own entry in the bundle. Two swords with different modifiers are two separate ItemStacks.

---

## Part 2: Player Simplification

### Changes to `Player` (`Assets/_Midle/Code/Player/Player.cs`)

**Remove:**
- `List<WeaponInstance> _ownedWeapons` field
- `OnWeaponAdded` event
- `OnWeaponRemoved` event
- `AddWeapon(WeaponInstance)` method
- `RemoveWeapon(WeaponInstance)` method

**Keep:**
- `WeaponInstance _equippedWeapon` - equipment state, not inventory
- `OnWeaponChanged` event - equipment change notification
- `CanEquipWeapon()` / `TryEquipWeapon()` / `EquipWeapon()`

**Add computed property:**
```csharp
public IEnumerable<ItemStack> OwnedWeapons =>
    _inventory.Where(stack => stack.IsWeapon);
```

**Modify `AddItem`** to handle weapons:
```csharp
public void AddItem(ItemStack itemStack)
{
    if (itemStack == null || itemStack.item == null)
    {
        return;
    }

    _inventory.Add(itemStack);
    OnItemAdded?.Invoke(itemStack);
    OnInventoryChanged?.Invoke();
    Save();
}
```

Weapons are added via `AddItem(new ItemStack(weaponInstance))`.

**Modify `RemoveItem`** - for weapons, find by WeaponInstance reference:
```csharp
public bool RemoveWeaponItem(WeaponInstance weapon)
{
    foreach (ItemStack stack in _inventory)
    {
        if (stack.weaponInstance == weapon)
        {
            _inventory.Remove(stack);
            if (_equippedWeapon == weapon)
            {
                _equippedWeapon = null;
                OnWeaponChanged?.Invoke(null);
            }
            OnItemRemoved?.Invoke(stack);
            OnInventoryChanged?.Invoke();
            Save();
            return true;
        }
    }
    return false;
}
```

**Modify `CanEquipWeapon`:**
```csharp
public bool CanEquipWeapon(WeaponInstance weapon)
{
    if (weapon == null)
    {
        return false;
    }

    bool owned = false;
    foreach (ItemStack stack in _inventory)
    {
        if (stack.weaponInstance == weapon)
        {
            owned = true;
            break;
        }
    }

    if (!owned)
    {
        return false;
    }

    return _level >= weapon.Data.requiredPlayerLevel;
}
```

---

## Part 3: UIItemSlot Redesign

### Changes to `UIItemSlot` (`Assets/_Midle/Code/UI/UIItemSlot.cs`)

**Replace dual properties with single content:**
```csharp
// Remove: Weapon, ItemStack properties
// Remove: SetWeapon(), SetItem() methods
// Remove: OnWeaponDropped, OnItemDropped events

// Add:
public ItemStack Content { get; private set; }

[Header("Behavior")]
[SerializeField] private bool _allowDrag = true;
[SerializeField] private bool _allowDrop = true;
[SerializeField] private bool _allowClick = true;
[SerializeField] private bool _showTooltip = true;

public event Action<UIItemSlot> OnClicked;
public event Action<ItemStack> OnDropReceived;
```

**Single set method:**
```csharp
public void SetContent(ItemStack stack, bool playShine = false)
{
    Content = stack;
    IsEmpty = stack == null || stack.item == null;

    if (IsEmpty)
    {
        SetEmpty();
        return;
    }

    if (_iconImage != null)
    {
        _iconImage.sprite = stack.Icon;
        _iconImage.color = Color.white;
    }

    if (_quantityText != null)
    {
        if (stack.IsWeapon)
        {
            _quantityText.text = $"+{stack.weaponInstance.RefineLevel}";
            _quantityText.gameObject.SetActive(stack.weaponInstance.RefineLevel > 0);
        }
        else
        {
            _quantityText.text = stack.quantity > 1 ? $"{stack.quantity}x" : "";
            _quantityText.gameObject.SetActive(stack.quantity > 1);
        }
    }

    if (playShine)
    {
        PlayShineAnimation();
    }
}
```

**Guarded interface methods:**
```csharp
public void OnBeginDrag(PointerEventData eventData)
{
    if (!_allowDrag || IsEmpty) return;
    // ...existing drag logic using Content
}

public void OnDrop(PointerEventData eventData)
{
    if (!_allowDrop) return;
    ItemStack draggedContent = UIDragManager.Instance?.DraggedContent;
    if (draggedContent != null)
    {
        OnDropReceived?.Invoke(draggedContent);
    }
}

public void OnPointerClick(PointerEventData eventData)
{
    if (!_allowClick || IsEmpty) return;
    OnClicked?.Invoke(this);
}

public void OnPointerEnter(PointerEventData eventData)
{
    if (!_showTooltip || IsEmpty) return;
    // ...existing tooltip logic using Content
}
```

### Prefab configuration:

| Slot usage | _allowDrag | _allowDrop | _allowClick | _showTooltip |
|---|---|---|---|---|
| Inventory slot | true | false | true | true |
| Equip weapon slot (PlayerStats) | false | true | true | true |
| Refinement weapon slot | false | true | true | true |
| Refinement preview slot | false | false | false | true |

---

## Part 4: Supporting Component Changes

### UIDragManager (`Assets/_Midle/Code/UI/UIDragManager.cs`)

```csharp
// Remove: DraggedWeapon, DraggedItem
// Remove: BeginDrag(Sprite, WeaponInstance)

// Replace with:
public ItemStack DraggedContent { get; private set; }

public void BeginDrag(Sprite icon, ItemStack content)
{
    DraggedContent = content;
    StartDrag(icon);
}

public void EndDrag()
{
    _ghostObject.SetActive(false);
    DraggedContent = null;
    IsDragging = false;
}
```

### UITooltipManager (`Assets/_Midle/Code/UI/UITooltipManager.cs`)

```csharp
// Add public entry point:
public void ShowForContent(ItemStack stack, RectTransform anchor, Vector2 mousePos)
{
    if (stack == null || stack.item == null)
    {
        Hide();
        return;
    }

    if (stack.IsWeapon)
    {
        ShowForWeapon(stack.weaponInstance, anchor, mousePos);
    }
    else
    {
        ShowForItem(stack, anchor, mousePos);
    }
}

// ShowForWeapon and ShowForItem become private (unchanged internally)
```

### UIItemPanel (`Assets/_Midle/Code/Inventory/UIItemPanel.cs`)

```csharp
// Change: List<object> _items -> List<ItemStack> _items

// Remove: SetItems(IReadOnlyList<WeaponInstance>, ItemBundle) overload

// Simplify RefreshDisplay:
private void RefreshDisplay()
{
    for (int i = 0; i < _slots.Length; i++)
    {
        int itemIndex = (_currentPage * SlotsPerPage) + i;
        if (itemIndex < _items.Count)
        {
            _slots[i].SetContent(_items[itemIndex]);
        }
        else
        {
            _slots[i].SetEmpty();
        }
    }
    // ...page button visibility
}
```

### UIInventoryView (`Assets/_Midle/Code/Inventory/UIInventoryView.cs`)

```csharp
// Remove handlers: HandleWeaponAdded, HandleWeaponRemoved, HandleWeaponChanged
// Keep only: HandleInventoryChanged -> RefreshItems()

// Remove subscriptions to: OnWeaponAdded, OnWeaponRemoved, OnWeaponChanged

// Simplify GetFilteredItems:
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
                if (stack.IsWeapon) items.Add(stack);
                break;
            case FilterType.Gems:
                if (stack.item is GemData) items.Add(stack);
                break;
            case FilterType.Refines:
                if (stack.item is RefineMaterialData) items.Add(stack);
                break;
        }
    }
    return items;
}
```

### UIRefinementPanel (`Assets/_Midle/Code/Refinement/UIRefinementPanel.cs`)

- `HandleWeaponDropped(WeaponInstance)` -> `HandleDropReceived(ItemStack stack)` with `if (!stack.IsWeapon) return;`
- `_weaponSlot.SetWeapon(weapon)` -> `_weaponSlot.SetContent(new ItemStack(weapon))`
- Preview slot: `_previewSlot.SetContent(new ItemStack(preview))`

### UIPlayerStats (`Assets/_Midle/Code/Player/UIPlayerStats.cs`)

- `HandleWeaponDropped(WeaponInstance)` -> `HandleDropReceived(ItemStack stack)` with `if (!stack.IsWeapon) return;`
- `_weaponSlot.SetWeapon(weapon)` -> `_weaponSlot.SetContent(weapon != null ? new ItemStack(weapon) : null)`

### RefinementSubsystem (`Assets/_Midle/Code/Refinement/RefinementSubsystem.cs`)

- `_player.RemoveWeapon(weapon)` -> `_player.RemoveWeaponItem(weapon)`
- Everything else stays the same (operates on WeaponInstance)

### DropSubsystem (`Assets/_Midle/Code/Inventory/DropSubsystem.cs`)

- Callers that do `player.AddWeapon(weapon)` -> `player.AddItem(new ItemStack(weapon))`

---

## Part 5: UIManager Panel Management

### Changes to `UIManager` (`Assets/_Midle/Code/UI/UIManager.cs`)

```csharp
public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private UIInventoryView _inventoryView;
    [Header("Buttons")]
    [SerializeField] private Button _refinementButton;

    private UIRefinementPanel _refinementPanel;
    private List<UIPanel> _openPanels = new List<UIPanel>();

    public UIInventoryView InventoryView => _inventoryView;
    public UIRefinementPanel RefinementPanel => _refinementPanel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void Initialize(UIRefinementPanel refinementPanel, UIInventoryView inventoryView)
    {
        _refinementPanel = refinementPanel;
        _inventoryView = inventoryView;

        if (_refinementButton != null)
        {
            _refinementButton.onClick.AddListener(() => TogglePanel(_refinementPanel));
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && _openPanels.Count > 0)
        {
            CloseTopPanel();
        }
    }

    public void OpenPanel(UIPanel panel)
    {
        if (panel == null || panel.IsOpen) return;
        panel.Open();
        _openPanels.Add(panel);
    }

    public void ClosePanel(UIPanel panel)
    {
        if (panel == null || !panel.IsOpen) return;
        panel.Close();
        _openPanels.Remove(panel);
    }

    public void TogglePanel(UIPanel panel)
    {
        if (panel == null) return;
        if (panel.IsOpen)
        {
            ClosePanel(panel);
        }
        else
        {
            OpenPanel(panel);
        }
    }

    public void CloseTopPanel()
    {
        if (_openPanels.Count == 0) return;
        UIPanel top = _openPanels[_openPanels.Count - 1];
        ClosePanel(top);
    }

    public void CloseAllPanels()
    {
        for (int i = _openPanels.Count - 1; i >= 0; i--)
        {
            _openPanels[i].Close();
        }
        _openPanels.Clear();
    }

    private void OnDestroy()
    {
        if (_refinementButton != null)
        {
            _refinementButton.onClick.RemoveAllListeners();
        }
    }
}
```

---

## Files Changed Summary

| File | Change Type |
|---|---|
| `Code/Utils/ItemStack.cs` | Modified - add WeaponInstance field, helpers |
| `Code/Utils/ItemBundle.cs` | Verify/fix non-stackable handling |
| `Code/Player/Player.cs` | Modified - remove weapon list, simplify events |
| `Code/UI/UIItemSlot.cs` | Modified - single content, behavior flags |
| `Code/UI/UIDragManager.cs` | Modified - single drag content |
| `Code/UI/UITooltipManager.cs` | Modified - add ShowForContent entry |
| `Code/UI/UIManager.cs` | Modified - panel tracking, ESC support |
| `Code/Inventory/UIItemPanel.cs` | Modified - List<ItemStack> replaces List<object> |
| `Code/Inventory/UIInventoryView.cs` | Modified - remove weapon event handlers |
| `Code/Refinement/UIRefinementPanel.cs` | Modified - use SetContent/OnDropReceived |
| `Code/Player/UIPlayerStats.cs` | Modified - use SetContent/OnDropReceived |
| `Code/Refinement/RefinementSubsystem.cs` | Modified - use RemoveWeaponItem |
| `Code/Inventory/DropSubsystem.cs` | Modified - use AddItem for weapons |

## Implementation Order

1. ItemStack + ItemBundle changes (foundation)
2. Player simplification (data layer)
3. UIItemSlot redesign (core UI component)
4. UIDragManager + UITooltipManager (supporting UI)
5. UIItemPanel + UIInventoryView (consuming UI)
6. UIRefinementPanel + UIPlayerStats (feature UI)
7. UIManager panel management (orchestration)
8. DropSubsystem + RefinementSubsystem (subsystem callers)

Each step should compile before moving to the next.
