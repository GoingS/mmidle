using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RegionProgressionSubsystem
{
    public event Action<RegionChangedEventArgs> OnRegionChanged;
    public event Action<RegionUnlockedEventArgs> OnRegionUnlocked;
    public event Action OnRegionComplete;

    private int _currentRegionIndex = -1;
    private int _enemiesKilledInRegion;
    private HashSet<int> _unlockedRegionIndices = new HashSet<int>();
    private RegionData[] _allRegions;
    private Dictionary<RegionData, int> _regionIndexMap;

    private const string SAVE_KEY = "RegionProgressionSaveData";
    public const int ENEMIES_TO_COMPLETE_REGION = 5;

    public RegionData CurrentRegion => (_currentRegionIndex >= 0 && _currentRegionIndex < _allRegions.Length) ? _allRegions[_currentRegionIndex] : null;
    public int CurrentRegionIndex => _currentRegionIndex;
    public int EnemiesKilledInRegion => _enemiesKilledInRegion;
    public bool IsRegionComplete => _enemiesKilledInRegion >= ENEMIES_TO_COMPLETE_REGION;
    public int UnlockedRegionCount => _unlockedRegionIndices.Count;

    public void Initialize(RegionData[] allRegions, RegionData startingRegion)
    {
        _allRegions = allRegions;
        _regionIndexMap = new Dictionary<RegionData, int>();
        for (int i = 0; i < _allRegions.Length; i++)
        {
            _regionIndexMap[_allRegions[i]] = i;
        }

        //Load();

        if (_unlockedRegionIndices.Count == 0 && startingRegion != null)
        {
            int startingIndex = GetRegionIndex(startingRegion);
            if (startingIndex >= 0)
            {
                _unlockedRegionIndices.Add(startingIndex);
            }
        }

        if (_currentRegionIndex < 0 && startingRegion != null)
        {
            _currentRegionIndex = GetRegionIndex(startingRegion);
        }
    }

    private int GetRegionIndex(RegionData regionData)
    {
        if (regionData != null && _regionIndexMap.TryGetValue(regionData, out int index))
        {
            return index;
        }
        return -1;
    }

    public void LoadRegion(RegionData regionData)
    {
        if (regionData == null)
        {
            Debug.LogWarning("[RegionProgressionSubsystem] Cannot load null region.");
            return;
        }

        int regionIndex = GetRegionIndex(regionData);
        if (regionIndex < 0)
        {
            Debug.LogWarning($"[RegionProgressionSubsystem] Region '{regionData.regionName}' not found in allRegions.");
            return;
        }

        if (!IsRegionUnlocked(regionIndex))
        {
            Debug.LogWarning($"[RegionProgressionSubsystem] Region '{regionData.regionName}' is not unlocked.");
            return;
        }

        RegionData previousRegion = CurrentRegion;
        _currentRegionIndex = regionIndex;
        _enemiesKilledInRegion = 0;

        Save();

        OnRegionChanged?.Invoke(new RegionChangedEventArgs
        {
            PreviousRegion = previousRegion,
            NewRegion = regionData
        });
    }

    public void OnEnemyKilled()
    {
        return;
        if (CurrentRegion == null)
        {
            return;
        }

        _enemiesKilledInRegion++;

        if (IsRegionComplete)
        {
            Debug.Log($"[RegionProgressionSubsystem] Region complete: {CurrentRegion.regionName}");
            CompleteRegion();
            OnRegionComplete?.Invoke();
        }
    }

    public EnemyData GetNextEnemy()
    {
        return CurrentRegion?.GetRandomEnemy();
    }

    private void CompleteRegion()
    {
        if (CurrentRegion == null)
        {
            return;
        }

        int nextRegionIndex = _currentRegionIndex + 1;
        if (nextRegionIndex < _allRegions.Length && !_unlockedRegionIndices.Contains(nextRegionIndex))
        {
            _unlockedRegionIndices.Add(nextRegionIndex);
            Save();

            Debug.Log($"[RegionProgressionSubsystem] Unlocked region: {_allRegions[nextRegionIndex].regionName}");

            OnRegionUnlocked?.Invoke(new RegionUnlockedEventArgs
            {
                UnlockedRegion = _allRegions[nextRegionIndex]
            });
        }

        _enemiesKilledInRegion = 0;
    }

    public bool IsRegionUnlocked(RegionData regionData)
    {
        if (regionData == null)
        {
            return false;
        }

        int index = GetRegionIndex(regionData);
        return IsRegionUnlocked(index);
    }

    public bool IsRegionUnlocked(int regionIndex)
    {
        return regionIndex >= 0 && _unlockedRegionIndices.Contains(regionIndex);
    }

    public RegionData[] GetAllRegions()
    {
        return _allRegions;
    }

    public void UnlockRegion(RegionData regionData)
    {
        if (regionData == null) return;

        int index = GetRegionIndex(regionData);
        if (index < 0)
        {
            Debug.LogWarning($"[RegionProgressionSubsystem] Cannot unlock region: '{regionData.regionName}' not found.");
            return;
        }

        if (_unlockedRegionIndices.Contains(index))
        {
            return; // Already unlocked
        }

        _unlockedRegionIndices.Add(index);
        Save();

        Debug.Log($"[RegionProgressionSubsystem] Unlocked region: {regionData.regionName}");

        OnRegionUnlocked?.Invoke(new RegionUnlockedEventArgs
        {
            UnlockedRegion = regionData
        });
    }

    public RegionData[] GetUnlockedRegions()
    {
        if (_allRegions == null)
        {
            return Array.Empty<RegionData>();
        }

        return _allRegions.Where((r, i) => _unlockedRegionIndices.Contains(i)).ToArray();
    }

    public RegionData GetNextRegion()
    {
        int nextIndex = _currentRegionIndex + 1;
        if (nextIndex < _allRegions.Length)
        {
            return _allRegions[nextIndex];
        }
        return null;
    }

    private void Save()
    {
        RegionProgressionSaveData saveData = new RegionProgressionSaveData
        {
            CurrentRegionName = CurrentRegion?.name ?? "",
            UnlockedRegionNames = _unlockedRegionIndices.Select(i => _allRegions[i].name).ToArray()
        };

        string json = JsonUtility.ToJson(saveData);
        PlayerPrefs.SetString(SAVE_KEY, json);
        PlayerPrefs.Save();
    }

    private void Load()
    {
        if (!PlayerPrefs.HasKey(SAVE_KEY))
        {
            return;
        }

        string json = PlayerPrefs.GetString(SAVE_KEY);
        RegionProgressionSaveData saveData = JsonUtility.FromJson<RegionProgressionSaveData>(json);

        if (saveData == null)
        {
            return;
        }

        if (saveData.UnlockedRegionNames != null && _allRegions != null)
        {
            _unlockedRegionIndices.Clear();
            foreach (string regionName in saveData.UnlockedRegionNames)
            {
                for (int i = 0; i < _allRegions.Length; i++)
                {
                    if (_allRegions[i].name == regionName)
                    {
                        _unlockedRegionIndices.Add(i);
                        break;
                    }
                }
            }
        }

        if (_allRegions != null && !string.IsNullOrEmpty(saveData.CurrentRegionName))
        {
            for (int i = 0; i < _allRegions.Length; i++)
            {
                if (_allRegions[i].name == saveData.CurrentRegionName)
                {
                    _currentRegionIndex = i;
                    break;
                }
            }
        }
    }
}
