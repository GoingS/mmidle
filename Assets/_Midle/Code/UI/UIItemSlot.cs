using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class UIItemSlot : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public event Action<UIItemSlot> OnClicked;
    [Header("References")]
    [SerializeField] private Image _iconImage;
    [SerializeField] private TMP_Text _quantityText;
    [SerializeField] private Image _backgroundImage;

    [Header("Empty State")]
    [SerializeField] private Sprite _emptySprite;
    [SerializeField] private Color _emptyColor = new Color(1, 1, 1, 0.3f);

    [Header("Shine Animation")]
    [SerializeField] private float _shineDuration = 0.5f;
    [SerializeField] private Color _shineColor = Color.yellow;
    private Color _originalColor;

    private Coroutine _shineCoroutine;

    public bool IsEmpty { get; private set; } = true;
    public WeaponInstance Weapon { get; private set; }
    public ItemStack ItemStack { get; private set; }

    private void Awake()
    {
        if (_iconImage == null)
        {
            Debug.LogWarning($"[UIItemSlot] {gameObject.name}: _iconImage is not assigned!");
        }

        Image targetImage = _backgroundImage != null ? _backgroundImage : _iconImage;
        _originalColor = targetImage.color;

        if (targetImage != null)
        {
            targetImage.raycastTarget = true;
        }

        SetEmpty();
    }

    public void SetWeapon(WeaponInstance weapon, bool playShine = false)
    {
        Weapon = weapon;
        ItemStack = null;
        IsEmpty = weapon == null;

        if (IsEmpty)
        {
            SetEmpty();
            return;
        }

        if (_iconImage != null)
        {
            _iconImage.sprite = weapon.Data.Icon;
            _iconImage.color = Color.white;
        }

        if (_quantityText != null)
        {
            _quantityText.text = $"+{weapon.RefineLevel}";
            _quantityText.gameObject.SetActive(weapon.RefineLevel > 0);
        }

        if (playShine)
        {
            PlayShineAnimation();
        }
    }

    public void SetItem(ItemStack stack, bool playShine = false)
    {
        ItemStack = stack;
        Weapon = null;
        IsEmpty = stack == null || stack.item == null;

        if (IsEmpty)
        {
            SetEmpty();
            return;
        }

        if (_iconImage != null)
        {
            _iconImage.sprite = stack.item.Icon;
            _iconImage.color = Color.white;
        }
        else
        {
            Debug.LogWarning($"[UIItemSlot] Cannot set item {stack.item.ItemName} - _iconImage is null!");
        }

        if (_quantityText != null)
        {
            _quantityText.text = stack.quantity > 1 ? stack.quantity.ToString() + "x" : "";
            _quantityText.gameObject.SetActive(stack.quantity > 1);
        }

        if (playShine)
        {
            PlayShineAnimation();
        }
    }

    public void SetEmpty()
    {
        Weapon = null;
        ItemStack = null;
        IsEmpty = true;

        if (_iconImage != null)
        {
            _iconImage.sprite = _emptySprite;
            _iconImage.color = _emptyColor;
        }

        if (_quantityText != null)
        {
            _quantityText.text = "";
            _quantityText.gameObject.SetActive(false);
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!IsEmpty)
        {
            OnClicked?.Invoke(this);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (IsEmpty || UITooltipManager.Instance == null)
        {
            return;
        }

        if (Weapon != null)
        {
            UITooltipManager.Instance.ShowForWeapon(Weapon);
        }
        else if (ItemStack != null)
        {
            UITooltipManager.Instance.ShowForItem(ItemStack);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (UITooltipManager.Instance != null)
        {
            UITooltipManager.Instance.Hide();
        }
    }

    public void PlayShineAnimation()
    {
        if (_shineCoroutine != null)
        {
            StopCoroutine(_shineCoroutine);
        }
        _shineCoroutine = StartCoroutine(ShineCoroutine());
    }

    private IEnumerator ShineCoroutine()
    {
        Image targetImage = _backgroundImage != null ? _backgroundImage : _iconImage;
        if (targetImage == null)
        {
            _shineCoroutine = null;
            yield break;
        }
        targetImage.color = _shineColor;
        float elapsed = 0f;
        while (elapsed < _shineDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / _shineDuration;
            targetImage.color = Color.Lerp(_shineColor, _originalColor, t);
            yield return null;
        }

        targetImage.color = _originalColor;
        _shineCoroutine = null;
    }
}
