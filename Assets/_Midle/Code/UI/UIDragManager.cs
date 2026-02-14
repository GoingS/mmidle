using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIDragManager : MonoBehaviour
{
    [Header("Ghost Settings")]
    [SerializeField] private float _ghostAlpha = 0.7f;
    [SerializeField] private Vector2 _ghostSize = new Vector2(64f, 64f);

    private Canvas _canvas;
    private GameObject _ghostObject;
    private Image _ghostImage;
    private RectTransform _ghostRect;

    public static UIDragManager Instance { get; private set; }

    public bool IsDragging { get; private set; }
    public ItemStack DraggedContent { get; private set; }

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
            _canvas = _canvas.rootCanvas;
        }

        CreateGhost();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }

        if (_ghostObject != null)
        {
            Destroy(_ghostObject);
        }
    }

    private void CreateGhost()
    {
        _ghostObject = new GameObject("DragGhost");
        _ghostObject.transform.SetParent(_canvas.transform, false);

        _ghostRect = _ghostObject.AddComponent<RectTransform>();
        _ghostRect.anchorMin = new Vector2(0.5f, 0.5f);
        _ghostRect.anchorMax = new Vector2(0.5f, 0.5f);
        _ghostRect.pivot = new Vector2(0.5f, 0.5f);
        _ghostRect.sizeDelta = _ghostSize;

        _ghostImage = _ghostObject.AddComponent<Image>();
        _ghostImage.raycastTarget = false;
        _ghostImage.color = Color.white;

        CanvasGroup canvasGroup = _ghostObject.AddComponent<CanvasGroup>();
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = _ghostAlpha;

        _ghostObject.SetActive(false);
    }

    public void BeginDrag(Sprite icon, ItemStack content)
    {
        DraggedContent = content;

        if (UITooltipManager.Instance != null)
        {
            UITooltipManager.Instance.Hide();
        }

        _ghostImage.sprite = icon;
        _ghostObject.SetActive(true);
        _ghostObject.transform.SetAsLastSibling();
        IsDragging = true;

        UpdateGhostPosition(Input.mousePosition);
    }

    public void UpdateDrag(Vector2 screenPosition)
    {
        if (!IsDragging)
        {
            return;
        }

        UpdateGhostPosition(screenPosition);
    }

    public void EndDrag(PointerEventData eventData)
    {
        if (IsDragging && DraggedContent != null && eventData != null)
        {
            TryDrop(eventData);
        }

        CleanupDrag();
    }

    public void CancelDrag()
    {
        CleanupDrag();
    }

    private void TryDrop(PointerEventData eventData)
    {
        List<RaycastResult> results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(eventData, results);

        for (int i = 0; i < results.Count; i++)
        {
            UIItemSlot slot = results[i].gameObject.GetComponentInParent<UIItemSlot>();
            if (slot != null && slot.CanReceiveDrop)
            {
                slot.ReceiveDrop(DraggedContent);
                return;
            }
        }
    }

    private void CleanupDrag()
    {
        _ghostObject.SetActive(false);
        DraggedContent = null;
        IsDragging = false;
    }

    private void UpdateGhostPosition(Vector2 screenPosition)
    {
        if (_ghostRect == null || _canvas == null)
        {
            return;
        }

        RectTransform canvasRect = _canvas.GetComponent<RectTransform>();
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            screenPosition,
            _canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _canvas.worldCamera,
            out localPoint
        );

        _ghostRect.anchoredPosition = localPoint;
    }
}
