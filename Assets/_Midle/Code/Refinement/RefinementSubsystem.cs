using System.Linq;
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
        if (weapon == null)
        {
            _selectedWeapon = null;
            return;
        }

        // Always clone the weapon for refinement preview
        // The original stays in inventory until refinement is confirmed
        _selectedWeapon = WeaponFactory.Clone(weapon);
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

        // Check if player has at least one weapon with the same data and level
        // (This works for both stacked and individual weapons)
        ItemStack weaponStack = _player.Inventory.FindWeaponByDataAndLevel(
            _selectedWeapon.Data,
            _selectedWeapon.RefineLevel
        );
        
        if (weaponStack == null)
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
        if (requirement == null) return true;

        MaterialRequirement[] materials = requirement.GetAllMaterials();
        foreach (MaterialRequirement mat in materials)
        {
            if (!_player.HasItem(mat.Material, mat.Amount))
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
            return new RefinementResult(false, RefinementFailureReason.RequirementsNotMet);
        }

        RefineRequirement requirement = GetCurrentRequirement();

        // Remove the original weapon from inventory (refinement is confirmed)
        ItemStack originalStack = _player.Inventory.FindWeaponByDataAndLevel(_selectedWeapon.Data, _selectedWeapon.RefineLevel);
        if (originalStack != null)
        {
            if (originalStack.quantity > 1)
            {
                originalStack.quantity--;
            }
            else
            {
                _player.RemoveWeapon(originalStack.weaponInstance);
            }
        }

        ConsumeMaterials(requirement);
        _player.SpendGold(requirement.GoldCost);
        _player.GainXP(_selectedWeapon.RefineLevel + 1);

        float successChance = _selectedWeapon.Data.GetRefineSuccessChance(_selectedWeapon.RefineLevel);
        bool success = Random.value <= successChance;

        // Cheat: holding Space guarantees success
        if (Input.GetKey(KeyCode.Space))
        {
            success = true;
        }

        if (success)
        {
            int oldLevel = _selectedWeapon.RefineLevel;
            _selectedWeapon.TryRefine();
            
            // Add the refined weapon to inventory
            _player.AddWeapon(_selectedWeapon);
            return new RefinementResult(true, oldLevel, _selectedWeapon.RefineLevel);
        }

        // Weapon destroyed on failure
        WeaponInstance destroyedWeapon = _selectedWeapon;
        WeaponData destroyedData = destroyedWeapon.Data;
        int destroyedLevel = destroyedWeapon.RefineLevel;
        _selectedWeapon = null;

        // Auto-select weapon of same type with closest lower level
        // Example: +6 breaks → select +5 if exists, otherwise +4, etc.
        ItemStack nextWeapon = _player.OwnedWeapons
            .Where(stack => stack.weaponInstance != null 
                && stack.weaponInstance.Data == destroyedData 
                && stack.weaponInstance.RefineLevel < destroyedLevel
                && !stack.weaponInstance.IsMaxRefined)
            .OrderByDescending(stack => stack.weaponInstance.RefineLevel)
            .FirstOrDefault();

        if (nextWeapon != null)
        {
            SelectWeapon(nextWeapon.weaponInstance);
        }

        return new RefinementResult(false, RefinementFailureReason.RefineFailed, destroyedWeapon);
    }

    private void ConsumeMaterials(RefineRequirement requirement)
    {
        MaterialRequirement[] materials = requirement.GetAllMaterials();
        foreach (MaterialRequirement mat in materials)
        {
            _player.RemoveItem(mat.Material, mat.Amount);
        }
    }
}
