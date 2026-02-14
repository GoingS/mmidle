using System;
using System.Linq;
using UnityEngine;

public class DungeonSubsystem
{
    private DungeonFloorData[] _allFloors;
    private Player _player;
    private RegionProgressionSubsystem _regionProgression;

    private int _currentFloorIndex;
    private int _currentBattle;
    private DungeonState _state = DungeonState.Idle;

    private const string SAVE_KEY = "DungeonSaveData";

    // Properties
    public DungeonState State => _state;
    public bool IsInDungeon => _state == DungeonState.InProgress;
    public int CurrentFloorNumber => _currentFloorIndex + 1;
    public int CurrentBattle => _currentBattle;
    public int TotalBattlesPerFloor => DungeonFloorData.BATTLES_PER_FLOOR;
    public DungeonFloorData CurrentFloor => (_currentFloorIndex >= 0 && _currentFloorIndex < _allFloors.Length) ? _allFloors[_currentFloorIndex] : null;
    public bool IsBossBattle => _currentBattle >= DungeonFloorData.BOSS_BATTLE_INDEX;

    // Events
    public event Action OnDungeonEntered;
    public event Action OnDungeonExited;
    public event Action<int> OnFloorAdvanced;
    public event Action<DungeonFloorData> OnBossDefeated;
    public event Action<int, int> OnBattleProgress; // currentBattle, totalBattles

    public void Initialize(DungeonFloorData[] allFloors, Player player, RegionProgressionSubsystem regionProgression)
    {
        _allFloors = allFloors.OrderBy(f => f.floorNumber).ToArray();
        _player = player;
        _regionProgression = regionProgression;

        //Load();
    }

    public void EnterDungeon()
    {
        if (_state == DungeonState.InProgress)
        {
            Debug.LogWarning("[DungeonSubsystem] Already in dungeon.");
            return;
        }

        _state = DungeonState.InProgress;
        _currentBattle = 0;
        _player.ResetHp();

        Debug.Log($"[DungeonSubsystem] Entered dungeon - Floor {CurrentFloorNumber}");

        OnDungeonEntered?.Invoke();
        OnBattleProgress?.Invoke(_currentBattle, TotalBattlesPerFloor);
    }

    public void ExitDungeon()
    {
        _state = DungeonState.Idle;
        _currentBattle = 0;

        Debug.Log("[DungeonSubsystem] Exited dungeon.");

        OnDungeonExited?.Invoke();
    }

    public EnemyData GetNextEnemy()
    {
        if (!IsInDungeon || CurrentFloor == null)
        {
            return null;
        }

        return CurrentFloor.GetEnemyForBattle(_currentBattle);
    }

    public void OnBattleWon()
    {
        if (!IsInDungeon)
        {
            return;
        }

        _currentBattle++;
        OnBattleProgress?.Invoke(_currentBattle, TotalBattlesPerFloor);

        // Check if boss was just defeated (completed battle 10)
        if (_currentBattle >= DungeonFloorData.BATTLES_PER_FLOOR)
        {
            HandleBossDefeated();
        }
    }

    public void OnPlayerDied()
    {
        if (!IsInDungeon)
        {
            return;
        }

        _state = DungeonState.PlayerDied;
        Debug.Log("[DungeonSubsystem] Player died in dungeon.");

        ExitDungeon();
    }

    private void HandleBossDefeated()
    {
        DungeonFloorData completedFloor = CurrentFloor;

        _state = DungeonState.BossDefeated;
        Debug.Log($"[DungeonSubsystem] Boss defeated on floor {CurrentFloorNumber}!");

        // Unlock regions associated with this floor
        if (completedFloor.unlockedRegions != null)
        {
            foreach (RegionData region in completedFloor.unlockedRegions)
            {
                if (region == null) continue;
                _regionProgression.UnlockRegion(region);
                Debug.Log($"[DungeonSubsystem] Unlocked region: {region.regionName}");
            }
        }

        OnBossDefeated?.Invoke(completedFloor);

        // Advance to next floor
        if (_currentFloorIndex + 1 < _allFloors.Length)
        {
            _currentFloorIndex++;
            OnFloorAdvanced?.Invoke(CurrentFloorNumber);
            Debug.Log($"[DungeonSubsystem] Advanced to floor {CurrentFloorNumber}");
        }
        else
        {
            Debug.Log("[DungeonSubsystem] All floors completed!");
        }

        Save();
        ExitDungeon();
    }

    private void Save()
    {
        DungeonSaveData saveData = new DungeonSaveData
        {
            CurrentFloor = _currentFloorIndex
        };

        string json = JsonUtility.ToJson(saveData);
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();
    }

    private void Load()
    {
        if (!PlayerPrefs.HasKey(SAVE_KEY))
        {
            _currentFloorIndex = 0;
            return;
        }

        string json = PlayerPrefs.GetString(SAVE_KEY);
        DungeonSaveData saveData = JsonUtility.FromJson<DungeonSaveData>(json);

        if (saveData != null)
        {
            _currentFloorIndex = Mathf.Clamp(saveData.CurrentFloor, 0, _allFloors.Length - 1);
        }
        else
        {
            _currentFloorIndex = 0;
        }
    }
}
