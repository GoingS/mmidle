using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class UIItemSlot : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public event Action<UIItemSlot> OnClicked;
    public event Action<UIItemSlot> OnRightClicked;
    public event Action<ItemStack> OnDropReceived;

    [Header("References")]
    [SerializeField] private Image _iconImage;
    [SerializeField] private TMP_Text _quantityText;
    [SerializeField] private Image _backgroundImage;

    [Header("Behavior")]
    [SerializeField] private bool _allowDrag = true;
    [SerializeField] private bool _allowDrop = true;
    [SerializeField] private bool _allowClick = true;
    [SerializeField] private bool _showTooltip = true;

    [Header("Empty State")]
    [SerializeField] private Sprite _emptySprite;
    [SerializeField] private Color _emptyColor = new Color(1, 1, 1, 0.3f);

    [Header("Shine Animation")]
    [SerializeField] private float _shineDuration = 0.5f;
    [SerializeField] private Color _shineColor = Color.yellow;
    private Color _originalColor;

    private Coroutine _shineCoroutine;
    private CanvasGroup _canvasGroup;
    private bool _isDragging;

    public bool IsEmpty { get; private set; } = true;
    public ItemStack Content { get; private set; }
    public bool CanReceiveDrop => _allowDrop;

    private void Awake()
    {
        if (_iconImage == null)
        {
            Debug.LogWarning($"[UIItemSlot] {gameObject.name}: _iconImage is not assigned!");
        }

        Image targetImage = _backgroundImage != null ? _backgroundImage : _iconImage;
        if (targetImage != null)
        {
            _originalColor = targetImage.color;
            targetImage.raycastTarget = true;
        }

        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null)
        {
            _canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }
        _canvasGroup.blocksRaycasts = true;

        SetEmpty();
    }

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
                // Show both quantity and refine level for weapons
                string displayText = "";
                if (stack.quantity > 1)
                {
                    displayText = $"{stack.quantity}x ";
                }
                if (stack.weaponInstance.RefineLevel > 0)
                {
                    displayText += $"+{stack.weaponInstance.RefineLevel}";
                }
                
                _quantityText.text = displayText;
                _quantityText.gameObject.SetActive(!string.IsNullOrEmpty(displayText));
            }
            else
            {
                _quantityText.text = stack.quantity > 1 ? stack.quantity.ToString() + "x" : "";
                _quantityText.gameObject.SetActive(stack.quantity > 1);
            }
        }

        if (playShine)
        {
            PlayShineAnimation();
        }
    }

    public void SetRequirementDisplay(ItemData item, int amountOwned, int amountNeeded)
    {
        Content = new ItemStack(item, amountOwned);
        IsEmpty = false;

        if (_iconImage != null)
        {
            _iconImage.sprite = item.Icon;
            _iconImage.color = Color.white;
        }

        if (_quantityText != null)
        {
            bool hasEnough = amountOwned >= amountNeeded;
            _quantityText.text = $"{amountOwned}/{amountNeeded}";
            _quantityText.color = hasEnough ? Color.green : Color.red;
            _quantityText.gameObject.SetActive(true);
        }
    }

    public void SetEmpty()
    {
        Content = null;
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

    public void ReceiveDrop(ItemStack content)
    {
        if (!_allowDrop || content == null)
        {
            return;
        }

        OnDropReceived?.Invoke(content);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!_allowClick || IsEmpty)
        {
            return;
        }

        // Check for right-click
        if (eventData.button == PointerEventData.InputButton.Right)
        {
            OnRightClicked?.Invoke(this);
            return;
        }

        // Default left-click behavior
        OnClicked?.Invoke(this);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!_showTooltip || IsEmpty || UITooltipManager.Instance == null)
        {
            return;
        }

        if (UIDragManager.Instance != null && UIDragManager.Instance.IsDragging)
        {
            return;
        }

        RectTransform anchor = transform as RectTransform;
        UITooltipManager.Instance.ShowForContent(Content, anchor);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (UITooltipManager.Instance != null)
        {
            UITooltipManager.Instance.Hide();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _isDragging = false;

        if (!_allowDrag || IsEmpty)
        {
            return;
        }

        if (UITooltipManager.Instance != null)
        {
            UITooltipManager.Instance.Hide();
        }

        if (UIDragManager.Instance == null)
        {
            return;
        }

        _isDragging = true;
        _canvasGroup.blocksRaycasts = false;

        Sprite icon = _iconImage != null ? _iconImage.sprite : null;
        UIDragManager.Instance.BeginDrag(icon, Content);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!_isDragging)
        {
            return;
        }

        if (UIDragManager.Instance != null)
        {
            UIDragManager.Instance.UpdateDrag(eventData.position);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!_isDragging)
        {
            return;
        }

        _isDragging = false;

        if (UIDragManager.Instance != null)
        {
            UIDragManager.Instance.EndDrag(eventData);
        }

        _canvasGroup.blocksRaycasts = true;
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
