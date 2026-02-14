using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIRefinementPanel : UIPanel
{
    [Header("Weapon Slot")]
    [SerializeField] private UIItemSlot _weaponSlot;
    [SerializeField] private UIItemSlot _previewSlot;

    [Header("Requirements Display")]
    [SerializeField] private Transform _requirementsContainer;
    [SerializeField] private UIItemSlot _requirementSlotPrefab;

    [Header("Gold Display")]
    [SerializeField] private TMP_Text _goldCostText;
    [SerializeField] private Image _goldIcon;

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
    [SerializeField] private Color _positiveColor = Color.green;
    [SerializeField] private Color _negativeColor = Color.red;

    private RefinementSubsystem _refinementSubsystem;
    private Player _player;
    private System.Collections.Generic.List<UIItemSlot> _requirementSlotPool = new System.Collections.Generic.List<UIItemSlot>();

    public void Initialize(RefinementSubsystem refinementSubsystem, Player player)
    {
        base.Initialize();

        _refinementSubsystem = refinementSubsystem;
        _player = player;

        _player.OnInventoryChanged += HandleInventoryChanged;
        _player.OnGoldChanged += HandleGoldChanged;

        _weaponSlot.OnDropReceived += HandleDropReceived;
        _weaponSlot.OnClicked += HandleWeaponSlotClicked;

        _refineButton.onClick.AddListener(HandleRefineClicked);
        _resultCloseButton.onClick.AddListener(HideResult);

        if (_inventoryView != null)
        {
            _inventoryView.Initialize(player, this);
        }

        HideResult();
        ClearWeaponDisplay();
    }

    private void OnDestroy()
    {
        if (_player != null)
        {
            _player.OnInventoryChanged -= HandleInventoryChanged;
            _player.OnGoldChanged -= HandleGoldChanged;
        }

        if (_weaponSlot != null)
        {
            _weaponSlot.OnDropReceived -= HandleDropReceived;
            _weaponSlot.OnClicked -= HandleWeaponSlotClicked;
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
        _refinementSubsystem.DeselectWeapon();
        ClearWeaponDisplay();
        HideResult();
        RefreshRequirementsAndButton();

        if (_inventoryView != null)
        {
            _inventoryView.RefreshItems();
        }
    }

    public override void Close()
    {
        base.Close();
        _refinementSubsystem.DeselectWeapon();
    }

    private void HandleDropReceived(ItemStack stack)
    {
        if (stack == null || !stack.IsWeapon)
        {
            return;
        }

        WeaponInstance weapon = stack.weaponInstance;
        if (weapon == null || weapon.IsMaxRefined)
        {
            return;
        }

        _refinementSubsystem.SelectWeapon(weapon);
        ShowWeaponDisplay(weapon);
        HideResult();
        RefreshRequirementsAndButton();
    }

    private void HandleWeaponSlotClicked(UIItemSlot slot)
    {
        _refinementSubsystem.DeselectWeapon();
        ClearWeaponDisplay();
        HideResult();
        RefreshRequirementsAndButton();
    }

    public void HandleItemRightClicked(UIItemSlot slot)
    {
        if (slot == null || slot.Content == null || !slot.Content.IsWeapon)
        {
            return;
        }

        WeaponInstance weapon = slot.Content.weaponInstance;
        if (weapon == null || weapon.IsMaxRefined)
        {
            return;
        }

        _refinementSubsystem.SelectWeapon(weapon);
        ShowWeaponDisplay(weapon);
        HideResult();
        RefreshRequirementsAndButton();
    }

    private void HandleInventoryChanged()
    {
        if (!gameObject.activeInHierarchy) return;
        RefreshRequirementsAndButton();
    }

    private void HandleGoldChanged(int gold)
    {
        if (!gameObject.activeInHierarchy) return;
        RefreshRequirementsAndButton();
    }

    private void HandleRefineClicked()
    {
        RefinementResult result = _refinementSubsystem.AttemptRefinement();
        ShowResult(result);

        if (result.Success)
        {
            ShowWeaponDisplay(_refinementSubsystem.SelectedWeapon);
            _weaponSlot.PlayShineAnimation();
        }
        else if (result.FailureReason == RefinementFailureReason.RefineFailed)
        {
            // Subsystem auto-selects next weapon of same type if available
            if (_refinementSubsystem.SelectedWeapon != null)
            {
                ShowWeaponDisplay(_refinementSubsystem.SelectedWeapon);
            }
            else
            {
                ClearWeaponDisplay();
            }
        }

        RefreshRequirementsAndButton();
    }

    private void ShowWeaponDisplay(WeaponInstance weapon)
    {
        if (weapon == null)
        {
            ClearWeaponDisplay();
            return;
        }

        _weaponSlot.SetContent(new ItemStack(weapon));

        if (weapon.IsMaxRefined)
        {
            _previewSlot.SetEmpty();
        }
        else
        {
            WeaponInstance preview = WeaponFactory.CreatePreview(weapon, weapon.RefineLevel + 1);
            _previewSlot.SetContent(new ItemStack(preview));
        }
    }

    private void ClearWeaponDisplay()
    {
        _weaponSlot.SetEmpty();
        _previewSlot.SetEmpty();
    }

    private void RefreshRequirementsAndButton()
    {
        RefreshRequirements();
        RefreshRefineButton();
    }

    private void RefreshRequirements()
    {
        RefineRequirement requirement = _refinementSubsystem.GetCurrentRequirement();
        if (requirement == null)
        {
            _goldCostText.text = "---";
            _goldCostText.color = Color.white;
            HideAllRequirementSlots();
            return;
        }

        _goldCostText.text = requirement.GoldCost.ToString();
        bool canAffordGold = _player.CanAfford(requirement.GoldCost);
        _goldCostText.color = canAffordGold ? _positiveColor : _negativeColor;

        int activeCount = 0;
        MaterialRequirement[] allMaterials = requirement.GetAllMaterials();

        for (int i = 0; i < allMaterials.Length; i++)
        {
            MaterialRequirement mat = allMaterials[i];
            UIItemSlot slot = GetOrCreatePooledSlot(activeCount);
            int amountOwned = _player.GetItemQuantity(mat.Material);
            slot.SetRequirementDisplay(mat.Material, amountOwned, mat.Amount);
            slot.gameObject.SetActive(true);
            activeCount++;
        }

        // Hide unused pooled slots
        for (int i = activeCount; i < _requirementSlotPool.Count; i++)
        {
            _requirementSlotPool[i].gameObject.SetActive(false);
        }
    }

    private UIItemSlot GetOrCreatePooledSlot(int index)
    {
        if (index < _requirementSlotPool.Count)
        {
            return _requirementSlotPool[index];
        }

        UIItemSlot slot = Instantiate(_requirementSlotPrefab, _requirementsContainer);
        _requirementSlotPool.Add(slot);
        return slot;
    }

    private void HideAllRequirementSlots()
    {
        for (int i = 0; i < _requirementSlotPool.Count; i++)
        {
            _requirementSlotPool[i].gameObject.SetActive(false);
        }
    }

    private void RefreshRefineButton()
    {
        if (_refineButton == null)
        {
            return;
        }

        bool canRefine = _refinementSubsystem.CanRefine();
        _refineButton.interactable = canRefine;

        if (_refineButtonText != null)
        {
            WeaponInstance weapon = _refinementSubsystem.SelectedWeapon;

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
                _resultText.color = _positiveColor;
            }
            else if (result.FailureReason == RefinementFailureReason.RefineFailed)
            {
                _resultText.text = "Failed!\nWeapon destroyed.";
                _resultText.color = _negativeColor;
            }
            else
            {
                _resultText.text = "Cannot refine.";
                _resultText.color = _negativeColor;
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
