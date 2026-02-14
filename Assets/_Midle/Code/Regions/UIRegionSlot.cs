using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIRegionSlot : MonoBehaviour
{
    [SerializeField] private Image _backgroundImage;
    [SerializeField] private TMP_Text _regionNameText;
    [SerializeField] private GameObject _lockedOverlay;
    [SerializeField] private GameObject _currentIndicator;
    [SerializeField] private Button _selectButton;

    public event Action<RegionData> OnRegionSelected;

    private RegionData _regionData;
    private bool _isUnlocked;

    private void Awake()
    {
        if (_selectButton != null)
        {
            _selectButton.onClick.AddListener(HandleButtonClicked);
        }
    }

    private void OnDestroy()
    {
        if (_selectButton != null)
        {
            _selectButton.onClick.RemoveListener(HandleButtonClicked);
        }
    }

    public void Setup(RegionData regionData, bool isUnlocked, bool isCurrent)
    {
        _regionData = regionData;
        _isUnlocked = isUnlocked;

        if (_regionNameText != null)
        {
            _regionNameText.text = regionData.regionName;
        }

        if (_backgroundImage != null && regionData.background != null)
        {
            _backgroundImage.sprite = regionData.background;
        }

        if (_lockedOverlay != null)
        {
            _lockedOverlay.SetActive(!isUnlocked);
        }

        if (_currentIndicator != null)
        {
            _currentIndicator.SetActive(isCurrent);
        }

        if (_selectButton != null)
        {
            _selectButton.interactable = isUnlocked;
        }
    }

    public void SetCurrent(bool isCurrent)
    {
        if (_currentIndicator != null)
        {
            _currentIndicator.SetActive(isCurrent);
        }
    }

    public void SetUnlocked(bool isUnlocked)
    {
        _isUnlocked = isUnlocked;

        if (_lockedOverlay != null)
        {
            _lockedOverlay.SetActive(!isUnlocked);
        }

        if (_selectButton != null)
        {
            _selectButton.interactable = isUnlocked;
        }
    }

    private void HandleButtonClicked()
    {
        if (_isUnlocked && _regionData != null)
        {
            OnRegionSelected?.Invoke(_regionData);
        }
    }
}
