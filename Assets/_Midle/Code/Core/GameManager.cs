using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private RegionProgressionSubsystem _regionProgression;
    private CombatSubsystem _combatSubsystem;
    private SceneReferences _sceneReferences;
    private Player _player;

    public RegionProgressionSubsystem RegionProgression => _regionProgression;
    public CombatSubsystem CombatSubsystem => _combatSubsystem;

    public void Initialize(RegionProgressionSubsystem regionProgression, CombatSubsystem combatSubsystem, SceneReferences sceneReferences, Player player)
    {
        _regionProgression = regionProgression;
        _combatSubsystem = combatSubsystem;
        _sceneReferences = sceneReferences;
        _player = player;

        _regionProgression.OnRegionChanged += HandleRegionChanged;
        _regionProgression.OnRegionComplete += HandleRegionComplete;

        _combatSubsystem.OnEnemyDefeated += HandleEnemyDefeated;
    }

    public void Shutdown()
    {
        if (_regionProgression != null)
        {
            _regionProgression.OnRegionChanged -= HandleRegionChanged;
            _regionProgression.OnRegionComplete -= HandleRegionComplete;
        }

        if (_combatSubsystem != null)
        {
            _combatSubsystem.OnEnemyDefeated -= HandleEnemyDefeated;
        }
    }

    public void Update()
    {
        _combatSubsystem?.Update(Time.deltaTime);
    }

    private void HandleRegionChanged(RegionChangedEventArgs args)
    {
        UpdateRegionBackground(args.NewRegion);
        SpawnNextEnemy();
    }

    private void HandleEnemyDefeated(EnemyInstance enemy, List<DropResult> drops, int xpAwarded)
    {
        _player?.GainXp(xpAwarded);

        foreach (DropResult drop in drops)
        {
            switch (drop.Type)
            {
                case DropType.Weapon:
                    if (drop.Item is WeaponInstance weaponInstance)
                    {
                        _player?.AddWeapon(weaponInstance);
                    }
                    break;
                case DropType.Gold:
                    _player?.AddGold(drop.Amount);
                    break;
                case DropType.Gem:
                    if (drop.Item is GemData gemData)
                    {
                        _player?.AddItem(gemData, drop.Amount);
                    }
                    break;
                case DropType.Material:
                    if (drop.Item is RefineMaterialData materialData)
                    {
                        _player?.AddItem(materialData, drop.Amount);
                    }
                    break;
            }
        }

        _regionProgression?.OnEnemyKilled();
        SpawnNextEnemy();
    }

    private void HandleRegionComplete()
    {
        Debug.Log("[GameManager] Region complete - next region unlocked");
    }

    private void SpawnNextEnemy()
    {
        EnemyData nextEnemy = _regionProgression?.GetNextEnemy();
        if (nextEnemy != null)
        {
            _combatSubsystem?.SpawnEnemy(nextEnemy);
        }
    }

    private void UpdateRegionBackground(RegionData regionData)
    {
        if (_sceneReferences.RegionBackground != null && regionData.background != null)
        {
            _sceneReferences.RegionBackground.sprite = regionData.background;
        }
    }
}
