using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class UIRefinementSlot : MonoBehaviour, IDropHandler
{
    [SerializeField] private Image _iconImage;
    [SerializeField] private TMP_Text _levelText;
    [SerializeField] private TMP_Text _nameText;
    [SerializeField] private GameObject _emptyStateObject;
    [SerializeField] private GameObject _filledStateObject;
    [SerializeField] private Button _clearButton;

    private WeaponInstance _currentWeapon;

    public event Action<WeaponInstance> OnWeaponDropped;
    public event Action OnSlotCleared;

    public WeaponInstance CurrentWeapon => _currentWeapon;
    public bool HasWeapon => _currentWeapon != null;

    public void Initialize()
    {
        if (_clearButton != null)
        {
            _clearButton.onClick.AddListener(HandleClearClicked);
        }

        ClearSlot();
    }

    private void OnDestroy()
    {
        if (_clearButton != null)
        {
            _clearButton.onClick.RemoveListener(HandleClearClicked);
        }
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag == null)
        {
            return;
        }

        UIDraggableItem draggable = eventData.pointerDrag.GetComponent<UIDraggableItem>();
        if (draggable == null)
        {
            return;
        }

        WeaponInstance weapon = draggable.GetWeaponInstance();
        if (weapon == null)
        {
            return;
        }

        if (weapon.IsMaxRefined)
        {
            Debug.Log("[UIRefinementSlot] Cannot refine max level weapon.");
            return;
        }

        OnWeaponDropped?.Invoke(weapon);
    }

    public void SetWeapon(WeaponInstance weapon)
    {
        _currentWeapon = weapon;

        if (_emptyStateObject != null)
        {
            _emptyStateObject.SetActive(false);
        }

        if (_filledStateObject != null)
        {
            _filledStateObject.SetActive(true);
        }

        if (_iconImage != null && weapon != null && weapon.Data != null && weapon.Data.Icon != null)
        {
            _iconImage.sprite = weapon.Data.Icon;
            _iconImage.color = Color.white;
        }

        if (_nameText != null && weapon != null && weapon.Data != null)
        {
            _nameText.text = weapon.Data.ItemName;
        }

        if (_levelText != null && weapon != null)
        {
            _levelText.text = $"+{weapon.RefineLevel}";
        }
    }

    public void ClearSlot()
    {
        _currentWeapon = null;

        if (_emptyStateObject != null)
        {
            _emptyStateObject.SetActive(true);
        }

        if (_filledStateObject != null)
        {
            _filledStateObject.SetActive(false);
        }

        if (_iconImage != null)
        {
            _iconImage.sprite = null;
            _iconImage.color = Color.clear;
        }

        if (_nameText != null)
        {
            _nameText.text = "";
        }

        if (_levelText != null)
        {
            _levelText.text = "";
        }
    }

    private void HandleClearClicked()
    {
        ClearSlot();
        OnSlotCleared?.Invoke();
    }
}
