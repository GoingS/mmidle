using UnityEngine;

public class GameManager
{
    private RegionProgressionSubsystem _regionProgression;
    private CombatSubsystem _combatSubsystem;
    private SceneReferences _sceneReferences;

    public RegionProgressionSubsystem RegionProgression => _regionProgression;
    public CombatSubsystem CombatSubsystem => _combatSubsystem;

    public void Initialize(RegionProgressionSubsystem regionProgression, CombatSubsystem combatSubsystem, SceneReferences sceneReferences)
    {
        _regionProgression = regionProgression;
        _combatSubsystem = combatSubsystem;
        _sceneReferences = sceneReferences;

        _regionProgression.OnRegionChanged += HandleRegionChanged;
        _regionProgression.OnWaveProgressed += HandleWaveProgressed;
    }

    public void Shutdown()
    {
        if (_regionProgression != null)
        {
            _regionProgression.OnRegionChanged -= HandleRegionChanged;
            _regionProgression.OnWaveProgressed -= HandleWaveProgressed;
        }
    }

    public void Update(float deltaTime)
    {
        _combatSubsystem?.Update(deltaTime);
    }

    private void HandleRegionChanged(RegionChangedEventArgs args)
    {
        UpdateRegionBackground(args.NewRegion);
        StartEncounterForRegion(args.NewRegion, false);

        Debug.Log($"[GameManager] Region changed from '{args.PreviousRegion?.regionName ?? "None"}' to '{args.NewRegion.regionName}'");
    }

    private void HandleWaveProgressed(WaveProgressedEventArgs args)
    {
        if (args.IsBossWave)
        {
            StartEncounterForRegion(args.Region, true);
        }
        else
        {
            StartEncounterForRegion(args.Region, false);
        }

        Debug.Log($"[GameManager] Wave progressed: {args.CurrentWave}/{args.WavesBeforeBoss} (Boss: {args.IsBossWave})");
    }

    private void UpdateRegionBackground(RegionData regionData)
    {
        if (_sceneReferences.RegionBackground != null && regionData.background != null)
        {
            _sceneReferences.RegionBackground.sprite = regionData.background;
        }
    }

    private void StartEncounterForRegion(RegionData regionData, bool isBoss)
    {
        _combatSubsystem?.StartEncounter(regionData, isBoss);
    }
}
