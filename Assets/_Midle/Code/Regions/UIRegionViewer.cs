using System.Collections.Generic;
using UnityEngine;

public class UIRegionViewer : UIPanel
{
    [SerializeField] private GameObject _regionSlotPrefab;

    private RegionProgressionSubsystem _regionProgression;
    private DungeonSubsystem _dungeonSubsystem;
    private List<UIRegionSlot> _slots = new List<UIRegionSlot>();

    public override void Initialize()
    {
        base.Initialize();

        _regionProgression = ServiceContainer.Instance.Resolve<RegionProgressionSubsystem>();
        _dungeonSubsystem = ServiceContainer.Instance.Resolve<DungeonSubsystem>();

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
        ClearSlots();

        RegionData[] allRegions = _regionProgression.GetAllRegions();
        if (allRegions == null)
        {
            return;
        }

        RegionData currentRegion = _regionProgression.CurrentRegion;

        foreach (RegionData regionData in allRegions)
        {
            GameObject slotObject = Instantiate(_regionSlotPrefab, _contentContainer);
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

    private void ClearSlots()
    {
        foreach (UIRegionSlot slot in _slots)
        {
            if (slot != null)
            {
                slot.OnRegionSelected -= HandleSlotSelected;
            }
        }
        _slots.Clear();

        ClearContainer();
    }

    private void HandleSlotSelected(RegionData regionData)
    {
        // If in dungeon, only allow entering farm regions (which exits the dungeon)
        if (_dungeonSubsystem != null && _dungeonSubsystem.IsInDungeon)
        {
            _dungeonSubsystem.ExitDungeon();
        }

        _regionProgression.LoadRegion(regionData);
    }

    public void EnterDungeon()
    {
        if (_dungeonSubsystem != null && !_dungeonSubsystem.IsInDungeon)
        {
            _dungeonSubsystem.EnterDungeon();
        }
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
