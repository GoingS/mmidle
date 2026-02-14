using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class Player
{
    private int _gold = 0;
    private int _maxHp = 100;
    private int _currentHp = 100;
    public int _currentXP = 0;
    private WeaponInstance _equippedWeapon;
    private ItemBundle _inventory = new ItemBundle();
    private RegionProgressionSubsystem _regionProgression;

    private const string SAVE_KEY = "PlayerSaveData";

    public int Level;
    public int Gold => _gold;
    public int MaxHp => _maxHp;
    public int CurrentHp => _currentHp;
    public bool IsDead => _currentHp <= 0;
    public WeaponInstance EquippedWeapon => _equippedWeapon;
    public ItemBundle Inventory => _inventory;

    public XPProgressionSO progressionSO;

    public IEnumerable<ItemStack> OwnedWeapons =>
        _inventory.Where(stack => stack.IsWeapon);

    public event Action<WeaponInstance> OnWeaponChanged;
    public event Action<int> OnGoldChanged;
    public event Action<int, int> OnHpChanged; // currentHp, maxHp
    public event Action<ItemStack> OnItemAdded;
    public event Action<ItemStack> OnItemRemoved;
    public event Action OnInventoryChanged;
    public event Action OnPlayerDied;
    public event Action OnGainXP;
    public event Action OnGainLevel;

    public void Initialize(StartingInfoData startingInfoData, RegionProgressionSubsystem regionProgression)
    {
        _regionProgression = regionProgression;

        _maxHp = startingInfoData.PlayerMaxHp;
        _currentHp = _maxHp;

        _equippedWeapon = WeaponFactory.Create(startingInfoData.EquippedWeapon);
        _inventory += startingInfoData.StartingItems;
        _gold += startingInfoData.StartingGold;
        progressionSO = startingInfoData.xpProgression;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || IsDead) return;

        _currentHp -= damage;
        if (_currentHp < 0) _currentHp = 0;

        OnHpChanged?.Invoke(_currentHp, _maxHp);

        if (IsDead)
        {
            OnPlayerDied?.Invoke();
        }
    }

    public void Heal(int amount)
    {
        if (amount <= 0) return;

        _currentHp += amount;
        if (_currentHp > _maxHp) _currentHp = _maxHp;

        OnHpChanged?.Invoke(_currentHp, _maxHp);
    }

    public void GainXP(int amount)
    {
        _currentXP += amount;
        if (_currentXP >= progressionSO.xpRequired[Level])
        {
            _currentXP -= progressionSO.xpRequired[Level];
            LevelUp();


            GainXP(0);
        }
        OnGainXP?.Invoke();
    }

    public void LevelUp()
    {
        Level += 1;
        _maxHp += 5;
        OnGainLevel?.Invoke();
    }

    public void ResetHp()
    {
        _currentHp = _maxHp;
        OnHpChanged?.Invoke(_currentHp, _maxHp);
    }

    public bool CanEquipWeapon(WeaponInstance weapon)
    {
        if (weapon == null)
        {
            return false;
        }

        // Check if player has at least one weapon with this data and level
        ItemStack weaponStack = _inventory.FindWeaponByDataAndLevel(
            weapon.Data,
            weapon.RefineLevel
        );
        
        if (weaponStack == null)
        {
            return false;
        }

        return Level >= weapon.Data.requiredPlayerLevel;
    }

    public bool TryEquipWeapon(WeaponInstance weapon)
    {
        if (!CanEquipWeapon(weapon))
        {
            return false;
        }

        EquipWeapon(weapon);
        return true;
    }

    public void EquipWeapon(WeaponInstance weapon)
    {
        if (weapon != null && !_inventory.ContainsWeapon(weapon))
        {
            Debug.LogWarning("[Player] Cannot equip weapon that is not owned.");
            return;
        }

        WeaponInstance previousWeapon = _equippedWeapon;
        WeaponInstance weaponToEquip = weapon;

        if (weapon != null)
        {
            // Find the stack containing this weapon
            ItemStack stack = _inventory.FindByWeapon(weapon);
            
            if (stack != null && stack.quantity > 1)
            {
                // If weapon is in a stack, clone it and decrement the stack
                weaponToEquip = WeaponFactory.Clone(weapon);
                stack.quantity--;
            }
            else
            {
                // Single weapon - remove from inventory
                _inventory.RemoveByWeapon(weapon);
            }
        }

        if (previousWeapon != null)
        {
            _inventory.Add(new ItemStack(previousWeapon));
        }

        _equippedWeapon = weaponToEquip;
        OnWeaponChanged?.Invoke(weaponToEquip);
        OnInventoryChanged?.Invoke();
        Save();
    }

    public void AddWeapon(WeaponInstance weapon)
    {
        if (weapon == null)
        {
            return;
        }

        ItemStack stack = new ItemStack(weapon);
        _inventory.Add(stack);
        OnItemAdded?.Invoke(stack);
        OnInventoryChanged?.Invoke();
        Save();
    }

    public void RemoveWeapon(WeaponInstance weapon)
    {
        if (weapon == null)
        {
            return;
        }

        ItemStack removedStack;

        if (_equippedWeapon == weapon)
        {
            removedStack = new ItemStack(weapon);
            _equippedWeapon = null;
            OnWeaponChanged?.Invoke(null);
        }
        else
        {
            removedStack = _inventory.FindByWeapon(weapon);
            if (removedStack == null)
            {
                return;
            }
            _inventory.RemoveByWeapon(weapon);
        }

        OnItemRemoved?.Invoke(removedStack);
        OnInventoryChanged?.Invoke();
        Save();
    }

    public void AddGold(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        _gold += amount;
        OnGoldChanged?.Invoke(_gold);
        Save();
    }

    public bool SpendGold(int amount)
    {
        if (amount <= 0 || amount > _gold)
        {
            return false;
        }

        _gold -= amount;
        OnGoldChanged?.Invoke(_gold);
        Save();
        return true;
    }

    public bool CanAfford(int amount)
    {
        return _gold >= amount;
    }

    public void AddItem(ItemStack itemStack)
    {
        if (itemStack == null || itemStack.item == null || itemStack.quantity <= 0)
        {
            return;
        }

        _inventory.Add(itemStack);
        OnItemAdded?.Invoke(itemStack);
        OnInventoryChanged?.Invoke();
        Save();
    }

    public void AddItem(ItemData item, int quantity = 1)
    {
        AddItem(new ItemStack(item, quantity));
    }

    public void AddItems(ItemBundle items)
    {
        if (items == null || items.IsEmpty)
        {
            return;
        }

        foreach (ItemStack itemStack in items)
        {
            _inventory.Add(itemStack);
            OnItemAdded?.Invoke(itemStack);
        }
        OnInventoryChanged?.Invoke();
        Save();
    }

    public bool RemoveItem(ItemStack itemStack)
    {
        if (itemStack == null || itemStack.item == null || itemStack.quantity <= 0)
        {
            return false;
        }

        if (!_inventory.Contains(itemStack))
        {
            return false;
        }

        _inventory.Remove(itemStack);
        OnItemRemoved?.Invoke(itemStack);
        OnInventoryChanged?.Invoke();
        Save();
        return true;
    }

    public bool RemoveItem(ItemData item, int quantity = 1)
    {
        return RemoveItem(new ItemStack(item, quantity));
    }

    public bool RemoveItems(ItemBundle items)
    {
        if (items == null || items.IsEmpty)
        {
            return true;
        }

        if (!_inventory.Contains(items))
        {
            return false;
        }

        foreach (ItemStack itemStack in items)
        {
            _inventory.Remove(itemStack);
            OnItemRemoved?.Invoke(itemStack);
        }
        OnInventoryChanged?.Invoke();
        Save();
        return true;
    }

    public bool HasItem(ItemData item, int quantity = 1)
    {
        return _inventory.Contains(item, quantity);
    }

    public bool HasItems(ItemBundle items)
    {
        return _inventory.Contains(items);
    }

    public int GetItemQuantity(ItemData item)
    {
        return _inventory.GetQuantity(item);
    }

    public PlayerSaveData ToSaveData()
    {
        List<ItemStack> weaponStacks = _inventory.Where(s => s.IsWeapon).ToList();
        int totalWeapons = weaponStacks.Count + (_equippedWeapon != null ? 1 : 0);
        int equippedIndex = -1;

        PlayerSaveData saveData = new PlayerSaveData
        {
            Gold = _gold,
            OwnedWeapons = new WeaponInstanceSaveData[totalWeapons]
        };

        int index = 0;

        if (_equippedWeapon != null)
        {
            saveData.OwnedWeapons[0] = WeaponInstanceToSaveData(_equippedWeapon);
            equippedIndex = 0;
            index = 1;
        }

        for (int i = 0; i < weaponStacks.Count; i++)
        {
            saveData.OwnedWeapons[index] = WeaponInstanceToSaveData(weaponStacks[i].weaponInstance);
            index++;
        }

        saveData.EquippedWeaponIndex = equippedIndex;
        return saveData;
    }

    public void LoadFromSaveData(PlayerSaveData saveData, Func<string, WeaponData> weaponResolver, Func<string, ModifierData> modifierResolver, Func<string, GemData> gemResolver)
    {
        if (saveData == null)
        {
            return;
        }

        _gold = Mathf.Max(0, saveData.Gold);

        // Remove existing weapons from inventory
        List<ItemStack> existingWeapons = _inventory.Where(s => s.IsWeapon).ToList();
        foreach (ItemStack weaponStack in existingWeapons)
        {
            _inventory.RemoveByWeapon(weaponStack.weaponInstance);
        }
        _equippedWeapon = null;

        List<WeaponInstance> loadedWeapons = new List<WeaponInstance>();

        if (saveData.OwnedWeapons != null)
        {
            for (int i = 0; i < saveData.OwnedWeapons.Length; i++)
            {
                WeaponInstance weapon = WeaponInstanceFromSaveData(saveData.OwnedWeapons[i], weaponResolver, modifierResolver, gemResolver);
                if (weapon != null)
                {
                    _inventory.Add(new ItemStack(weapon));
                    loadedWeapons.Add(weapon);
                }
            }
        }

        if (saveData.EquippedWeaponIndex >= 0 && saveData.EquippedWeaponIndex < loadedWeapons.Count)
        {
            _equippedWeapon = loadedWeapons[saveData.EquippedWeaponIndex];
            _inventory.RemoveByWeapon(_equippedWeapon);
        }
    }

    private WeaponInstanceSaveData WeaponInstanceToSaveData(WeaponInstance weapon)
    {
        WeaponInstanceSaveData saveData = new WeaponInstanceSaveData
        {
            WeaponDataName = weapon.Data.name,
            RefineLevel = weapon.RefineLevel,
            Modifiers = new ModifierSaveData[weapon.Modifiers.Count],
            GemNames = new string[weapon.GemSlotCount]
        };

        for (int i = 0; i < weapon.Modifiers.Count; i++)
        {
            saveData.Modifiers[i] = new ModifierSaveData
            {
                ModifierDataName = weapon.Modifiers[i].Data.name,
                Value = weapon.Modifiers[i].Value
            };
        }

        for (int i = 0; i < weapon.GemSlotCount; i++)
        {
            if (weapon.Gems[i] != null)
            {
                saveData.GemNames[i] = weapon.Gems[i].Data.name;
            }
            else
            {
                saveData.GemNames[i] = "";
            }
        }

        return saveData;
    }

    private WeaponInstance WeaponInstanceFromSaveData(WeaponInstanceSaveData saveData, Func<string, WeaponData> weaponResolver, Func<string, ModifierData> modifierResolver, Func<string, GemData> gemResolver)
    {
        if (saveData == null || string.IsNullOrEmpty(saveData.WeaponDataName))
        {
            return null;
        }

        WeaponData weaponData = weaponResolver(saveData.WeaponDataName);
        if (weaponData == null)
        {
            Debug.LogWarning($"[Player] Could not find weapon data: {saveData.WeaponDataName}");
            return null;
        }

        WeaponInstance weapon = new WeaponInstance(weaponData);

        for (int i = 0; i < saveData.RefineLevel; i++)
        {
            weapon.TryRefine();
        }

        if (saveData.Modifiers != null)
        {
            for (int i = 0; i < saveData.Modifiers.Length; i++)
            {
                ModifierSaveData modSave = saveData.Modifiers[i];
                if (modSave != null && !string.IsNullOrEmpty(modSave.ModifierDataName))
                {
                    ModifierData modData = modifierResolver(modSave.ModifierDataName);
                    if (modData != null)
                    {
                        ModifierInstance modifier = new ModifierInstance(modData, modSave.Value);
                        weapon.AddModifier(modifier);
                    }
                }
            }
        }

        if (saveData.GemNames != null && gemResolver != null)
        {
            for (int i = 0; i < saveData.GemNames.Length && i < weapon.GemSlotCount; i++)
            {
                if (!string.IsNullOrEmpty(saveData.GemNames[i]))
                {
                    GemData gemData = gemResolver(saveData.GemNames[i]);
                    if (gemData != null)
                    {
                        GemInstance gem = new GemInstance(gemData);
                        weapon.TryApplyGem(i, gem);
                    }
                }
            }
        }

        return weapon;
    }

    private void Save()
    {
        PlayerSaveData saveData = ToSaveData();
        string json = JsonUtility.ToJson(saveData);
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();
    }

    private bool Load()
    {
        if (!PlayerPrefs.HasKey(SAVE_KEY))
        {
            return false;
        }

        string json = PlayerPrefs.GetString(SAVE_KEY);
        PlayerSaveData saveData = JsonUtility.FromJson<PlayerSaveData>(json);

        if (saveData == null)
        {
            return false;
        }

        _gold = Mathf.Max(0, saveData.Gold);
        return true;
        // Note: Weapons are loaded separately via LoadFromSaveData when resources are available
    }
}
