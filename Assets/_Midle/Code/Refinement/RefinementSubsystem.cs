using System;
using UnityEngine;

public class RefinementSubsystem
{
    private Player _player;
    private WeaponInstance _selectedWeapon;

    public WeaponInstance SelectedWeapon => _selectedWeapon;
    public bool HasSelectedWeapon => _selectedWeapon != null;

    public event Action<WeaponInstance> OnWeaponSelected;
    public event Action OnWeaponDeselected;
    public event Action<RefinementResult> OnRefinementAttempted;

    public void Initialize(Player player)
    {
        _player = player;
    }

    public void SelectWeapon(WeaponInstance weapon)
    {
        if (weapon == null)
        {
            DeselectWeapon();
            return;
        }

        _selectedWeapon = weapon;
        OnWeaponSelected?.Invoke(_selectedWeapon);
    }

    public void DeselectWeapon()
    {
        _selectedWeapon = null;
        OnWeaponDeselected?.Invoke();
    }

    public bool CanRefine()
    {
        if (_selectedWeapon == null || _selectedWeapon.IsMaxRefined)
        {
            return false;
        }

        RefineRequirement requirement = GetCurrentRequirement();
        if (requirement == null)
        {
            return false;
        }

        return HasRequiredMaterials(requirement) && _player.CanAfford(requirement.GoldCost);
    }

    public RefineRequirement GetCurrentRequirement()
    {
        if (_selectedWeapon == null)
        {
            return null;
        }

        int currentLevel = _selectedWeapon.RefineLevel;
        RefineRequirement[] requirements = _selectedWeapon.Data.refineRequirements;

        if (requirements == null || currentLevel >= requirements.Length)
        {
            return null;
        }

        return requirements[currentLevel];
    }

    public bool HasRequiredMaterials(RefineRequirement requirement)
    {
        if (requirement == null || requirement.Items == null)
        {
            return true;
        }

        for (int i = 0; i < requirement.Items.Count; i++)
        {
            RefineMaterialData material = requirement.Items[i].item as RefineMaterialData;
            if (material == null) continue;

            int amountNeeded = i < requirement.MaterialAmounts.Length ? requirement.MaterialAmounts[i] : 0;
            if (!_player.HasItem(material, amountNeeded))
            {
                return false;
            }
        }

        return true;
    }

    public RefinementResult AttemptRefinement()
    {
        if (!CanRefine())
        {
            RefinementResult failResult = new RefinementResult(false, RefinementFailureReason.RequirementsNotMet);
            OnRefinementAttempted?.Invoke(failResult);
            return failResult;
        }

        RefineRequirement requirement = GetCurrentRequirement();

        ConsumeMaterials(requirement);
        _player.SpendGold(requirement.GoldCost);

        float successChance = _selectedWeapon.Data.GetRefineSuccessChance(_selectedWeapon.RefineLevel);
        bool success = UnityEngine.Random.value <= successChance;

        RefinementResult result;

        if (success)
        {
            int oldLevel = _selectedWeapon.RefineLevel;
            _selectedWeapon.TryRefine();
            result = new RefinementResult(true, oldLevel, _selectedWeapon.RefineLevel);
        }
        else
        {
            WeaponInstance destroyedWeapon = _selectedWeapon;
            _player.RemoveWeapon(destroyedWeapon);
            _selectedWeapon = null;
            result = new RefinementResult(false, RefinementFailureReason.RefineFailed, destroyedWeapon);
        }

        OnRefinementAttempted?.Invoke(result);
        return result;
    }

    private void ConsumeMaterials(RefineRequirement requirement)
    {
        if (requirement.Items == null)
        {
            return;
        }

        for (int i = 0; i < requirement.Items.Count; i++)
        {
            RefineMaterialData material = requirement.Items[i].item as RefineMaterialData;
            if (material == null)
            {
                continue;
            }

            int amount = i < requirement.MaterialAmounts.Length ? requirement.MaterialAmounts[i] : 0;
            if (amount > 0)
            {
                _player.RemoveItem(material, amount);
            }
        }
    }
}
