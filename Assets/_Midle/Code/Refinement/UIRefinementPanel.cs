using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIRefinementPanel : UIPanel
{
    [Header("Weapon Slot")]
    [SerializeField] private UIRefinementSlot _weaponSlot;

    [Header("Requirements Display")]
    [SerializeField] private Transform _requirementsContainer;
    [SerializeField] private GameObject _requirementItemPrefab;

    [Header("Gold Display")]
    [SerializeField] private TMP_Text _goldCostText;
    [SerializeField] private Image _goldIcon;

    [Header("Chance Display")]
    [SerializeField] private TMP_Text _successChanceText;

    [Header("Refine Button")]
    [SerializeField] private Button _refineButton;
    [SerializeField] private TMP_Text _refineButtonText;

    [Header("Result Display")]
    [SerializeField] private GameObject _resultPanel;
    [SerializeField] private TMP_Text _resultText;
    [SerializeField] private Image _resultIcon;
    [SerializeField] private Sprite _successIcon;
    [SerializeField] private Sprite _failureIcon;
    [SerializeField] private Button _resultCloseButton;

    [Header("Unified Inventory")]
    [SerializeField] private UIInventoryView _inventoryView;

    [Header("Colors")]
    [SerializeField] private Color _canAffordColor = Color.green;
    [SerializeField] private Color _cannotAffordColor = Color.red;

    private RefinementSubsystem _refinementSubsystem;
    private Player _player;

    public void Initialize(RefinementSubsystem refinementSubsystem, Player player)
    {
        base.Initialize();

        _refinementSubsystem = refinementSubsystem;
        _player = player;

        if (_refinementSubsystem != null)
        {
            _refinementSubsystem.OnWeaponSelected += HandleWeaponSelected;
            _refinementSubsystem.OnWeaponDeselected += HandleWeaponDeselected;
            _refinementSubsystem.OnRefinementAttempted += HandleRefinementAttempted;
        }

        if (_player != null)
        {
            _player.OnInventoryChanged += HandleInventoryChanged;
            _player.OnGoldChanged += HandleGoldChanged;
        }

        if (_weaponSlot != null)
        {
            _weaponSlot.Initialize();
            _weaponSlot.OnWeaponDropped += HandleWeaponDropped;
            _weaponSlot.OnSlotCleared += HandleSlotCleared;
        }

        if (_refineButton != null)
        {
            _refineButton.onClick.AddListener(HandleRefineClicked);
        }

        if (_resultCloseButton != null)
        {
            _resultCloseButton.onClick.AddListener(HideResult);
        }

        if (_inventoryView != null)
        {
            _inventoryView.Initialize(player);
        }

        HideResult();
        RefreshDisplay();
    }

    private void OnDestroy()
    {
        if (_refinementSubsystem != null)
        {
            _refinementSubsystem.OnWeaponSelected -= HandleWeaponSelected;
            _refinementSubsystem.OnWeaponDeselected -= HandleWeaponDeselected;
            _refinementSubsystem.OnRefinementAttempted -= HandleRefinementAttempted;
        }

        if (_player != null)
        {
            _player.OnInventoryChanged -= HandleInventoryChanged;
            _player.OnGoldChanged -= HandleGoldChanged;
        }

        if (_weaponSlot != null)
        {
            _weaponSlot.OnWeaponDropped -= HandleWeaponDropped;
            _weaponSlot.OnSlotCleared -= HandleSlotCleared;
        }

        if (_refineButton != null)
        {
            _refineButton.onClick.RemoveListener(HandleRefineClicked);
        }

        if (_resultCloseButton != null)
        {
            _resultCloseButton.onClick.RemoveListener(HideResult);
        }
    }

    public override void Open()
    {
        base.Open();
        HideResult();
        RefreshDisplay();

        if (_inventoryView != null)
        {
            _inventoryView.RefreshItems();
        }
    }

    public override void Close()
    {
        base.Close();

        if (_refinementSubsystem != null)
        {
            _refinementSubsystem.DeselectWeapon();
        }
    }

    private void HandleWeaponDropped(WeaponInstance weapon)
    {
        if (_refinementSubsystem != null)
        {
            _refinementSubsystem.SelectWeapon(weapon);
        }
    }

    private void HandleSlotCleared()
    {
        if (_refinementSubsystem != null)
        {
            _refinementSubsystem.DeselectWeapon();
        }
    }

    private void HandleWeaponSelected(WeaponInstance weapon)
    {
        if (_weaponSlot != null)
        {
            _weaponSlot.SetWeapon(weapon);
        }
        HideResult();
        RefreshDisplay();
    }

    private void HandleWeaponDeselected()
    {
        if (_weaponSlot != null)
        {
            _weaponSlot.ClearSlot();
        }
        HideResult();
        RefreshDisplay();
    }

    private void HandleInventoryChanged()
    {
        RefreshDisplay();
    }

    private void HandleGoldChanged(int gold)
    {
        RefreshDisplay();
    }

    private void HandleRefineClicked()
    {
        if (_refinementSubsystem != null && _refinementSubsystem.CanRefine())
        {
            _refinementSubsystem.AttemptRefinement();
        }
    }

    private void HandleRefinementAttempted(RefinementResult result)
    {
        ShowResult(result);
        RefreshDisplay();

        if (_inventoryView != null)
        {
            _inventoryView.RefreshItems();
        }
    }

    private void RefreshDisplay()
    {
        RefreshRequirements();
        RefreshRefineButton();
        RefreshChanceDisplay();
    }

    private void RefreshRequirements()
    {
        ClearRequirements();

        if (_refinementSubsystem == null)
        {
            return;
        }

        RefineRequirement requirement = _refinementSubsystem.GetCurrentRequirement();
        if (requirement == null)
        {
            if (_goldCostText != null)
            {
                _goldCostText.text = "---";
                _goldCostText.color = Color.white;
            }
            return;
        }

        if (_goldCostText != null)
        {
            _goldCostText.text = requirement.GoldCost.ToString();
            bool canAffordGold = _player != null && _player.CanAfford(requirement.GoldCost);
            _goldCostText.color = canAffordGold ? _canAffordColor : _cannotAffordColor;
        }

        if (requirement.Items != null && _requirementsContainer != null && _requirementItemPrefab != null)
        {
            for (int i = 0; i < requirement.Items.Count; i++)
            {
                RefineMaterialData material = requirement.Items[i].item as RefineMaterialData;
                if (material == null)
                {
                    continue;
                }

                int amountNeeded = i < requirement.MaterialAmounts.Length ? requirement.MaterialAmounts[i] : 0;
                int amountOwned = _player != null ? _player.GetItemQuantity(material) : 0;
                bool hasEnough = amountOwned >= amountNeeded;

                GameObject itemObject = Instantiate(_requirementItemPrefab, _requirementsContainer);
                UIRequirementItem requirementItem = itemObject.GetComponent<UIRequirementItem>();

                if (requirementItem != null)
                {
                    requirementItem.Setup(material, amountNeeded, amountOwned, hasEnough);
                }
            }
        }
    }

    private void ClearRequirements()
    {
        if (_requirementsContainer == null)
        {
            return;
        }

        for (int i = _requirementsContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(_requirementsContainer.GetChild(i).gameObject);
        }
    }

    private void RefreshRefineButton()
    {
        if (_refineButton == null)
        {
            return;
        }

        bool canRefine = _refinementSubsystem != null && _refinementSubsystem.CanRefine();
        _refineButton.interactable = canRefine;

        if (_refineButtonText != null)
        {
            WeaponInstance weapon = _refinementSubsystem != null ? _refinementSubsystem.SelectedWeapon : null;

            if (weapon == null)
            {
                _refineButtonText.text = "Select Weapon";
            }
            else if (weapon.IsMaxRefined)
            {
                _refineButtonText.text = "Max Level";
            }
            else
            {
                _refineButtonText.text = $"Refine +{weapon.RefineLevel + 1}";
            }
        }
    }

    private void RefreshChanceDisplay()
    {
        if (_successChanceText == null)
        {
            return;
        }

        if (_refinementSubsystem == null)
        {
            _successChanceText.text = "---";
            return;
        }

        WeaponInstance weapon = _refinementSubsystem.SelectedWeapon;
        if (weapon == null || weapon.IsMaxRefined)
        {
            _successChanceText.text = "---";
            return;
        }

        float chance = weapon.Data.GetRefineSuccessChance(weapon.RefineLevel);
        _successChanceText.text = $"{(chance * 100f):F0}%";
    }

    private void ShowResult(RefinementResult result)
    {
        if (_resultPanel == null)
        {
            return;
        }

        _resultPanel.SetActive(true);

        if (_resultText != null)
        {
            if (result.Success)
            {
                _resultText.text = $"Success!\n+{result.OldLevel} -> +{result.NewLevel}";
                _resultText.color = _canAffordColor;
            }
            else if (result.FailureReason == RefinementFailureReason.RefineFailed)
            {
                _resultText.text = "Failed!\nWeapon destroyed.";
                _resultText.color = _cannotAffordColor;
            }
            else
            {
                _resultText.text = "Cannot refine.";
                _resultText.color = _cannotAffordColor;
            }
        }

        if (_resultIcon != null)
        {
            _resultIcon.sprite = result.Success ? _successIcon : _failureIcon;
            _resultIcon.color = Color.white;
        }
    }

    private void HideResult()
    {
        if (_resultPanel != null)
        {
            _resultPanel.SetActive(false);
        }
    }
}
