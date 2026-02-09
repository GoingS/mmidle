using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private UIInventoryView _inventoryView;

    [Header("Buttons")]
    [SerializeField] private Button _refinementButton;

    private UIRefinementPanel _refinementPanel;
    private List<UIPanel> _openPanels = new List<UIPanel>();

    public UIRefinementPanel RefinementPanel => _refinementPanel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    public void Initialize(UIRefinementPanel refinementPanel, UIInventoryView inventoryView)
    {
        _refinementPanel = refinementPanel;
        _inventoryView = inventoryView;

        if (_refinementButton != null)
        {
            _refinementButton.onClick.AddListener(() => TogglePanel(_refinementPanel));
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && _openPanels.Count > 0)
        {
            CloseTopPanel();
        }
    }

    public void OpenPanel(UIPanel panel)
    {
        if (panel == null || panel.IsOpen)
        {
            return;
        }

        panel.Open();
        _openPanels.Add(panel);
    }

    public void ClosePanel(UIPanel panel)
    {
        if (panel == null || !panel.IsOpen)
        {
            return;
        }

        panel.Close();
        _openPanels.Remove(panel);
    }

    public void TogglePanel(UIPanel panel)
    {
        if (panel == null)
        {
            return;
        }

        if (panel.IsOpen)
        {
            ClosePanel(panel);
        }
        else
        {
            OpenPanel(panel);
        }
    }

    public void CloseTopPanel()
    {
        if (_openPanels.Count == 0)
        {
            return;
        }

        UIPanel top = _openPanels[_openPanels.Count - 1];
        ClosePanel(top);
    }

    public void CloseAllPanels()
    {
        for (int i = _openPanels.Count - 1; i >= 0; i--)
        {
            _openPanels[i].Close();
        }
        _openPanels.Clear();
    }

    private void OnDestroy()
    {
        if (_refinementButton != null)
        {
            _refinementButton.onClick.RemoveAllListeners();
        }
    }
}
