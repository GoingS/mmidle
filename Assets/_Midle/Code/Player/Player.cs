using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

[Serializable]
public class Player
{
    private int _level = 1;
    private int _currentXp = 0;
    private int _gold = 0;
    private WeaponInstance _equippedWeapon;
    private List<WeaponInstance> _ownedWeapons = new List<WeaponInstance>();
    private ItemBundle _inventory = new ItemBundle();

    private const string SAVE_KEY = "PlayerSaveData";

    public int Level => _level;
    public int CurrentXp => _currentXp;
    public int Gold => _gold;
    public WeaponInstance EquippedWeapon => _equippedWeapon;
    public IReadOnlyList<WeaponInstance> OwnedWeapons => _ownedWeapons;
    public ItemBundle Inventory => _inventory;

    public event Action<int> OnLevelUp;
    public event Action<int> OnXpGained;
    public event Action<WeaponInstance> OnWeaponChanged;
    public event Action<WeaponInstance> OnWeaponAdded;
    public event Action<WeaponInstance> OnWeaponRemoved;
    public event Action<int> OnGoldChanged;
    public event Action<ItemStack> OnItemAdded;
    public event Action<ItemStack> OnItemRemoved;
    public event Action OnInventoryChanged;

    public void Initialize(StartingInfoData startingInfoData)
    {
        //if (!Load())
        {
            _equippedWeapon = WeaponFactory.Create(startingInfoData.EquippedWeapon);
            _inventory += startingInfoData.StartingItems;
            _gold += startingInfoData.StartingGold;
        }
    }

    public void GainXp(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        _currentXp += amount;
        OnXpGained?.Invoke(amount);

        int xpForNextLevel = GetXpForNextLevel();
        while (_currentXp >= xpForNextLevel)
        {
            _currentXp -= xpForNextLevel;
            _level++;
            OnLevelUp?.Invoke(_level);
            xpForNextLevel = GetXpForNextLevel();
        }

        Save();
    }

    public int GetXpForNextLevel()
    {
        return 100 + (_level * 50);
    }

    public bool CanEquipWeapon(WeaponInstance weapon)
    {
        if (weapon == null)
        {
            return false;
        }

        if (!_ownedWeapons.Contains(weapon))
        {
            return false;
        }

        return _level >= weapon.Data.requiredPlayerLevel;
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
        if (weapon != null && !_ownedWeapons.Contains(weapon))
        {
            Debug.LogWarning("[Player] Cannot equip weapon that is not owned.");
            return;
        }

        _equippedWeapon = weapon;
        OnWeaponChanged?.Invoke(weapon);
        Save();
    }

    public void AddWeapon(WeaponInstance weapon)
    {
        if (weapon == null)
        {
            return;
        }

        _ownedWeapons.Add(weapon);
        OnWeaponAdded?.Invoke(weapon);
        Save();
    }

    public void RemoveWeapon(WeaponInstance weapon)
    {
        if (weapon == null)
        {
            return;
        }

        if (_equippedWeapon == weapon)
        {
            _equippedWeapon = null;
            OnWeaponChanged?.Invoke(null);
        }

        if (_ownedWeapons.Remove(weapon))
        {
            OnWeaponRemoved?.Invoke(weapon);
            Save();
        }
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
        PlayerSaveData saveData = new PlayerSaveData
        {
            Level = _level,
            CurrentXp = _currentXp,
            Gold = _gold,
            EquippedWeaponIndex = _equippedWeapon != null ? _ownedWeapons.IndexOf(_equippedWeapon) : -1,
            OwnedWeapons = new WeaponInstanceSaveData[_ownedWeapons.Count]
        };

        for (int i = 0; i < _ownedWeapons.Count; i++)
        {
            saveData.OwnedWeapons[i] = WeaponInstanceToSaveData(_ownedWeapons[i]);
        }

        return saveData;
    }

    public void LoadFromSaveData(PlayerSaveData saveData, Func<string, WeaponData> weaponResolver, Func<string, ModifierData> modifierResolver, Func<string, GemData> gemResolver)
    {
        if (saveData == null)
        {
            return;
        }

        _level = Mathf.Max(1, saveData.Level);
        _currentXp = Mathf.Max(0, saveData.CurrentXp);
        _gold = Mathf.Max(0, saveData.Gold);

        _ownedWeapons.Clear();
        _equippedWeapon = null;

        if (saveData.OwnedWeapons != null)
        {
            for (int i = 0; i < saveData.OwnedWeapons.Length; i++)
            {
                WeaponInstance weapon = WeaponInstanceFromSaveData(saveData.OwnedWeapons[i], weaponResolver, modifierResolver, gemResolver);
                if (weapon != null)
                {
                    _ownedWeapons.Add(weapon);
                }
            }
        }

        if (saveData.EquippedWeaponIndex >= 0 && saveData.EquippedWeaponIndex < _ownedWeapons.Count)
        {
            _equippedWeapon = _ownedWeapons[saveData.EquippedWeaponIndex];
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

        _level = Mathf.Max(1, saveData.Level);
        _currentXp = Mathf.Max(0, saveData.CurrentXp);
        _gold = Mathf.Max(0, saveData.Gold);
        return true;
        // Note: Weapons are loaded separately via LoadFromSaveData when resources are available
    }
}
