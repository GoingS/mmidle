using UnityEngine;
using UnityEngine.UI;

public abstract class UIPanel : MonoBehaviour
{
    [SerializeField] protected GameObject _panelRoot;
    [SerializeField] protected Transform _contentContainer;

    public bool IsOpen => _panelRoot != null && _panelRoot.activeSelf;

    public virtual void Initialize()
    {
    }

    public virtual void Open()
    {
        if (_panelRoot != null)
        {
            _panelRoot.SetActive(true);
        }
    }

    public virtual void Close()
    {
        if (_panelRoot != null)
        {
            _panelRoot.SetActive(false);
        }
    }

    public void Toggle()
    {
        if (IsOpen)
        {
            Close();
        }
        else
        {
            Open();
        }
    }

    protected void ClearContainer()
    {
        if (_contentContainer == null)
        {
            return;
        }

        for (int i = _contentContainer.childCount - 1; i >= 0; i--)
        {
            Destroy(_contentContainer.GetChild(i).gameObject);
        }
    }
}
