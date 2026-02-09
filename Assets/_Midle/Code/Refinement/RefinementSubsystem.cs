using UnityEngine;

public class RefinementSubsystem
{
    private Player _player;
    private WeaponInstance _selectedWeapon;

    public WeaponInstance SelectedWeapon => _selectedWeapon;
    public bool HasSelectedWeapon => _selectedWeapon != null;

    public void Initialize(Player player)
    {
        _player = player;
    }

    public void SelectWeapon(WeaponInstance weapon)
    {
        _selectedWeapon = weapon;
    }

    public void DeselectWeapon()
    {
        _selectedWeapon = null;
    }

    public bool CanRefine()
    {
        if (_selectedWeapon == null || _selectedWeapon.IsMaxRefined)
        {
            return false;
        }

        if (!_player.Inventory.ContainsWeapon(_selectedWeapon))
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
        if (requirement == null || requirement.Material == null)
        {
            return true;
        }

        return _player.HasItem(requirement.Material, requirement.MaterialAmount);
    }

    public RefinementResult AttemptRefinement()
    {
        if (!CanRefine())
        {
            return new RefinementResult(false, RefinementFailureReason.RequirementsNotMet);
        }

        RefineRequirement requirement = GetCurrentRequirement();

        ConsumeMaterials(requirement);
        _player.SpendGold(requirement.GoldCost);

        float successChance = _selectedWeapon.Data.GetRefineSuccessChance(_selectedWeapon.RefineLevel);
        bool success = Random.value <= successChance;

        if (success)
        {
            int oldLevel = _selectedWeapon.RefineLevel;
            _selectedWeapon.TryRefine();
            return new RefinementResult(true, oldLevel, _selectedWeapon.RefineLevel);
        }

        WeaponInstance destroyedWeapon = _selectedWeapon;
        _player.RemoveWeapon(destroyedWeapon);
        _selectedWeapon = null;
        return new RefinementResult(false, RefinementFailureReason.RefineFailed, destroyedWeapon);
    }

    private void ConsumeMaterials(RefineRequirement requirement)
    {
        if (requirement.Material == null || requirement.MaterialAmount <= 0)
        {
            return;
        }

        _player.RemoveItem(requirement.Material, requirement.MaterialAmount);
    }
}
