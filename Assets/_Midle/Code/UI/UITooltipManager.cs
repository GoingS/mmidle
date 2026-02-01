using UnityEngine;
using TMPro;

public class UITooltipManager : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform _tooltipContainer;
    [SerializeField] private TMP_Text _tooltipText;

    [Header("Settings")]
    [SerializeField] private Vector2 _offset = new Vector2(10f, 10f);
    [SerializeField] [Range(0f, 0.5f)] private float _screenEdgeThreshold = 0.25f;

    private Canvas _canvas;
    private RectTransform _canvasRect;
    private CanvasGroup _canvasGroup;
    private bool _isShowing;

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

    private void Update()
    {
        if (_isShowing)
        {
            UpdatePosition();
        }
    }

    public void Show(string text)
    {
        if (string.IsNullOrEmpty(text))
        {
            Hide();
            return;
        }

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
        Vector2 mousePos = Input.mousePosition;
        Vector2 screenSize = new Vector2(Screen.width, Screen.height);
        Vector2 normalizedPos = new Vector2(mousePos.x / screenSize.x, mousePos.y / screenSize.y);

        bool anchorRight = normalizedPos.x < _screenEdgeThreshold;
        bool anchorTop = normalizedPos.y < _screenEdgeThreshold;

        Vector2 pivot;
        Vector2 anchor;

        if (anchorRight && anchorTop)
        {
            pivot = new Vector2(0f, 0f);
            anchor = new Vector2(0f, 0f);
        }
        else if (anchorRight && !anchorTop)
        {
            pivot = new Vector2(0f, 1f);
            anchor = new Vector2(0f, 1f);
        }
        else if (!anchorRight && anchorTop)
        {
            pivot = new Vector2(1f, 0f);
            anchor = new Vector2(1f, 0f);
        }
        else
        {
            pivot = new Vector2(1f, 1f);
            anchor = new Vector2(1f, 1f);
        }

        _tooltipContainer.pivot = pivot;
        _tooltipContainer.anchorMin = anchor;
        _tooltipContainer.anchorMax = anchor;
    }

    private void UpdatePosition()
    {
        Vector2 mousePos = Input.mousePosition;
        Vector2 normalizedPos = new Vector2(mousePos.x / Screen.width, mousePos.y / Screen.height);

        bool anchorRight = normalizedPos.x < _screenEdgeThreshold;
        bool anchorTop = normalizedPos.y < _screenEdgeThreshold;

        Vector2 offsetDir = new Vector2(
            anchorRight ? _offset.x : -_offset.x,
            anchorTop ? _offset.y : -_offset.y
        );

        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _canvasRect,
            mousePos + offsetDir,
            _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera,
            out localPoint
        );

        _tooltipContainer.anchoredPosition = localPoint;
    }

    public void ShowForWeapon(WeaponInstance weapon)
    {
        if (weapon == null || weapon.Data == null)
        {
            Hide();
            return;
        }

        string text = $"<b>{weapon.Data.ItemName}</b>";

        if (weapon.RefineLevel > 0)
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

        Show(text);
    }

    public void ShowForItem(ItemStack stack)
    {
        if (stack == null || stack.item == null)
        {
            Hide();
            return;
        }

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

        Show(text);
    }
}
