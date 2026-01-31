using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class RegionProgressionSubsystem
{
    public event Action<RegionChangedEventArgs> OnRegionChanged;
    public event Action<RegionUnlockedEventArgs> OnRegionUnlocked;
    public event Action<WaveProgressedEventArgs> OnWaveProgressed;

    private RegionData _currentRegion;
    private int _currentWave;
    private HashSet<string> _unlockedRegionNames = new HashSet<string>();
    private RegionData[] _allRegions;

    private const string SAVE_KEY = "RegionProgressionSaveData";

    public RegionData CurrentRegion => _currentRegion;
    public int CurrentWave => _currentWave;

    public void Initialize(RegionData[] allRegions, RegionData startingRegion)
    {
        _allRegions = allRegions;

        Load();

        if (_unlockedRegionNames.Count == 0 && startingRegion != null)
        {
            _unlockedRegionNames.Add(startingRegion.name);
        }

        if (_currentRegion == null)
        {
            _currentRegion = startingRegion;
        }
    }

    public void LoadRegion(RegionData regionData)
    {
        if (regionData == null)
        {
            Debug.LogWarning("[RegionProgressionSubsystem] Cannot load null region.");
            return;
        }

        if (!IsRegionUnlocked(regionData))
        {
            Debug.LogWarning($"[RegionProgressionSubsystem] Region '{regionData.regionName}' is not unlocked.");
            return;
        }

        RegionData previousRegion = _currentRegion;
        _currentRegion = regionData;
        _currentWave = 0;

        Save();

        OnRegionChanged?.Invoke(new RegionChangedEventArgs
        {
            PreviousRegion = previousRegion,
            NewRegion = regionData
        });
    }

    public void ProgressWave()
    {
        if (_currentRegion == null)
        {
            return;
        }

        _currentWave++;
        bool isBossWave = _currentWave >= _currentRegion.wavesBeforeBoss;

        Save();

        OnWaveProgressed?.Invoke(new WaveProgressedEventArgs
        {
            Region = _currentRegion,
            CurrentWave = _currentWave,
            WavesBeforeBoss = _currentRegion.wavesBeforeBoss,
            IsBossWave = isBossWave
        });
    }

    public void OnBossDefeated()
    {
        if (_currentRegion == null)
        {
            return;
        }

        RegionData nextRegion = _currentRegion.nextRegion;
        if (nextRegion != null && !_unlockedRegionNames.Contains(nextRegion.name))
        {
            _unlockedRegionNames.Add(nextRegion.name);

            Save();

            OnRegionUnlocked?.Invoke(new RegionUnlockedEventArgs
            {
                UnlockedRegion = nextRegion
            });
        }

        _currentWave = 0;
        Save();
    }

    public bool IsRegionUnlocked(RegionData regionData)
    {
        if (regionData == null)
        {
            return false;
        }

        return _unlockedRegionNames.Contains(regionData.name);
    }

    public RegionData[] GetAllRegions()
    {
        return _allRegions;
    }

    public RegionData[] GetUnlockedRegions()
    {
        if (_allRegions == null)
        {
            return Array.Empty<RegionData>();
        }

        return _allRegions.Where(r => IsRegionUnlocked(r)).ToArray();
    }

    private void Save()
    {
        RegionProgressionSaveData saveData = new RegionProgressionSaveData
        {
            CurrentRegionName = _currentRegion?.name ?? "",
            CurrentWave = _currentWave,
            UnlockedRegionNames = _unlockedRegionNames.ToArray()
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

        _currentWave = saveData.CurrentWave;

        if (saveData.UnlockedRegionNames != null)
        {
            _unlockedRegionNames = new HashSet<string>(saveData.UnlockedRegionNames);
        }

        if (_allRegions != null && !string.IsNullOrEmpty(saveData.CurrentRegionName))
        {
            _currentRegion = _allRegions.FirstOrDefault(r => r.name == saveData.CurrentRegionName);
        }
    }
}
