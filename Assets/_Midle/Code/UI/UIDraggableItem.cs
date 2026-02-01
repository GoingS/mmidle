using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class UIDraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [SerializeField] private Image _iconImage;
    [SerializeField] private CanvasGroup _canvasGroup;

    private WeaponInstance _weaponInstance;
    private ItemStack _itemStack;
    private Transform _originalParent;
    private Vector3 _originalPosition;
    private Canvas _rootCanvas;

    public void Setup(WeaponInstance weapon)
    {
        _weaponInstance = weapon;
        _itemStack = null;

        if (_iconImage != null && weapon != null && weapon.Data != null && weapon.Data.Icon != null)
        {
            _iconImage.sprite = weapon.Data.Icon;
            _iconImage.color = Color.white;
        }
    }

    public void Setup(ItemStack stack)
    {
        _itemStack = stack;
        _weaponInstance = null;

        if (_iconImage != null && stack != null && stack.item != null && stack.item.Icon != null)
        {
            _iconImage.sprite = stack.item.Icon;
            _iconImage.color = Color.white;
        }
    }

    public WeaponInstance GetWeaponInstance()
    {
        return _weaponInstance;
    }

    public ItemStack GetItemStack()
    {
        return _itemStack;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (_canvasGroup == null)
        {
            _canvasGroup = GetComponent<CanvasGroup>();
        }

        if (_rootCanvas == null)
        {
            Canvas parentCanvas = GetComponentInParent<Canvas>();
            if (parentCanvas != null)
            {
                _rootCanvas = parentCanvas.rootCanvas;
            }
        }

        _originalParent = transform.parent;
        _originalPosition = transform.position;

        if (_rootCanvas != null)
        {
            transform.SetParent(_rootCanvas.transform, true);
        }

        if (_canvasGroup != null)
        {
            _canvasGroup.blocksRaycasts = false;
            _canvasGroup.alpha = 0.7f;
        }
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        transform.SetParent(_originalParent, true);
        transform.position = _originalPosition;

        if (_canvasGroup != null)
        {
            _canvasGroup.blocksRaycasts = true;
            _canvasGroup.alpha = 1f;
        }
    }
}
