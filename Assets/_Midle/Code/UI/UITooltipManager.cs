using UnityEngine;
using TMPro;

public class UITooltipManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform _tooltipContainer;
    [SerializeField] private TMP_Text _tooltipText;

    [Header("Settings")]
    [SerializeField] private Vector2 _offset = new Vector2(10f, 10f);

    private Canvas _canvas;
    private RectTransform _canvasRect;
    private CanvasGroup _canvasGroup;
    private bool _isShowing;
    private RectTransform _anchor;

    public static UITooltipManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        _canvas = GetComponentInParent<Canvas>();
        if (_canvas != null)
        {
            _canvasRect = _canvas.GetComponent<RectTransform>();
        }

        _canvasGroup = _tooltipContainer.GetComponent<CanvasGroup>();
        if (_canvasGroup == null)
        {
            _canvasGroup = _tooltipContainer.gameObject.AddComponent<CanvasGroup>();
        }
        _canvasGroup.blocksRaycasts = false;

        Hide();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }


    public void Show(string text, RectTransform anchor)
    {
        if (string.IsNullOrEmpty(text))
        {
            Hide();
            return;
        }

        _anchor = anchor;
        _tooltipText.text = text;
        _tooltipContainer.gameObject.SetActive(true);
        _isShowing = true;

        UpdateAnchors();
        UpdatePosition();
    }

    public void Hide()
    {
        _tooltipContainer.gameObject.SetActive(false);
        _isShowing = false;
    }

    private void UpdateAnchors()
    {
        // Always anchor at bottom-center, tooltip grows upward
        _tooltipContainer.pivot = new Vector2(0.5f, 0f);
        _tooltipContainer.anchorMin = new Vector2(0.5f, 0.5f);
        _tooltipContainer.anchorMax = new Vector2(0.5f, 0.5f);
    }

    private void UpdatePosition()
    {
        if (_anchor == null)
        {
            return;
        }

        // Get top-center of icon in world space
        Vector3[] corners = new Vector3[4];
        _anchor.GetWorldCorners(corners);
        // corners: 0=bottom-left, 1=top-left, 2=top-right, 3=bottom-right
        Vector3 topCenter = (corners[1] + corners[2]) * 0.5f;

        // Convert to screen position
        Vector2 screenPos;
        if (_canvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            screenPos = topCenter;
        }
        else
        {
            screenPos = RectTransformUtility.WorldToScreenPoint(_canvas.worldCamera, topCenter);
        }

        // Add upward offset
        screenPos.y += _offset.y;

        // Convert to local position in canvas
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _canvasRect,
            screenPos,
            _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera,
            out localPoint
        );

        _tooltipContainer.anchoredPosition = localPoint;
    }

    public void ShowForContent(ItemStack stack, RectTransform anchor)
    {
        if (stack == null || stack.item == null)
        {
            Hide();
            return;
        }

        if (stack.IsWeapon)
        {
            ShowForWeapon(stack.weaponInstance, anchor);
        }
        else
        {
            ShowForItem(stack, anchor);
        }
    }

    private void ShowForWeapon(WeaponInstance weapon, RectTransform anchor)
    {
        if (weapon == null || weapon.Data == null)
        {
            Hide();
            return;
        }

        string text = $"<b>{weapon.Data.ItemName}</b>";

        if (weapon.RefineLevel >= 0)
        {
            text += $" +{weapon.RefineLevel}";
        }

        text += $"\n{weapon.Data.Description}";
        text += $"\n\nDamage: {weapon.Damage:F0}";
        text += $"\nAttack Speed: {weapon.AttackSpeed:F2}";

        if (weapon.Data.requiredPlayerLevel > 1)
        {
            text += $"\nRequired Level: {weapon.Data.requiredPlayerLevel}";
        }

        if (weapon.Modifiers != null && weapon.Modifiers.Count > 0)
        {
            text += "\n\n<b>Modifiers:</b>";
            foreach (ModifierInstance mod in weapon.Modifiers)
            {
                text += $"\n  {mod.Type}: +{mod.Value:F0}";
            }
        }

        if (weapon.Gems != null && weapon.Gems.Count > 0)
        {
            text += "\n\n<b>Gems:</b>";
            foreach (GemInstance gem in weapon.Gems)
            {
                if (gem != null)
                {
                    text += $"\n  {gem.Data.ItemName}";
                }
            }
        }

        Show(text, anchor);
    }

    private void ShowForItem(ItemStack stack, RectTransform anchor)
    {
        string text = $"<b>{stack.item.ItemName}</b>";

        if (stack.quantity > 1)
        {
            text += $" x{stack.quantity}";
        }

        if (!string.IsNullOrEmpty(stack.item.Description))
        {
            text += $"\n{stack.item.Description}";
        }

        if (stack.item is GemData gemData && gemData.modifier != null)
        {
            text += $"\n\n<b>Modifier:</b> {gemData.modifier.type} +{gemData.modifier.value:F0}";
            text += $"\nSuccess Rate: {gemData.applicationSuccessChance * 100f:F0}%";
        }

        Show(text, anchor);
    }
}
