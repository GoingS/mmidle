using System;
using UnityEngine;

[Serializable]
public class Encounter
{
    private EnemyInstance _currentEnemy;
    private bool _isActive;
    private float _enemyAttackCooldown;
    private bool _enableEnemyAttacks;

    public EnemyInstance CurrentEnemy => _currentEnemy;
    public bool IsActive => _isActive;

    public event Action<EnemyInstance> OnEnemySpawned;
    public event Action<EnemyInstance> OnEnemyDefeated;
    public event Action<float> OnPlayerDamaged;

    public Encounter(bool enableEnemyAttacks = false)
    {
        _isActive = true;
        _enableEnemyAttacks = enableEnemyAttacks;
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
        _enemyAttackCooldown = (enemyData.attackSpeed > 0f) ? 1f / enemyData.attackSpeed : 0f;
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
        if (!_isActive || !_enableEnemyAttacks || _currentEnemy == null)
        {
            return;
        }

        // Enemy attack logic
        if (_currentEnemy.Data.attackSpeed > 0f && _currentEnemy.Data.attackDamage > 0f)
        {
            _enemyAttackCooldown -= deltaTime;

            if (_enemyAttackCooldown <= 0f)
            {
                float damage = _currentEnemy.Data.attackDamage;
                OnPlayerDamaged?.Invoke(damage);
                _enemyAttackCooldown = 1f / _currentEnemy.Data.attackSpeed;
            }
        }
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
