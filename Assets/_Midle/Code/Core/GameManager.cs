using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    private RegionProgressionSubsystem _regionProgression;
    private CombatSubsystem _combatSubsystem;
    private DungeonSubsystem _dungeonSubsystem;
    private SceneReferences _sceneReferences;
    private Player _player;

    public RegionProgressionSubsystem RegionProgression => _regionProgression;
    public CombatSubsystem CombatSubsystem => _combatSubsystem;
    public DungeonSubsystem DungeonSubsystem => _dungeonSubsystem;

    public void Initialize(RegionProgressionSubsystem regionProgression, CombatSubsystem combatSubsystem, DungeonSubsystem dungeonSubsystem, SceneReferences sceneReferences, Player player)
    {
        _regionProgression = regionProgression;
        _combatSubsystem = combatSubsystem;
        _dungeonSubsystem = dungeonSubsystem;
        _sceneReferences = sceneReferences;
        _player = player;

        _regionProgression.OnRegionChanged += HandleRegionChanged;
        _combatSubsystem.OnEnemyDefeated += HandleEnemyDefeated;

        // Dungeon events
        if (_dungeonSubsystem != null)
        {
            _dungeonSubsystem.OnDungeonEntered += HandleDungeonEntered;
            _dungeonSubsystem.OnDungeonExited += HandleDungeonExited;
            _dungeonSubsystem.OnBattleProgress += HandleBattleProgress;
            _dungeonSubsystem.OnFloorAdvanced += HandleFloorAdvanced;
            _player.OnPlayerDied += HandlePlayerDied;
        }

        // Initialize dungeon UI
        UpdateDungeonFloorText();
        SetDungeonBattleTextActive(false);
    }

    public void Shutdown()
    {
        if (_regionProgression != null)
        {
            _regionProgression.OnRegionChanged -= HandleRegionChanged;
        }

        if (_combatSubsystem != null)
        {
            _combatSubsystem.OnEnemyDefeated -= HandleEnemyDefeated;
        }

        if (_dungeonSubsystem != null)
        {
            _dungeonSubsystem.OnDungeonEntered -= HandleDungeonEntered;
            _dungeonSubsystem.OnDungeonExited -= HandleDungeonExited;
            _dungeonSubsystem.OnBattleProgress -= HandleBattleProgress;
            _dungeonSubsystem.OnFloorAdvanced -= HandleFloorAdvanced;
        }

        if (_player != null)
        {
            _player.OnPlayerDied -= HandlePlayerDied;
        }
    }

    public void Update()
    {
        _combatSubsystem?.Update(Time.deltaTime);

        // Cheat: timescale controls
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            if (Time.timeScale < 89f) Time.timeScale += 10f;
            Debug.Log($"[Cheat] TimeScale: {Time.timeScale}");
        }
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Time.timeScale = 1f;
            Debug.Log("[Cheat] TimeScale reset to 1");
        }
    }

    // ============ Region (Farm) Handlers ============

    private void HandleRegionChanged(RegionChangedEventArgs args)
    {
        UpdateRegionBackground(args.NewRegion);

        // Only auto-spawn enemies in farm regions (not dungeon)
        if (_dungeonSubsystem == null || !_dungeonSubsystem.IsInDungeon)
        {
            SpawnNextFarmEnemy();
        }
    }

    private void HandleEnemyDefeated(EnemyInstance enemy, List<DropResult> drops)
    {
        _player?.AddGold(enemy.Data.goldReward);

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

        // Dungeon: track battle progress
        if (_dungeonSubsystem != null && _dungeonSubsystem.IsInDungeon)
        {
            _dungeonSubsystem.OnBattleWon();

            // If still in dungeon, spawn next dungeon enemy
            if (_dungeonSubsystem.IsInDungeon)
            {
                Invoke(nameof(SpawnNextDungeonEnemy), 0.1f);
            }
        }
        else
        {
            // Farm region: continue spawning
            _regionProgression?.OnEnemyKilled();
            Invoke(nameof(SpawnNextFarmEnemy), 0.1f);
        }
    }

    // ============ Dungeon Handlers ============

    private void HandleDungeonEntered()
    {
        // Stop any ongoing farm combat
        _combatSubsystem?.EndEncounter();

        UpdateDungeonFloorText();
        SetDungeonBattleTextActive(true);
        UpdateDungeonBattleText(1);

        SpawnNextDungeonEnemy();
    }

    private void HandleDungeonExited()
    {
        _combatSubsystem?.EndEncounter();

        SetDungeonBattleTextActive(false);

        // Return to the first region (starting farm region)
        RegionData[] allRegions = _regionProgression?.GetAllRegions();
        if (allRegions != null && allRegions.Length > 0)
        {
            _regionProgression.LoadRegion(allRegions[0]);
        }
    }

    private void HandleBattleProgress(int currentBattle, int totalBattles)
    {
        UpdateDungeonBattleText(currentBattle + 1);
    }

    private void HandleFloorAdvanced(int newFloor)
    {
        UpdateDungeonFloorText();
    }

    // ============ Dungeon UI Helpers ============

    private void UpdateDungeonFloorText()
    {
        if (_sceneReferences.DungeonFloorText != null && _dungeonSubsystem != null)
        {
            _sceneReferences.DungeonFloorText.text = $"Dungeon {_dungeonSubsystem.CurrentFloorNumber}";
        }
    }

    private void UpdateDungeonBattleText(int level)
    {
        if (_sceneReferences.DungeonBattleText != null)
        {
            _sceneReferences.DungeonBattleText.text = $"Level {level}";
        }
    }

    private void SetDungeonBattleTextActive(bool active)
    {
        if (_sceneReferences.DungeonBattleText != null)
        {
            _sceneReferences.DungeonBattleText.gameObject.SetActive(active);
        }
    }

    private void HandlePlayerDied()
    {
        if (_dungeonSubsystem != null && _dungeonSubsystem.IsInDungeon)
        {
            _dungeonSubsystem.OnPlayerDied();
        }
    }

    // ============ Spawn Helpers ============

    private void SpawnNextFarmEnemy()
    {
        EnemyData nextEnemy = _regionProgression?.GetNextEnemy();
        if (nextEnemy != null)
        {
            _combatSubsystem?.SpawnEnemy(nextEnemy);
        }
    }

    private void SpawnNextDungeonEnemy()
    {
        EnemyData nextEnemy = _dungeonSubsystem?.GetNextEnemy();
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
