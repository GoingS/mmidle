using System;
using UnityEngine;

[Serializable]
public class Encounter
{
    private RegionData _region;
    private EnemyInstance _currentEnemy;
    private int _enemiesDefeated;
    private int _enemiesPerWave;
    private bool _isBossEncounter;
    private float _bossTimeRemaining;
    private bool _isActive;

    public RegionData Region => _region;
    public EnemyInstance CurrentEnemy => _currentEnemy;
    public int EnemiesDefeated => _enemiesDefeated;
    public int EnemiesPerWave => _enemiesPerWave;
    public bool IsBossEncounter => _isBossEncounter;
    public float BossTimeRemaining => _bossTimeRemaining;
    public bool IsActive => _isActive;
    public bool IsWaveComplete => _enemiesDefeated >= _enemiesPerWave;

    public event Action<EnemyInstance> OnEnemySpawned;
    public event Action<EnemyInstance> OnEnemyDefeated;
    public event Action OnWaveComplete;
    public event Action<bool> OnBossEncounterEnd;

    public Encounter(RegionData region, bool isBoss, int enemiesPerWave = 5)
    {
        _region = region;
        _isBossEncounter = isBoss;
        _enemiesPerWave = enemiesPerWave;
        _enemiesDefeated = 0;
        _isActive = true;

        if (isBoss && region != null)
        {
            _bossTimeRemaining = region.bossTimeLimit;
        }
    }

    public void SpawnNextEnemy()
    {
        if (!_isActive)
        {
            return;
        }

        if (_region == null)
        {
            Debug.LogWarning("[Encounter] Cannot spawn enemy - no region data.");
            return;
        }

        EnemyData enemyData;

        if (_isBossEncounter)
        {
            enemyData = _region.boss;
            if (enemyData == null)
            {
                Debug.LogWarning($"[Encounter] No boss defined for region: {_region.regionName}");
                return;
            }
        }
        else
        {
            enemyData = _region.GetRandomEnemy();
            if (enemyData == null)
            {
                Debug.LogWarning($"[Encounter] No enemies defined for region: {_region.regionName}");
                return;
            }
        }

        _currentEnemy = new EnemyInstance(enemyData);
        OnEnemySpawned?.Invoke(_currentEnemy);

        Debug.Log($"[Encounter] Spawned enemy: {enemyData.enemyName} (HP: {_currentEnemy.MaxHp})");
    }

    public void DealDamageToCurrentEnemy(float damage)
    {
        if (!_isActive || _currentEnemy == null)
        {
            return;
        }

        int intDamage = Mathf.RoundToInt(damage);
        _currentEnemy.TakeDamage(intDamage);

        if (_currentEnemy.IsDead)
        {
            HandleEnemyDefeated();
        }
    }

    private void HandleEnemyDefeated()
    {
        EnemyInstance defeatedEnemy = _currentEnemy;
        _currentEnemy = null;
        _enemiesDefeated++;

        OnEnemyDefeated?.Invoke(defeatedEnemy);

        Debug.Log($"[Encounter] Enemy defeated: {defeatedEnemy.Data.enemyName} ({_enemiesDefeated}/{_enemiesPerWave})");

        if (_isBossEncounter)
        {
            EndEncounter(true);
        }
        else if (IsWaveComplete)
        {
            OnWaveComplete?.Invoke();
            Debug.Log("[Encounter] Wave complete!");
        }
    }

    public void Update(float deltaTime)
    {
        if (!_isActive || !_isBossEncounter)
        {
            return;
        }

        _bossTimeRemaining -= deltaTime;

        if (_bossTimeRemaining <= 0f)
        {
            _bossTimeRemaining = 0f;
            EndEncounter(false);
            Debug.Log("[Encounter] Boss timer expired - encounter failed!");
        }
    }

    public void EndEncounter(bool victory)
    {
        if (!_isActive)
        {
            return;
        }

        _isActive = false;
        _currentEnemy = null;

        if (_isBossEncounter)
        {
            OnBossEncounterEnd?.Invoke(victory);
        }
    }
}
