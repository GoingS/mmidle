using System;
using UnityEngine;

[Serializable]
public class Encounter
{
    private EnemyInstance _currentEnemy;
    private bool _isActive;

    public EnemyInstance CurrentEnemy => _currentEnemy;
    public bool IsActive => _isActive;

    public event Action<EnemyInstance> OnEnemySpawned;
    public event Action<EnemyInstance> OnEnemyDefeated;

    public Encounter()
    {
        _isActive = true;
    }

    public void SpawnEnemy(EnemyData enemyData)
    {
        if (!_isActive)
        {
            return;
        }

        if (enemyData == null)
        {
            Debug.LogWarning("[Encounter] Cannot spawn enemy - no enemy data provided.");
            return;
        }

        _currentEnemy = new EnemyInstance(enemyData);
        OnEnemySpawned?.Invoke(_currentEnemy);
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

        OnEnemyDefeated?.Invoke(defeatedEnemy);
    }

    public void Update(float deltaTime)
    {
    }

    public void EndEncounter()
    {
        if (!_isActive)
        {
            return;
        }

        _isActive = false;
        _currentEnemy = null;
    }
}
