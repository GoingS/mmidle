using System.Collections.Generic;
using UnityEngine;

public class UIRegionViewer : MonoBehaviour
{
    [SerializeField] private Transform _container;
    [SerializeField] private GameObject _regionSlotPrefab;

    private RegionProgressionSubsystem _regionProgression;
    private List<UIRegionSlot> _slots = new List<UIRegionSlot>();

    private void Start()
    {
        _regionProgression = ServiceContainer.Instance.Resolve<RegionProgressionSubsystem>();

        if (_regionProgression != null)
        {
            _regionProgression.OnRegionChanged += HandleRegionChanged;
            _regionProgression.OnRegionUnlocked += HandleRegionUnlocked;

            PopulateRegions();
        }
        else
        {
            Debug.LogWarning("[UIRegionViewer] RegionProgressionSubsystem not found in ServiceContainer.");
        }
    }

    private void OnDestroy()
    {
        if (_regionProgression != null)
        {
            _regionProgression.OnRegionChanged -= HandleRegionChanged;
            _regionProgression.OnRegionUnlocked -= HandleRegionUnlocked;
        }
    }

    private void PopulateRegions()
    {
        ClearContainer();

        RegionData[] allRegions = _regionProgression.GetAllRegions();
        if (allRegions == null)
        {
            return;
        }

        RegionData currentRegion = _regionProgression.CurrentRegion;

        foreach (RegionData regionData in allRegions)
        {
            GameObject slotObject = Instantiate(_regionSlotPrefab, _container);
            UIRegionSlot slot = slotObject.GetComponent<UIRegionSlot>();

            if (slot != null)
            {
                bool isUnlocked = _regionProgression.IsRegionUnlocked(regionData);
                bool isCurrent = currentRegion != null && currentRegion == regionData;

                slot.Setup(regionData, isUnlocked, isCurrent);
                slot.OnRegionSelected += HandleSlotSelected;

                _slots.Add(slot);
            }
        }
    }

    private void ClearContainer()
    {
        foreach (UIRegionSlot slot in _slots)
        {
            if (slot != null)
            {
                slot.OnRegionSelected -= HandleSlotSelected;
            }
        }
        _slots.Clear();

        for (int i = _container.childCount - 1; i >= 0; i--)
        {
            Destroy(_container.GetChild(i).gameObject);
        }
    }

    private void HandleSlotSelected(RegionData regionData)
    {
        _regionProgression.LoadRegion(regionData);
    }

    private void HandleRegionChanged(RegionChangedEventArgs args)
    {
        UpdateCurrentIndicators(args.NewRegion);
    }

    private void HandleRegionUnlocked(RegionUnlockedEventArgs args)
    {
        RegionData[] allRegions = _regionProgression.GetAllRegions();
        if (allRegions == null)
        {
            return;
        }

        for (int i = 0; i < allRegions.Length && i < _slots.Count; i++)
        {
            if (allRegions[i] == args.UnlockedRegion)
            {
                _slots[i].SetUnlocked(true);
                break;
            }
        }
    }

    private void UpdateCurrentIndicators(RegionData currentRegion)
    {
        RegionData[] allRegions = _regionProgression.GetAllRegions();
        if (allRegions == null)
        {
            return;
        }

        for (int i = 0; i < allRegions.Length && i < _slots.Count; i++)
        {
            bool isCurrent = allRegions[i] == currentRegion;
            _slots[i].SetCurrent(isCurrent);
        }
    }
}
