using UnityEngine;

public abstract class UIPanel : MonoBehaviour
{
    [SerializeField] protected GameObject panelRoot;

    public bool IsOpen => panelRoot != null && panelRoot.activeSelf;

    public virtual void Open()
    {
        if (panelRoot != null)
        {
            panelRoot.SetActive(true);
        }
    }

    public virtual void Close()
    {
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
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
}
